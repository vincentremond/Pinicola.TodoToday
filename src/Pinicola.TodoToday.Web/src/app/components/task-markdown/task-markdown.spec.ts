import { ComponentFixture, TestBed } from '@angular/core/testing';
import { describe, beforeEach, expect, it, vi } from 'vitest';
import { TaskMarkdownComponent } from './task-markdown';

describe('TaskMarkdownComponent', () => {
  let fixture: ComponentFixture<TaskMarkdownComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TaskMarkdownComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(TaskMarkdownComponent);
  });

  it('should render plain text', () => {
    fixture.componentRef.setInput('text', 'Plain task title');
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent.trim()).toBe('Plain task title');
    expect(fixture.nativeElement.querySelector('a')).toBeNull();
  });

  it('should render clickable links for bare URLs and markdown links', () => {
    fixture.componentRef.setInput(
      'text',
      'Check [Docs](https://example.com/docs) and https://example.org',
    );
    fixture.detectChanges();

    const links = fixture.nativeElement.querySelectorAll(
      'a.md-link',
    ) as NodeListOf<HTMLAnchorElement>;
    expect(links.length).toBe(2);

    expect(links[0].textContent?.trim()).toBe('Docs');
    expect(links[0].getAttribute('href')).toBe('https://example.com/docs');
    expect(links[0].getAttribute('target')).toBe('_blank');
    expect(links[0].getAttribute('rel')).toBe('noopener noreferrer');

    expect(links[1].textContent?.trim()).toBe('https://example.org');
    expect(links[1].getAttribute('href')).toBe('https://example.org');
  });

  it('should render basic markdown formatting elements', () => {
    fixture.componentRef.setInput('text', '**bold** *italic* ~~strike~~ `code`');
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('strong')?.textContent?.trim()).toBe('bold');
    expect(fixture.nativeElement.querySelector('em')?.textContent?.trim()).toBe('italic');
    expect(fixture.nativeElement.querySelector('del')?.textContent?.trim()).toBe('strike');
    expect(fixture.nativeElement.querySelector('code')?.textContent?.trim()).toBe('code');
  });

  it('should stop propagation on link click, mousedown, and dblclick', () => {
    fixture.componentRef.setInput('text', 'Open https://example.com');
    fixture.detectChanges();

    const link = fixture.nativeElement.querySelector('a.md-link') as HTMLAnchorElement;
    for (const eventType of ['click', 'mousedown', 'dblclick']) {
      const event = new MouseEvent(eventType, { bubbles: true, cancelable: true });
      const stopSpy = vi.spyOn(event, 'stopPropagation');
      link.dispatchEvent(event);
      expect(stopSpy).toHaveBeenCalled();
    }
  });

  it('should render static spans instead of anchor tags when interactiveLinks is false', () => {
    fixture.componentRef.setInput('text', 'Check [Docs](https://example.com/docs)');
    fixture.componentRef.setInput('interactiveLinks', false);
    fixture.detectChanges();

    expect(fixture.nativeElement.querySelector('a')).toBeNull();
    const staticLink = fixture.nativeElement.querySelector('span.md-link-static');
    expect(staticLink).not.toBeNull();
    expect(staticLink.textContent?.trim()).toBe('Docs');
  });
});
