import { useCallback, useEffect, useState } from 'react';
import { todoApi } from './api/todoApi';
import { FilterBar } from './components/FilterBar';
import { TodoForm } from './components/TodoForm';
import { TodoList } from './components/TodoList';
import type { PagedResponse, Todo, TodoInput, TodoQuery, TodoStatus } from './types';
import './styles.css';

const defaultQuery: TodoQuery = {
  page: 1,
  pageSize: 10,
  sortBy: 'createdAt',
  desc: true,
};

export default function App() {
  const [query, setQuery] = useState<TodoQuery>(defaultQuery);
  const [data, setData] = useState<PagedResponse<Todo> | null>(null);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  const loadTodos = useCallback(async () => {
    setIsLoading(true);
    setError(null);
    try {
      const result = await todoApi.list(query);
      setData(result);
    } catch (err) {
      setError(err instanceof Error ? err.message : 'Unable to load todos.');
    } finally {
      setIsLoading(false);
    }
  }, [query]);

  useEffect(() => {
    void loadTodos();
  }, [loadTodos]);

  async function createTodo(input: TodoInput) {
    await todoApi.create(input);
    setQuery((current) => ({ ...current, page: 1 }));
  }

  async function updateStatus(id: string, status: TodoStatus) {
    await todoApi.updateStatus(id, status);
    await loadTodos();
  }

  async function deleteTodo(id: string) {
    await todoApi.remove(id);
    await loadTodos();
  }

  const page = data?.page ?? 1;
  const totalPages = data?.totalPages ?? 0;

  return (
    <main className="app-shell">
      <header>
        <h1>Todos</h1>
      </header>

      <section className="panel">
        <h2>New task</h2>
        <TodoForm onSubmit={createTodo} />
      </section>

      <section className="panel">
        <div className="section-header">
          <h2>Tasks</h2>
          <p>{data ? `${data.totalCount} total` : 'loading...'}</p>
        </div>

        <FilterBar query={query} onChange={setQuery} />

        {error && <p className="error">{error}</p>}
        {isLoading && <p className="loading">Loading...</p>}
        {!isLoading && data && (
          <>
            <TodoList todos={data.items} onStatusChange={updateStatus} onDelete={deleteTodo} />
            <div className="pagination">
              <button
                type="button"
                disabled={page <= 1}
                onClick={() => setQuery({ ...query, page: page - 1 })}
              >
                Previous
              </button>
              <span>Page {page} of {Math.max(totalPages, 1)}</span>
              <button
                type="button"
                disabled={totalPages === 0 || page >= totalPages}
                onClick={() => setQuery({ ...query, page: page + 1 })}
              >
                Next
              </button>
            </div>
          </>
        )}
      </section>
    </main>
  );
}
