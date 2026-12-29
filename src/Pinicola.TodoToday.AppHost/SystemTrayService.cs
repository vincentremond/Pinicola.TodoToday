using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Core;
using Serilog.Events;
using Serilog.Formatting;
using Serilog.Formatting.Display;

namespace Pinicola.TodoToday.AppHost;

internal sealed class BufferedConsoleSink : ILogEventSink
{
    public static BufferedConsoleSink Instance { get; } = new();

    private const int MaxBufferedLines = 500;
    private readonly ConcurrentQueue<string> _buffer = new();
    private readonly ITextFormatter _formatter = new MessageTemplateTextFormatter(
        "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
    );
    private readonly Lock _writeLock = new();
    private bool _consoleAttached;

    public void Emit(LogEvent logEvent)
    {
        using var sw = new StringWriter();
        _formatter.Format(logEvent, sw);
        var formatted = sw.ToString();

        lock (_writeLock)
        {
            _buffer.Enqueue(formatted);
            while (_buffer.Count > MaxBufferedLines && _buffer.TryDequeue(out _))
            {
            }

            if (_consoleAttached)
            {
                try
                {
                    Console.Out.Write(formatted);
                }
                catch
                {
                    // Ignore write errors if console is detaching
                }
            }
        }
    }

    public void OnConsoleAttached()
    {
        lock (_writeLock)
        {
            _consoleAttached = true;
            foreach (var line in _buffer)
            {
                try
                {
                    Console.Out.Write(line);
                }
                catch
                {
                    break;
                }
            }
        }
    }

    public void OnConsoleDetached()
    {
        lock (_writeLock)
        {
            _consoleAttached = false;
        }
    }
}

internal sealed class SystemTrayService(IHostApplicationLifetime appLifetime) : IHostedService, IDisposable
{
    private const int SwHide = 0;
    private const int SwShow = 5;
    private const int SwRestore = 9;
    private const uint GwOwner = 4;
    private const uint GaRootOwner = 3;
    private const uint GaRoot = 2;

    private Thread? _trayThread;
    private ApplicationContext? _appContext;
    private bool _isConsoleVisible;

    private delegate bool ConsoleCtrlHandlerDelegate(uint ctrlType);

    private static ConsoleCtrlHandlerDelegate? _ctrlHandler;

    [DllImport("kernel32.dll")]
    private static extern nint GetConsoleWindow();

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AllocConsole();

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool FreeConsole();

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetConsoleCtrlHandler(ConsoleCtrlHandlerDelegate? handlerRoutine, [MarshalAs(UnmanagedType.Bool)] bool add);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ShowWindow(nint hWnd, int nCmdShow);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetForegroundWindow(nint hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindow(nint hWnd);

    [DllImport("user32.dll")]
    private static extern nint GetWindow(nint hWnd, uint uCmd);

    [DllImport("user32.dll")]
    private static extern nint GetAncestor(nint hWnd, uint gaFlags);

    public static void InitializeConsole()
    {
        if (GetConsoleWindow() != nint.Zero)
        {
            Console.Title = "TodoToday";
            BufferedConsoleSink.Instance.OnConsoleAttached();
        }
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _isConsoleVisible = GetConsoleWindow() != nint.Zero;

        _trayThread = new Thread(RunTrayLoop)
        {
            IsBackground = true,
            Name = "SystemTrayThread",
        };
        _trayThread.SetApartmentState(ApartmentState.STA);
        _trayThread.Start();

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _appContext?.ExitThread();
        return Task.CompletedTask;
    }

    public void Dispose()
    {
        _appContext?.ExitThread();
    }

    private void RunTrayLoop()
    {
        using var icon = LoadApplicationIcon();
        using var contextMenu = new ContextMenuStrip();

        var toggleItem = new ToolStripMenuItem(GetToggleMenuText());
        toggleItem.Click += (_, _) =>
        {
            ToggleConsoleVisibility();
            toggleItem.Text = GetToggleMenuText();
        };

        var openLogsFolderItem = new ToolStripMenuItem("Open Logs Folder");
        openLogsFolderItem.Click += (_, _) =>
        {
            OpenLogsFolder();
        };

        var exitItem = new ToolStripMenuItem("Exit");
        exitItem.Click += (_, _) =>
        {
            appLifetime.StopApplication();
        };

        contextMenu.Items.Add(toggleItem);
        contextMenu.Items.Add(openLogsFolderItem);
        contextMenu.Items.Add(new ToolStripSeparator());
        contextMenu.Items.Add(exitItem);

        contextMenu.Opening += (_, _) =>
        {
            toggleItem.Text = GetToggleMenuText();
        };

        using var notifyIcon = new NotifyIcon
        {
            Icon = icon,
            Text = "TodoToday",
            ContextMenuStrip = contextMenu,
            Visible = true,
        };

        notifyIcon.MouseClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left)
            {
                ToggleConsoleVisibility();
            }
        };

        _appContext = new ApplicationContext();
        Application.Run(_appContext);
        notifyIcon.Visible = false;
    }

    private string GetToggleMenuText() => _isConsoleVisible ? "Hide Console" : "Show Console";

    private static void OpenLogsFolder()
    {
        var logsFolder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Pinicola.TodoToday",
            "logs"
        );

        try
        {
            Directory.CreateDirectory(logsFolder);
            Process.Start(new ProcessStartInfo
            {
                FileName = logsFolder,
                UseShellExecute = true,
            });
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to open logs folder at {LogsFolder}", logsFolder);
        }
    }

    private void ToggleConsoleVisibility()
    {
#if DEBUG
        ToggleExistingConsoleWindow();
#else
        ToggleAllocatedConsole();
#endif
    }

    private void ToggleExistingConsoleWindow()
    {
        var consoleWindow = GetEffectiveConsoleWindow();
        if (consoleWindow == nint.Zero)
        {
            return;
        }

        _isConsoleVisible = !_isConsoleVisible;
        if (_isConsoleVisible)
        {
            ShowWindow(consoleWindow, SwShow);
            ShowWindow(consoleWindow, SwRestore);
            SetForegroundWindow(consoleWindow);
        }
        else
        {
            ShowWindow(consoleWindow, SwHide);
        }
    }

    private void ToggleAllocatedConsole()
    {
        if (_isConsoleVisible)
        {
            BufferedConsoleSink.Instance.OnConsoleDetached();
            Console.SetOut(TextWriter.Null);
            Console.SetError(TextWriter.Null);
            Console.SetIn(TextReader.Null);
            FreeConsole();
            _isConsoleVisible = false;
        }
        else
        {
            if (AllocConsole())
            {
                Console.OutputEncoding = Encoding.UTF8;
                var stdOut = new StreamWriter(Console.OpenStandardOutput(), Console.OutputEncoding) { AutoFlush = true };
                var stdErr = new StreamWriter(Console.OpenStandardError(), Console.OutputEncoding) { AutoFlush = true };
                var stdIn = new StreamReader(Console.OpenStandardInput(), Console.InputEncoding);

                Console.SetOut(stdOut);
                Console.SetError(stdErr);
                Console.SetIn(stdIn);
                Console.Title = "TodoToday";

                _ctrlHandler = _ =>
                {
                    appLifetime.StopApplication();
                    return true;
                };
                SetConsoleCtrlHandler(_ctrlHandler, true);

                BufferedConsoleSink.Instance.OnConsoleAttached();

                var consoleWindow = GetEffectiveConsoleWindow();
                if (consoleWindow != nint.Zero)
                {
                    SetForegroundWindow(consoleWindow);
                }

                _isConsoleVisible = true;
            }
        }
    }

    private static nint GetEffectiveConsoleWindow()
    {
        var consoleHwnd = GetConsoleWindow();
        if (consoleHwnd == nint.Zero)
        {
            return nint.Zero;
        }

        var owner = GetWindow(consoleHwnd, GwOwner);
        if (owner != nint.Zero && IsWindow(owner))
        {
            return owner;
        }

        var rootOwner = GetAncestor(consoleHwnd, GaRootOwner);
        if (rootOwner != nint.Zero && rootOwner != consoleHwnd && IsWindow(rootOwner))
        {
            return rootOwner;
        }

        var root = GetAncestor(consoleHwnd, GaRoot);
        if (root != nint.Zero && root != consoleHwnd && IsWindow(root))
        {
            return root;
        }

        return consoleHwnd;
    }

    private static Icon LoadApplicationIcon()
    {
        var processPath = Environment.ProcessPath;
        if (!string.IsNullOrEmpty(processPath) && File.Exists(processPath))
        {
            var extractedIcon = Icon.ExtractAssociatedIcon(processPath);
            if (extractedIcon is not null)
            {
                return extractedIcon;
            }
        }

        var faviconPath = Path.Combine(AppContext.BaseDirectory, "favicon.ico");
        if (File.Exists(faviconPath))
        {
            return new Icon(faviconPath);
        }

        return (Icon)SystemIcons.Application.Clone();
    }
}
