import { describe, expect, it } from 'vitest';
import { normalizeSafeUrl, parseInlineMarkdown } from './inline-markdown';

describe('inline-markdown', () => {
  describe('normalizeSafeUrl', () => {
    it('should accept http, https, and mailto URLs', () => {
      expect(normalizeSafeUrl('https://example.com')).toBe('https://example.com');
      expect(normalizeSafeUrl('http://localhost:5000/api')).toBe('http://localhost:5000/api');
      expect(normalizeSafeUrl('mailto:test@example.com')).toBe('mailto:test@example.com');
    });

    it('should normalize www. URLs to https://', () => {
      expect(normalizeSafeUrl('www.example.com/docs')).toBe('https://www.example.com/docs');
    });

    it('should reject unsafe or invalid URLs', () => {
      expect(normalizeSafeUrl('javascript:alert(1)')).toBeNull();
      expect(normalizeSafeUrl('data:text/html,<script>alert(1)</script>')).toBeNull();
      expect(normalizeSafeUrl('vbscript:msgbox(1)')).toBeNull();
      expect(normalizeSafeUrl('ftp://example.com')).toBeNull();
      expect(normalizeSafeUrl('not-a-url')).toBeNull();
      expect(normalizeSafeUrl('')).toBeNull();
    });
  });

  describe('parseInlineMarkdown', () => {
    it('should return empty array for empty input', () => {
      expect(parseInlineMarkdown('')).toEqual([]);
    });

    it('should parse plain text', () => {
      expect(parseInlineMarkdown('Buy groceries')).toEqual([
        { type: 'text', text: 'Buy groceries' },
      ]);
    });

    it('should auto-link bare URLs and strip trailing punctuation', () => {
      expect(parseInlineMarkdown('Check https://example.com/path?a=1.')).toEqual([
        { type: 'text', text: 'Check ' },
        {
          type: 'link',
          href: 'https://example.com/path?a=1',
          children: [{ type: 'text', text: 'https://example.com/path?a=1' }],
        },
        { type: 'text', text: '.' },
      ]);
    });

    it('should handle bare URLs inside parentheses and with balanced parentheses', () => {
      expect(parseInlineMarkdown('(https://example.com)')).toEqual([
        { type: 'text', text: '(' },
        {
          type: 'link',
          href: 'https://example.com',
          children: [{ type: 'text', text: 'https://example.com' }],
        },
        { type: 'text', text: ')' },
      ]);

      expect(parseInlineMarkdown('See https://en.wikipedia.org/wiki/Foo_(bar)!')).toEqual([
        { type: 'text', text: 'See ' },
        {
          type: 'link',
          href: 'https://en.wikipedia.org/wiki/Foo_(bar)',
          children: [{ type: 'text', text: 'https://en.wikipedia.org/wiki/Foo_(bar)' }],
        },
        { type: 'text', text: '!' },
      ]);
    });

    it('should auto-link www. URLs', () => {
      expect(parseInlineMarkdown('Visit www.example.com today')).toEqual([
        { type: 'text', text: 'Visit ' },
        {
          type: 'link',
          href: 'https://www.example.com',
          children: [{ type: 'text', text: 'www.example.com' }],
        },
        { type: 'text', text: ' today' },
      ]);
    });

    it('should parse markdown links with formatted labels', () => {
      expect(parseInlineMarkdown('Read [**API** docs](https://example.com/docs)')).toEqual([
        { type: 'text', text: 'Read ' },
        {
          type: 'link',
          href: 'https://example.com/docs',
          children: [
            { type: 'strong', children: [{ type: 'text', text: 'API' }] },
            { type: 'text', text: ' docs' },
          ],
        },
      ]);
    });

    it('should render unsafe markdown links as plain text', () => {
      expect(parseInlineMarkdown('Click [here](javascript:alert(1))')).toEqual([
        { type: 'text', text: 'Click [here](javascript:alert(1))' },
      ]);
    });

    it('should parse bold, italic, bold+italic, strikethrough, and inline code', () => {
      expect(parseInlineMarkdown('**bold** and __also bold__')).toEqual([
        { type: 'strong', children: [{ type: 'text', text: 'bold' }] },
        { type: 'text', text: ' and ' },
        { type: 'strong', children: [{ type: 'text', text: 'also bold' }] },
      ]);

      expect(parseInlineMarkdown('*italic* and _also italic_')).toEqual([
        { type: 'em', children: [{ type: 'text', text: 'italic' }] },
        { type: 'text', text: ' and ' },
        { type: 'em', children: [{ type: 'text', text: 'also italic' }] },
      ]);

      expect(parseInlineMarkdown('***both***')).toEqual([
        {
          type: 'strong',
          children: [{ type: 'em', children: [{ type: 'text', text: 'both' }] }],
        },
      ]);

      expect(parseInlineMarkdown('~~old~~ new')).toEqual([
        { type: 'del', children: [{ type: 'text', text: 'old' }] },
        { type: 'text', text: ' new' },
      ]);

      expect(parseInlineMarkdown('Run `npm test` now')).toEqual([
        { type: 'text', text: 'Run ' },
        { type: 'code', text: 'npm test' },
        { type: 'text', text: ' now' },
      ]);
    });

    it('should not parse markdown or links inside inline code', () => {
      expect(parseInlineMarkdown('Use `**not bold** https://example.com`')).toEqual([
        { type: 'text', text: 'Use ' },
        { type: 'code', text: '**not bold** https://example.com' },
      ]);
    });

    it('should not italicize snake_case identifiers', () => {
      expect(parseInlineMarkdown('Fix my_variable_name bug')).toEqual([
        { type: 'text', text: 'Fix my_variable_name bug' },
      ]);
    });

    it('should handle backslash escapes and unclosed delimiters gracefully', () => {
      expect(parseInlineMarkdown('\\*not italic\\* and *unclosed')).toEqual([
        { type: 'text', text: '*not italic* and *unclosed' },
      ]);
    });
  });
});
