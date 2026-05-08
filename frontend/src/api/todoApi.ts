import type { PagedResponse, Todo, TodoInput, TodoQuery, TodoStatus, TodoUpdateInput } from '../types';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5090';

async function request<T>(path: string, options?: RequestInit): Promise<T> {
  const res = await fetch(`${API_BASE_URL}${path}`, {
    headers: {
      'Content-Type': 'application/json',
      ...(options?.headers ?? {}),
    },
    ...options,
  });

  if (!res.ok) {
    let message = `Request failed with ${res.status}`;
    try {
      const err = await res.json();
      message = err.message ?? message;
    } catch {
      /* not json */
    }
    throw new Error(message);
  }

  if (res.status === 204) return undefined as T;
  return res.json() as Promise<T>;
}

function qs(query: TodoQuery): string {
  const params = new URLSearchParams();
  for (const [key, value] of Object.entries(query)) {
    if (value !== undefined && value !== null && value !== '') {
      params.set(key, String(value));
    }
  }
  const s = params.toString();
  return s ? `?${s}` : '';
}

export const todoApi = {
  list(query: TodoQuery): Promise<PagedResponse<Todo>> {
    return request<PagedResponse<Todo>>(`/api/todos${qs(query)}`);
  },

  create(input: TodoInput): Promise<Todo> {
    return request<Todo>('/api/todos', {
      method: 'POST',
      body: JSON.stringify(input),
    });
  },

  update(id: string, input: TodoUpdateInput): Promise<Todo> {
    return request<Todo>(`/api/todos/${id}`, {
      method: 'PUT',
      body: JSON.stringify(input),
    });
  },

  updateStatus(id: string, status: TodoStatus): Promise<Todo> {
    return request<Todo>(`/api/todos/${id}/status`, {
      method: 'PATCH',
      body: JSON.stringify({ status }),
    });
  },

  // direct fetch here -- 204 path is simpler without the wrapper
  async remove(id: string): Promise<void> {
    const res = await fetch(`${API_BASE_URL}/api/todos/${id}`, { method: 'DELETE' });
    if (!res.ok && res.status !== 204) {
      throw new Error(`Delete failed (${res.status})`);
    }
  },
};
