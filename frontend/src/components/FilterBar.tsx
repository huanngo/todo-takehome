import type { TodoPriority, TodoQuery, TodoStatus } from '../types';

const statuses: Array<TodoStatus | ''> = ['', 'Active', 'Completed', 'Archived'];
const priorities: Array<TodoPriority | ''> = ['', 'Low', 'Medium', 'High'];

interface FilterBarProps {
  query: TodoQuery;
  onChange: (query: TodoQuery) => void;
}

export const FilterBar = ({ query, onChange }: FilterBarProps) => (
  <section className="filter-bar" aria-label="Todo filters">
    <input
      value={query.search ?? ''}
      onChange={(e) => onChange({ ...query, search: e.target.value, page: 1 })}
      placeholder="Search tasks"
    />

    <select
      value={query.status ?? ''}
      onChange={(e) => onChange({ ...query, status: e.target.value as TodoStatus | '', page: 1 })}
    >
      {statuses.map((s) => (
        <option key={s || 'all'} value={s}>{s || 'All statuses'}</option>
      ))}
    </select>

    <select
      value={query.priority ?? ''}
      onChange={(e) => onChange({ ...query, priority: e.target.value as TodoPriority | '', page: 1 })}
    >
      {priorities.map((p) => (
        <option key={p || 'all'} value={p}>{p || 'All priorities'}</option>
      ))}
    </select>

    <select
      value={query.sortBy ?? 'createdAt'}
      onChange={(e) => onChange({ ...query, sortBy: e.target.value, page: 1 })}
    >
      <option value="createdAt">Created date</option>
      <option value="dueDate">Due date</option>
      <option value="priority">Priority</option>
      <option value="title">Title</option>
    </select>
  </section>
);
