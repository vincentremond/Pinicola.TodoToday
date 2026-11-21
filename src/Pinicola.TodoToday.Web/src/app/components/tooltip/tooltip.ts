import {
  ChangeDetectorRef,
  Component,
  ElementRef,
  OnDestroy,
  OnInit,
  ViewChild,
} from '@angular/core';

export type TooltipPlacement = 'top' | 'bottom' | 'right';

@Component({
  selector: 'app-tooltip',
  standalone: true,
  templateUrl: './tooltip.html',
  styleUrl: './tooltip.scss',
})
export class Tooltip implements OnInit, OnDestroy {
  @ViewChild('tooltipEl') tooltipEl?: ElementRef<HTMLElement>;

  visible = false;
  text = '';
  top = 0;
  left = 0;
  placement: TooltipPlacement = 'top';

  private activeElement: HTMLElement | null = null;
  private mutationObserver: MutationObserver | null = null;

  private readonly onMouseOverBound = (event: MouseEvent) => this.onMouseOver(event);
  private readonly onMouseOutBound = (event: MouseEvent) => this.onMouseOut(event);
  private readonly onDismissBound = () => this.hide();

  constructor(private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    document.addEventListener('mouseover', this.onMouseOverBound, true);
    document.addEventListener('mouseout', this.onMouseOutBound, true);
    document.addEventListener('mousedown', this.onDismissBound, true);
    document.addEventListener('keydown', this.onDismissBound, true);
    document.addEventListener('scroll', this.onDismissBound, true);
    window.addEventListener('blur', this.onDismissBound);
  }

  ngOnDestroy(): void {
    this.hide();
    document.removeEventListener('mouseover', this.onMouseOverBound, true);
    document.removeEventListener('mouseout', this.onMouseOutBound, true);
    document.removeEventListener('mousedown', this.onDismissBound, true);
    document.removeEventListener('keydown', this.onDismissBound, true);
    document.removeEventListener('scroll', this.onDismissBound, true);
    window.removeEventListener('blur', this.onDismissBound);
  }

  private onMouseOver(event: MouseEvent): void {
    const targetNode = event.target;
    if (!(targetNode instanceof Element)) {
      return;
    }

    const tooltipTarget = targetNode.closest('[title], [data-tooltip]') as HTMLElement | null;
    if (tooltipTarget === this.activeElement) {
      return;
    }

    if (!tooltipTarget) {
      this.hide();
      return;
    }

    this.activateElement(tooltipTarget, event);
  }

  private onMouseOut(event: MouseEvent): void {
    if (!this.activeElement) {
      return;
    }

    const related = event.relatedTarget;
    if (related instanceof Node && this.activeElement.contains(related)) {
      return;
    }

    if (related instanceof Element) {
      const nextTarget = related.closest('[title], [data-tooltip]') as HTMLElement | null;
      if (nextTarget === this.activeElement) {
        return;
      }
    }

    this.hide();
  }

  private activateElement(target: HTMLElement, event?: MouseEvent): void {
    if (this.activeElement && this.activeElement !== target) {
      this.restoreElement(this.activeElement);
    }

    const rawText = target.getAttribute('title') ?? target.getAttribute('data-tooltip') ?? '';
    const trimmed = rawText.trim();
    if (!trimmed) {
      this.hide();
      return;
    }

    if (target.hasAttribute('title')) {
      target.setAttribute('data-tooltip', rawText);
      if (!target.hasAttribute('aria-label')) {
        target.setAttribute('aria-label', trimmed);
        target.setAttribute('data-tooltip-aria', 'true');
      }
      target.removeAttribute('title');
    }

    this.activeElement = target;
    this.text = trimmed;
    this.visible = true;

    this.observeTitleChanges(target);

    this.cdr.detectChanges();
    this.updatePosition(target, event);
    this.cdr.detectChanges();
  }

  private observeTitleChanges(target: HTMLElement): void {
    this.disconnectObserver();
    if (typeof MutationObserver === 'undefined') {
      return;
    }

    this.mutationObserver = new MutationObserver(() => {
      if (this.activeElement !== target) {
        return;
      }
      const updatedTitle = target.getAttribute('title');
      if (updatedTitle === null) {
        return;
      }

      const trimmed = updatedTitle.trim();
      if (!trimmed) {
        this.hide();
        return;
      }

      target.setAttribute('data-tooltip', updatedTitle);
      if (target.hasAttribute('data-tooltip-aria')) {
        target.setAttribute('aria-label', trimmed);
      }
      target.removeAttribute('title');

      this.text = trimmed;
      this.cdr.detectChanges();
      this.updatePosition(target);
      this.cdr.detectChanges();
    });

    this.mutationObserver.observe(target, {
      attributes: true,
      attributeFilter: ['title'],
    });
  }

  private disconnectObserver(): void {
    if (this.mutationObserver) {
      this.mutationObserver.disconnect();
      this.mutationObserver = null;
    }
  }

  private restoreElement(target: HTMLElement): void {
    this.disconnectObserver();
    const stashed = target.getAttribute('data-tooltip');
    if (stashed !== null) {
      target.setAttribute('title', stashed);
      target.removeAttribute('data-tooltip');
    }
    if (target.hasAttribute('data-tooltip-aria')) {
      target.removeAttribute('aria-label');
      target.removeAttribute('data-tooltip-aria');
    }
  }

  hide(): void {
    if (this.activeElement) {
      this.restoreElement(this.activeElement);
      this.activeElement = null;
    } else {
      this.disconnectObserver();
    }

    if (this.visible || this.text) {
      this.visible = false;
      this.text = '';
      this.cdr.detectChanges();
    }
  }

  private updatePosition(target: HTMLElement, event?: MouseEvent): void {
    const rect = target.getBoundingClientRect();
    const tooltipNative = this.tooltipEl?.nativeElement;
    const tooltipWidth = tooltipNative?.offsetWidth ?? 0;
    const tooltipHeight = tooltipNative?.offsetHeight ?? 0;
    const viewportWidth = window.innerWidth || 1024;
    const viewportHeight = window.innerHeight || 768;
    const gap = 8;
    const edgePadding = 8;

    // For tall vertical strips (e.g. folded sidebar or quadrant strip), place to the right
    if (rect.height > 120) {
      this.placement = 'right';
      const anchorY = event?.clientY ?? rect.top + 32;
      const unclampedTop = anchorY - tooltipHeight / 2;
      const maxTop = Math.max(edgePadding, viewportHeight - tooltipHeight - edgePadding);
      this.top = Math.max(edgePadding, Math.min(unclampedTop, maxTop));

      const rightPos = rect.right + gap;
      if (rightPos + tooltipWidth + edgePadding <= viewportWidth) {
        this.left = rightPos;
      } else {
        this.left = Math.max(edgePadding, rect.left - tooltipWidth - gap);
      }
      return;
    }

    const centerX = rect.left + rect.width / 2;
    const maxLeft = Math.max(edgePadding, viewportWidth - tooltipWidth - edgePadding);
    this.left = Math.max(edgePadding, Math.min(centerX - tooltipWidth / 2, maxLeft));

    const topAbove = rect.top - tooltipHeight - gap;
    if (topAbove >= edgePadding) {
      this.placement = 'top';
      this.top = topAbove;
    } else {
      this.placement = 'bottom';
      const maxTop = Math.max(edgePadding, viewportHeight - tooltipHeight - edgePadding);
      this.top = Math.max(edgePadding, Math.min(rect.bottom + gap, maxTop));
    }
  }
}
