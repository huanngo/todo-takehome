import type { Todo, TodoStatus } from '../types';

interface TodoListProps {
  todos: Todo[];
  onStatusChange: (id: string, status: TodoStatus) => Promise<void>;
  onDelete: (id: string) => Promise<void>;
}

export function TodoList({ todos, onStatusChange, onDelete }: TodoListProps) {
  if (todos.length === 0) {
    return <p className="empty-state">No tasks match the current filters.</p>;
  }

  return (
    <div className="todo-list">
      {todos.map((todo) => (
        <article className="todo-card" key={todo.id}>
          <div className="todo-card-header">
            <div>
              <h3>{todo.title}</h3>
              {todo.description && <p>{todo.description}</p>}
            </div>
            <span className={`badge priority-${todo.priority.toLowerCase()}`}>{todo.priority}</span>
          </div>

          <div className="todo-meta">
            <span>Status: {todo.status}</span>
            {todo.dueDate && <span>Due: {todo.dueDate}</span>}
          </div>

          <div className="todo-actions">
            <button
              type="button"
              disabled={todo.status === 'Completed'}
              onClick={() => onStatusChange(todo.id, 'Completed')}
            >
              Complete
            </button>
            <button
              type="button"
              disabled={todo.status === 'Active'}
              onClick={() => onStatusChange(todo.id, 'Active')}
            >
              Reopen
            </button>
            <button type="button" className="danger" onClick={() => onDelete(todo.id)}>
              Delete
            </button>
          </div>
        </article>
      ))}
    </div>
  );
}
