export type TodoPriority = 'Low' | 'Medium' | 'High';
export type TodoStatus = 'Active' | 'Completed' | 'Archived';

export interface Todo {
  id: string;
  title: string;
  description?: string | null;
  dueDate?: string | null;
  priority: TodoPriority;
  status: TodoStatus;
  createdAt: string;
  updatedAt: string;
  completedAt?: string | null;
}

export interface TodoInput {
  title: string;
  description?: string | null;
  dueDate?: string | null;
  priority: TodoPriority;
}

export interface TodoUpdateInput extends TodoInput {
  status: TodoStatus;
}

export interface TodoQuery {
  search?: string;
  status?: TodoStatus | '';
  priority?: TodoPriority | '';
  page?: number;
  pageSize?: number;
  sortBy?: string;
  desc?: boolean;
}

export interface PagedResponse<T> {
  items: T[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}
