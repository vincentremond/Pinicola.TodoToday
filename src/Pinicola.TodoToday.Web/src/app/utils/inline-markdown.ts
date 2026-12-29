export type MarkdownToken =
  | { type: 'text'; text: string }
  | { type: 'code'; text: string }
  | { type: 'strong'; children: MarkdownToken[] }
  | { type: 'em'; children: MarkdownToken[] }
  | { type: 'del'; children: MarkdownToken[] }
  | { type: 'link'; href: string; children: MarkdownToken[] };

const MAX_DEPTH = 6;
const ESCAPABLE_CHARS = new Set(['\\', '`', '*', '_', '~', '[', ']']);
const TRAILING_PUNCTUATION = /[.,;:!?'"]+$/;
const WORD_CHAR = /[a-zA-Z0-9]/;

export function normalizeSafeUrl(rawUrl: string): string | null {
  const trimmed = rawUrl.trim();
  if (!trimmed) {
    return null;
  }

  let candidate = trimmed;
  if (/^www\./i.test(candidate)) {
    candidate = `https://${candidate}`;
  }

  if (!/^(https?:\/\/|mailto:)/i.test(candidate)) {
    return null;
  }

  try {
    const parsed = new URL(candidate);
    if (parsed.protocol === 'http:' || parsed.protocol === 'https:') {
      return parsed.hostname ? candidate : null;
    }
    if (parsed.protocol === 'mailto:') {
      return parsed.pathname ? candidate : null;
    }
    return null;
  } catch {
    return null;
  }
}

export function parseInlineMarkdown(input: string): MarkdownToken[] {
  if (!input) {
    return [];
  }
  return parseTokens(input, false, 0);
}

function parseTokens(input: string, insideLink: boolean, depth: number): MarkdownToken[] {
  if (depth >= MAX_DEPTH) {
    return [{ type: 'text', text: input }];
  }

  const tokens: MarkdownToken[] = [];
  let textBuffer = '';
  let i = 0;

  const flushText = (): void => {
    if (textBuffer) {
      tokens.push({ type: 'text', text: textBuffer });
      textBuffer = '';
    }
  };

  while (i < input.length) {
    const ch = input[i];

    // Backslash escape for markdown metacharacters
    if (ch === '\\' && i + 1 < input.length && ESCAPABLE_CHARS.has(input[i + 1])) {
      textBuffer += input[i + 1];
      i += 2;
      continue;
    }

    // Inline code: `...`
    if (ch === '`') {
      const end = input.indexOf('`', i + 1);
      if (end > i + 1) {
        flushText();
        tokens.push({ type: 'code', text: input.slice(i + 1, end) });
        i = end + 1;
        continue;
      }
    }

    // Markdown link: [label](url)
    if (!insideLink && ch === '[') {
      const linkMatch = matchMarkdownLink(input, i);
      if (linkMatch) {
        const safeHref = normalizeSafeUrl(linkMatch.url);
        if (safeHref) {
          flushText();
          const children = parseTokens(linkMatch.label, true, depth + 1);
          tokens.push({
            type: 'link',
            href: safeHref,
            children: children.length > 0 ? children : [{ type: 'text', text: linkMatch.label }],
          });
          i = linkMatch.endIndex;
          continue;
        }
      }
    }

    // Bare URL: https://..., http://..., www....
    if (!insideLink && (ch === 'h' || ch === 'H' || ch === 'w' || ch === 'W')) {
      const prevChar = i > 0 ? input[i - 1] : '';
      if (!prevChar || !WORD_CHAR.test(prevChar)) {
        const urlMatch = matchBareUrl(input, i);
        if (urlMatch) {
          const safeHref = normalizeSafeUrl(urlMatch.raw);
          if (safeHref) {
            flushText();
            tokens.push({
              type: 'link',
              href: safeHref,
              children: [{ type: 'text', text: urlMatch.raw }],
            });
            i = urlMatch.endIndex;
            continue;
          }
        }
      }
    }

    // Bold + Italic: ***...***
    if (input.startsWith('***', i)) {
      const end = findClosingDelimiter(input, '***', i + 3, false);
      if (end !== -1) {
        flushText();
        tokens.push({
          type: 'strong',
          children: [
            {
              type: 'em',
              children: parseTokens(input.slice(i + 3, end), insideLink, depth + 1),
            },
          ],
        });
        i = end + 3;
        continue;
      }
    }

    // Bold: **...** or __...__
    if (input.startsWith('**', i)) {
      const end = findClosingDelimiter(input, '**', i + 2, false);
      if (end !== -1) {
        flushText();
        tokens.push({
          type: 'strong',
          children: parseTokens(input.slice(i + 2, end), insideLink, depth + 1),
        });
        i = end + 2;
        continue;
      }
    }

    if (input.startsWith('__', i) && (i === 0 || !WORD_CHAR.test(input[i - 1]))) {
      const end = findClosingDelimiter(input, '__', i + 2, true);
      if (end !== -1) {
        flushText();
        tokens.push({
          type: 'strong',
          children: parseTokens(input.slice(i + 2, end), insideLink, depth + 1),
        });
        i = end + 2;
        continue;
      }
    }

    // Strikethrough: ~~...~~
    if (input.startsWith('~~', i)) {
      const end = findClosingDelimiter(input, '~~', i + 2, false);
      if (end !== -1) {
        flushText();
        tokens.push({
          type: 'del',
          children: parseTokens(input.slice(i + 2, end), insideLink, depth + 1),
        });
        i = end + 2;
        continue;
      }
    }

    // Italic: *...* or _..._
    if (ch === '*') {
      const end = findClosingDelimiter(input, '*', i + 1, false);
      if (end !== -1) {
        flushText();
        tokens.push({
          type: 'em',
          children: parseTokens(input.slice(i + 1, end), insideLink, depth + 1),
        });
        i = end + 1;
        continue;
      }
    }

    if (ch === '_' && (i === 0 || !WORD_CHAR.test(input[i - 1]))) {
      const end = findClosingDelimiter(input, '_', i + 1, true);
      if (end !== -1) {
        flushText();
        tokens.push({
          type: 'em',
          children: parseTokens(input.slice(i + 1, end), insideLink, depth + 1),
        });
        i = end + 1;
        continue;
      }
    }

    textBuffer += ch;
    i++;
  }

  flushText();
  return tokens;
}

function findClosingDelimiter(
  input: string,
  delimiter: string,
  contentStart: number,
  requireWordBoundary: boolean,
): number {
  if (contentStart >= input.length || /\s/.test(input[contentStart])) {
    return -1;
  }

  let searchFrom = contentStart;
  while (searchFrom < input.length) {
    const idx = input.indexOf(delimiter, searchFrom);
    if (idx === -1) {
      return -1;
    }

    // Skip escaped delimiters
    if (idx > 0 && input[idx - 1] === '\\') {
      searchFrom = idx + delimiter.length;
      continue;
    }

    // Content must be non-empty and not end with whitespace
    if (idx > contentStart && !/\s/.test(input[idx - 1])) {
      const afterIndex = idx + delimiter.length;
      if (
        !requireWordBoundary ||
        afterIndex >= input.length ||
        !WORD_CHAR.test(input[afterIndex])
      ) {
        return idx;
      }
    }

    searchFrom = idx + 1;
  }

  return -1;
}

function matchMarkdownLink(
  input: string,
  start: number,
): { label: string; url: string; endIndex: number } | null {
  // Find matching ']' supporting nested brackets
  let bracketDepth = 0;
  let closeBracket = -1;

  for (let i = start; i < input.length; i++) {
    if (input[i] === '\\' && i + 1 < input.length) {
      i++;
      continue;
    }
    if (input[i] === '[') {
      bracketDepth++;
    } else if (input[i] === ']') {
      bracketDepth--;
      if (bracketDepth === 0) {
        closeBracket = i;
        break;
      }
    }
  }

  if (closeBracket === -1 || closeBracket === start + 1 || input[closeBracket + 1] !== '(') {
    return null;
  }

  // Find matching ')' supporting balanced parentheses inside URLs
  let parenDepth = 0;
  let closeParen = -1;

  for (let i = closeBracket + 1; i < input.length; i++) {
    if (input[i] === '\\' && i + 1 < input.length) {
      i++;
      continue;
    }
    if (input[i] === '(') {
      parenDepth++;
    } else if (input[i] === ')') {
      parenDepth--;
      if (parenDepth === 0) {
        closeParen = i;
        break;
      }
    } else if (/\s/.test(input[i])) {
      return null;
    }
  }

  if (closeParen === -1) {
    return null;
  }

  const label = input.slice(start + 1, closeBracket);
  const url = input.slice(closeBracket + 2, closeParen);
  if (!label.trim() || !url.trim()) {
    return null;
  }

  return { label, url, endIndex: closeParen + 1 };
}

function matchBareUrl(input: string, start: number): { raw: string; endIndex: number } | null {
  const slice = input.slice(start);
  const match = /^(?:https?:\/\/|www\.)[^\s<>]+/i.exec(slice);
  if (!match) {
    return null;
  }

  let raw = match[0];

  // Iteratively trim trailing punctuation and unmatched closing brackets/parens
  let changed = true;
  while (changed && raw.length > 0) {
    changed = false;

    const punctMatch = TRAILING_PUNCTUATION.exec(raw);
    if (punctMatch) {
      raw = raw.slice(0, -punctMatch[0].length);
      changed = true;
    }

    const lastChar = raw[raw.length - 1];
    if (lastChar === ')' && countChar(raw, ')') > countChar(raw, '(')) {
      raw = raw.slice(0, -1);
      changed = true;
    } else if (lastChar === ']' && countChar(raw, ']') > countChar(raw, '[')) {
      raw = raw.slice(0, -1);
      changed = true;
    } else if (lastChar === '}' && countChar(raw, '}') > countChar(raw, '{')) {
      raw = raw.slice(0, -1);
      changed = true;
    }
  }

  if (!raw) {
    return null;
  }

  return { raw, endIndex: start + raw.length };
}

function countChar(str: string, ch: string): number {
  let count = 0;
  for (let i = 0; i < str.length; i++) {
    if (str[i] === ch) {
      count++;
    }
  }
  return count;
}
