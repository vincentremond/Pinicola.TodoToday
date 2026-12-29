export enum TodoItemStatus {
  Active = 'active',
  Done = 'done',
  Cancelled = 'cancelled',
  Postponed = 'postponed',
}

export enum QuadrantType {
  UrgentImportant = 'urgentImportant',
  ImportantNotUrgent = 'importantNotUrgent',
  UrgentNotImportant = 'urgentNotImportant',
  NotUrgentNotImportant = 'notUrgentNotImportant',
  Inbox = 'inbox',
}

export type QuadrantKey = QuadrantType;

export enum RecurrencePattern {
  Daily = 'daily',
  WorkingDays = 'workingDays',
  Weekly = 'weekly',
  Monthly = 'monthly',
  MonthlyWorkingDayFromStart = 'monthlyWorkingDayFromStart',
  MonthlyWorkingDayBeforeEnd = 'monthlyWorkingDayBeforeEnd',
  Yearly = 'yearly',
}

export interface RecurrenceRule {
  pattern: RecurrencePattern;
  interval: number;
  offset: number | null;
}

export interface DueDate {
  date: string;
  recurrence: RecurrenceRule | null;
}

export interface TodoItem {
  id: string;
  title: string;
  description: string;
  dueDate: DueDate | null;
  status: TodoItemStatus;
  isStarted: boolean;
  sortOrder: number;
  createdAt: string;
  updatedAt: string;
}

export interface Quadrants {
  urgentImportant: TodoItem[];
  importantNotUrgent: TodoItem[];
  urgentNotImportant: TodoItem[];
  notUrgentNotImportant: TodoItem[];
  inbox: TodoItem[];
}

export interface Chart {
  id: string;
  name: string;
  createdAt: string;
  updatedAt: string;
  isReadOnly: boolean;
  quadrants: Quadrants;
}

export interface ChartSummary {
  id: string;
  name: string;
  createdAt: string;
  updatedAt: string;
  isReadOnly: boolean;
  itemCount: number;
  activeItemCount: number;
}

export interface CreateChartRequest {
  name: string;
}

export interface CreateTodoItemRequest {
  title: string;
  description?: string;
  dueDate?: DueDate | null;
  quadrant: QuadrantKey;
}

export interface UpdateTodoItemRequest {
  title?: string;
  description?: string;
  dueDate?: DueDate | null;
  clearDueDate?: boolean;
  status?: TodoItemStatus;
  isStarted?: boolean;
}

export interface MoveTodoItemRequest {
  targetQuadrant: QuadrantKey;
  targetIndex: number;
}

export interface ReorderRequest {
  urgentImportant: string[];
  importantNotUrgent: string[];
  urgentNotImportant: string[];
  notUrgentNotImportant: string[];
  inbox: string[];
}

export interface QuadrantConfig {
  key: QuadrantKey;
  label: string;
  subtitle: string;
  icon: string;
  accentColor: string;
  accentColorRgb: string;
}

export const QUADRANT_CONFIGS: QuadrantConfig[] = [
  {
    key: QuadrantType.UrgentImportant,
    label: 'Do',
    subtitle: 'Urgent & Important',
    icon: '\u{f0238}', // nf-md-fire
    accentColor: '#ef4444',
    accentColorRgb: '239, 68, 68',
  },
  {
    key: QuadrantType.ImportantNotUrgent,
    label: 'Schedule',
    subtitle: 'Important, Not Urgent',
    icon: '\u{f00ed}', // nf-md-calendar_month
    accentColor: '#3b82f6',
    accentColorRgb: '59, 130, 246',
  },
  {
    key: QuadrantType.UrgentNotImportant,
    label: 'Delegate',
    subtitle: 'Urgent, Not Important',
    icon: '\u{f0142}', // nf-md-account_arrow_right
    accentColor: '#f59e0b',
    accentColorRgb: '245, 158, 11',
  },
  {
    key: QuadrantType.NotUrgentNotImportant,
    label: 'Eliminate',
    subtitle: 'Not Urgent, Not Important',
    icon: '\u{f0a79}', // nf-md-delete
    accentColor: '#6b7280',
    accentColorRgb: '107, 114, 128',
  },
  {
    key: QuadrantType.Inbox,
    label: 'Inbox',
    subtitle: 'Unsorted Tasks',
    icon: '\udb80\udefb', // nf-md-inbox_arrow_down
    accentColor: '#a78bfa',
    accentColorRgb: '167, 139, 250',
  },
];
