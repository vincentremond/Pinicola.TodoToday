import { NgTemplateOutlet } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { MarkdownToken, parseInlineMarkdown } from '../../utils/inline-markdown';

@Component({
  selector: 'app-task-markdown',
  standalone: true,
  imports: [NgTemplateOutlet],
  templateUrl: './task-markdown.html',
  styleUrl: './task-markdown.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TaskMarkdownComponent {
  readonly text = input<string>('');
  readonly interactiveLinks = input<boolean>(true);

  readonly tokens = computed<MarkdownToken[]>(() => parseInlineMarkdown(this.text()));

  onLinkEvent(event: Event): void {
    event.stopPropagation();
  }
}
