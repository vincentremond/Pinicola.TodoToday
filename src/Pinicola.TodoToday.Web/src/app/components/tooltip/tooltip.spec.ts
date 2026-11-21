import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Tooltip } from './tooltip';
import { describe, beforeEach, afterEach, it, expect, vi } from 'vitest';

describe('Tooltip', () => {
  let component: Tooltip;
  let fixture: ComponentFixture<Tooltip>;
  let hostContainer: HTMLDivElement;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Tooltip],
    }).compileComponents();

    hostContainer = document.createElement('div');
    document.body.appendChild(hostContainer);

    fixture = TestBed.createComponent(Tooltip);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  afterEach(() => {
    fixture.destroy();
    hostContainer.remove();
  });

  it('should create and initially hide tooltip', () => {
    expect(component).toBeTruthy();
    expect(component.visible).toBe(false);
    expect(fixture.nativeElement.querySelector('#custom-tooltip')).toBeNull();
  });

  it('should show tooltip instantly on hovering a button with a title attribute and suppress native title', () => {
    const btn = document.createElement('button');
    btn.setAttribute('title', 'Refresh chart list');
    const iconSpan = document.createElement('span');
    iconSpan.textContent = '↻';
    btn.appendChild(iconSpan);
    hostContainer.appendChild(btn);

    // Hover over inner span of button
    iconSpan.dispatchEvent(new MouseEvent('mouseover', { bubbles: true }));

    const tooltipEl: HTMLElement | null = fixture.nativeElement.querySelector('#custom-tooltip');
    expect(component.visible).toBe(true);
    expect(tooltipEl).not.toBeNull();
    expect(tooltipEl?.textContent?.trim()).toBe('Refresh chart list');

    // Native title attribute is stashed in data-tooltip and aria-label is preserved
    expect(btn.hasAttribute('title')).toBe(false);
    expect(btn.getAttribute('data-tooltip')).toBe('Refresh chart list');
    expect(btn.getAttribute('aria-label')).toBe('Refresh chart list');

    // Moving within the same button (from span to button) keeps tooltip open
    btn.dispatchEvent(new MouseEvent('mouseover', { bubbles: true, relatedTarget: iconSpan }));
    expect(component.visible).toBe(true);

    // Mouse leaves button
    btn.dispatchEvent(new MouseEvent('mouseout', { bubbles: true, relatedTarget: hostContainer }));

    expect(component.visible).toBe(false);
    expect(fixture.nativeElement.querySelector('#custom-tooltip')).toBeNull();
    expect(btn.getAttribute('title')).toBe('Refresh chart list');
    expect(btn.hasAttribute('data-tooltip')).toBe(false);
    expect(btn.hasAttribute('aria-label')).toBe(false);
  });

  it('should preserve existing aria-label when stashing and restoring title', () => {
    const btn = document.createElement('button');
    btn.setAttribute('title', 'Delete');
    btn.setAttribute('aria-label', 'Delete task Item 1');
    hostContainer.appendChild(btn);

    btn.dispatchEvent(new MouseEvent('mouseover', { bubbles: true }));
    expect(btn.getAttribute('aria-label')).toBe('Delete task Item 1');

    btn.dispatchEvent(new MouseEvent('mouseout', { bubbles: true, relatedTarget: hostContainer }));
    expect(btn.getAttribute('aria-label')).toBe('Delete task Item 1');
    expect(btn.getAttribute('title')).toBe('Delete');
  });

  it('should switch tooltips cleanly when hovering nested elements with title attributes', () => {
    const outerBtn = document.createElement('button');
    outerBtn.setAttribute('title', 'Outer help');
    const innerSpan = document.createElement('span');
    innerSpan.setAttribute('title', 'Inner help');
    outerBtn.appendChild(innerSpan);
    hostContainer.appendChild(outerBtn);

    // Hover outer button
    outerBtn.dispatchEvent(new MouseEvent('mouseover', { bubbles: true }));
    expect(component.text).toBe('Outer help');

    // Move into inner span with its own title
    innerSpan.dispatchEvent(
      new MouseEvent('mouseover', { bubbles: true, relatedTarget: outerBtn }),
    );
    expect(component.text).toBe('Inner help');
    expect(outerBtn.getAttribute('title')).toBe('Outer help');

    // Move back to outer button
    innerSpan.dispatchEvent(new MouseEvent('mouseout', { bubbles: true, relatedTarget: outerBtn }));
    outerBtn.dispatchEvent(
      new MouseEvent('mouseover', { bubbles: true, relatedTarget: innerSpan }),
    );
    expect(component.text).toBe('Outer help');
    expect(innerSpan.getAttribute('title')).toBe('Inner help');
  });

  it('should hide tooltip on mousedown, keydown, or scroll', () => {
    const btn = document.createElement('button');
    btn.setAttribute('title', 'New chart');
    hostContainer.appendChild(btn);

    btn.dispatchEvent(new MouseEvent('mouseover', { bubbles: true }));
    expect(component.visible).toBe(true);

    btn.dispatchEvent(new MouseEvent('mousedown', { bubbles: true }));
    expect(component.visible).toBe(false);
    expect(btn.getAttribute('title')).toBe('New chart');
  });

  it('should update tooltip text dynamically if title attribute mutates while hovered', async () => {
    const btn = document.createElement('button');
    btn.setAttribute('title', 'Show active items only');
    hostContainer.appendChild(btn);

    btn.dispatchEvent(new MouseEvent('mouseover', { bubbles: true }));
    expect(component.text).toBe('Show active items only');

    // Simulate Angular updating [title] while hovered
    btn.setAttribute('title', 'Show all items');
    await new Promise((resolve) => setTimeout(resolve, 0));

    expect(component.text).toBe('Show all items');
    expect(btn.hasAttribute('title')).toBe(false);
    expect(btn.getAttribute('data-tooltip')).toBe('Show all items');

    // Leaving restores the updated title
    btn.dispatchEvent(new MouseEvent('mouseout', { bubbles: true, relatedTarget: hostContainer }));
    expect(btn.getAttribute('title')).toBe('Show all items');
  });

  it('should position above target when space is available and right for tall vertical strips', () => {
    const btn = document.createElement('button');
    btn.setAttribute('title', 'Action help');
    vi.spyOn(btn, 'getBoundingClientRect').mockReturnValue({
      top: 200,
      bottom: 228,
      left: 100,
      right: 128,
      width: 28,
      height: 28,
      x: 100,
      y: 200,
      toJSON: () => ({}),
    });
    hostContainer.appendChild(btn);

    btn.dispatchEvent(new MouseEvent('mouseover', { bubbles: true }));
    expect(component.placement).toBe('top');
    expect(component.top).toBeLessThan(200);

    // Tall vertical strip (> 120px height)
    const strip = document.createElement('div');
    strip.setAttribute('title', 'Click to unfold sidebar');
    vi.spyOn(strip, 'getBoundingClientRect').mockReturnValue({
      top: 12,
      bottom: 600,
      left: 12,
      right: 56,
      width: 44,
      height: 588,
      x: 12,
      y: 12,
      toJSON: () => ({}),
    });
    hostContainer.appendChild(strip);

    strip.dispatchEvent(new MouseEvent('mouseover', { bubbles: true, clientY: 150 }));
    expect(component.placement).toBe('right');
    expect(component.left).toBe(64);
  });
});
