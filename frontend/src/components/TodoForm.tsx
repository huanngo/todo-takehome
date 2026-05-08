import { FormEvent, useState } from 'react';
import type { TodoInput, TodoPriority } from '../types';

const priorities: TodoPriority[] = ['Low', 'Medium', 'High'];

interface TodoFormProps {
  onSubmit: (input: TodoInput) => Promise<void>;
}

export function TodoForm({ onSubmit }: TodoFormProps) {
  const [title, setTitle] = useState('');
  const [description, setDescription] = useState('');
  const [dueDate, setDueDate] = useState('');
  const [priority, setPriority] = useState<TodoPriority>('Medium');
  const [isSaving, setIsSaving] = useState(false);
  const [error, setError] = useState<string | null>(null);

  async function handleSubmit(event: FormEvent) {
    event.preventDefault();
    setError(null);

    if (!title.trim()) {
      setError('Title is required.');
      return;
    }

    setIsSaving(true);
    try {
      await onSubmit({
        title: title.trim(),
        description: description.trim() || null,
        dueDate: dueDate || null,
        priority,
      });

      setTitle('');
      setDescription('');
      setDueDate('');
      setPriority('Medium');
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unable to save todo.');
    } finally {
      setIsSaving(false);
    }
  }

  return (
    <form className="todo-form" onSubmit={handleSubmit}>
      <div className="form-row">
        <label>
          Title
          <input
            value={title}
            maxLength={120}
            onChange={(event) => setTitle(event.target.value)}
            placeholder="e.g. Buy milk"
          />
        </label>
      </div>

      <div className="form-row">
        <label>
          Description
          <textarea
            value={description}
            maxLength={1000}
            onChange={(event) => setDescription(event.target.value)}
            placeholder="Optional"
          />
        </label>
      </div>

      <div className="form-grid">
        <label>
          Due date
          <input type="date" value={dueDate} onChange={(event) => setDueDate(event.target.value)} />
        </label>

        <label>
          Priority
          <select value={priority} onChange={(event) => setPriority(event.target.value as TodoPriority)}>
            {priorities.map((item) => (
              <option key={item} value={item}>{item}</option>
            ))}
          </select>
        </label>
      </div>

      {error && <p className="error">{error}</p>}

      <button type="submit" disabled={isSaving}>
        {isSaving ? 'Adding...' : 'Add task'}
      </button>
    </form>
  );
}
