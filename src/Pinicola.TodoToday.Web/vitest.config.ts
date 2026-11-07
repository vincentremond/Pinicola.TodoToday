import fs from 'node:fs';
import path from 'node:path';
import ts from 'typescript';
import * as ng from '@angular/compiler-cli';
import { defineConfig } from 'vitest/config';
import type { Plugin } from 'vite';

const VIRTUAL_TESTBED_INIT_ID = 'virtual:angular-testbed-init';
const RESOLVED_TESTBED_INIT_ID = `\0${VIRTUAL_TESTBED_INIT_ID}`;

const TESTBED_INIT_CODE = `
import { ɵɵdefineInjector, ɵɵdefineNgModule, provideZoneChangeDetection } from '@angular/core';
import { getTestBed, ɵgetCleanupHook as getCleanupHook, TestComponentRenderer } from '@angular/core/testing';
import { BrowserTestingModule, platformBrowserTesting } from '@angular/platform-browser/testing';
import { ɵgetDOM } from '@angular/common';
import { afterEach, beforeEach } from 'vitest';

beforeEach(getCleanupHook(false));
afterEach(getCleanupHook(true));

class DynamicDOMTestComponentRenderer extends TestComponentRenderer {
  insertRootElement(rootElId, tagName = 'div') {
    this.removeAllRootElements();
    const dom = ɵgetDOM();
    const doc = dom.getDefaultDocument();
    if (doc && doc.body) {
      const rootElement = doc.createElement(tagName);
      rootElement.setAttribute('id', rootElId);
      doc.body.appendChild(rootElement);
    }
  }

  removeAllRootElements() {
    const dom = ɵgetDOM();
    const doc = dom.getDefaultDocument();
    if (doc && typeof doc.querySelectorAll === 'function') {
      const oldRoots = doc.querySelectorAll('[id^=root]');
      for (let i = 0; i < oldRoots.length; i++) {
        dom.remove(oldRoots[i]);
      }
    }
  }
}

const ANGULAR_TESTBED_SETUP = Symbol.for('@angular/cli/testbed-setup');
if (!globalThis[ANGULAR_TESTBED_SETUP]) {
  globalThis[ANGULAR_TESTBED_SETUP] = true;

  class TestModule {
    static ɵfac = () => new TestModule();
    static ɵmod = ɵɵdefineNgModule({ type: TestModule });
    static ɵinj = ɵɵdefineInjector({
      providers: [
        ...(typeof Zone !== 'undefined' ? [provideZoneChangeDetection()] : []),
        { provide: TestComponentRenderer, useClass: DynamicDOMTestComponentRenderer },
      ],
    });
  }

  getTestBed().initTestEnvironment([BrowserTestingModule, TestModule], platformBrowserTesting(), {
    errorOnUnknownElements: true,
    errorOnUnknownProperties: true,
  });
}
`;

function angularVitestPlugin(): Plugin {
  const rootDir = import.meta.dirname;
  const tsconfigPath = path.join(rootDir, 'tsconfig.spec.json');
  const normalize = (p: string) => path.resolve(p).replaceAll('\\', '/');
  const normalizedSrcDir = `${normalize(path.join(rootDir, 'src'))}/`;

  let emittedFiles = new Map<string, { code: string; map?: string }>();
  let ngProgram: ng.NgtscProgram | undefined;
  let compilePromise: Promise<void> | undefined;

  async function compileProject() {
    const config = ng.readConfiguration(tsconfigPath, {
      suppressOutputPathCheck: true,
      outDir: undefined,
      sourceMap: true,
      inlineSourceMap: false,
      declaration: false,
      declarationMap: false,
      enableResourceInlining: true,
      removeComments: false,
    });

    const host = ts.createCompilerHost(config.options, true);
    host.readResource = (fileName: string) =>
      fileName.endsWith('.scss') || fileName.endsWith('.css')
        ? ''
        : fs.readFileSync(fileName, 'utf8');

    ngProgram = new ng.NgtscProgram(config.rootNames, config.options, host, ngProgram);
    await ngProgram.compiler.analyzeAsync();

    const tsProgram = ngProgram.getTsProgram();
    const transformers = ngProgram.compiler.prepareEmit().transformers;
    const nextEmitted = new Map<string, { code: string; map?: string }>();

    for (const sf of tsProgram.getSourceFiles()) {
      const normalizedFileName = normalize(sf.fileName);
      if (
        sf.isDeclarationFile ||
        !normalizedFileName.startsWith(normalizedSrcDir) ||
        ngProgram.compiler.ignoreForEmit.has(sf)
      ) {
        continue;
      }
      let code = '';
      let map: string | undefined;
      tsProgram.emit(
        sf,
        (fileName, contents) => {
          if (fileName.endsWith('.map')) {
            map = contents;
          } else {
            code = contents;
          }
        },
        undefined,
        false,
        transformers,
      );
      if (code) {
        nextEmitted.set(normalizedFileName, { code, map });
      }
    }

    emittedFiles = nextEmitted;
  }

  function ensureCompiled(): Promise<void> {
    compilePromise ??= compileProject();
    return compilePromise;
  }

  return {
    name: 'angular:vitest-compiler',
    enforce: 'pre',
    resolveId(id) {
      if (id === VIRTUAL_TESTBED_INIT_ID || id.endsWith(VIRTUAL_TESTBED_INIT_ID)) {
        return RESOLVED_TESTBED_INIT_ID;
      }
      return undefined;
    },
    load(id) {
      if (id === RESOLVED_TESTBED_INIT_ID) {
        return TESTBED_INIT_CODE;
      }
      return undefined;
    },
    configureServer(server) {
      server.watcher.on('change', (file) => {
        if (file.endsWith('.ts') || file.endsWith('.html')) {
          compilePromise = undefined;
        }
      });
    },
    async transform(_code, id) {
      const cleanId = id.split('?')[0];
      if (!cleanId.endsWith('.ts') || cleanId.includes('node_modules')) {
        return undefined;
      }
      await ensureCompiled();
      const result = emittedFiles.get(normalize(cleanId));
      if (result) {
        return {
          code: result.code,
          map: result.map ? JSON.parse(result.map) : null,
        };
      }
      return undefined;
    },
  };
}

export default defineConfig({
  plugins: [angularVitestPlugin()],
  test: {
    globals: true,
    environment: 'jsdom',
    isolate: false,
    sequence: { setupFiles: 'list' },
    setupFiles: [VIRTUAL_TESTBED_INIT_ID],
    include: ['src/**/*.spec.ts'],
    exclude: ['e2e/**', 'node_modules/**', 'dist/**'],
  },
});
