import React, { useEffect, useState, useCallback } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { getProject, getTasks, createTask, deleteTask } from '../services/api';
import { Spinner, ErrorMsg, ConfirmDialog } from '../components/Common';
import { TaskCard } from '../components/TaskCard';
import { TaskForm } from '../components/TaskForm';
import { useApi } from '../hooks/useApi';
import { useAppContext } from '../context/AppContext';

export function ProjectBoard() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { notify } = useAppContext();
  const { execute, loading: saving } = useApi();

  const [project, setProject] = useState(null);
  const [tasksData, setTasksData] = useState({ data: [], page: 1, pageSize: 10, totalCount: 0, totalPages: 1 });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [confirmDelete, setConfirmDelete] = useState(null);
  const [filters, setFilters] = useState({ status: '', priority: '', sortBy: 'createdAt', sortDir: 'desc', page: 1, pageSize: 10 });

  useEffect(() => {
    getProject(id).then(setProject).catch(() => setError('Project not found'));
  }, [id]);

  const loadTasks = useCallback(() => {
    const params = Object.fromEntries(Object.entries(filters).filter(([, v]) => v !== ''));
    getTasks(id, params)
      .then(setTasksData)
      .catch(() => setError('Failed to load tasks'))
      .finally(() => setLoading(false));
  }, [id, filters]);

  useEffect(() => { loadTasks(); }, [loadTasks]);

  const handleCreate = async (data) => {
    const { data: result, errors } = await execute(createTask, id, data);
    if (errors) return { errors };
    if (result) { notify('Task created!'); setShowForm(false); loadTasks(); }
  };

  const handleDelete = async () => {
    await execute(deleteTask, confirmDelete.id);
    notify('Task deleted.', 'info');
    setConfirmDelete(null);
    loadTasks();
  };

  const setFilter = (key, value) => setFilters(f => ({ ...f, [key]: value, page: 1 }));

  if (loading && !project) return <Spinner />;
  if (error) return <ErrorMsg message={error} />;

  return (
    <div className="page">
      <div className="page-header">
        <div>
          <button className="btn btn-secondary btn-sm" onClick={() => navigate('/projects')} style={{ marginBottom: '8px' }}>
            ← Projects
          </button>
          <h1 className="page-title">{project?.name}</h1>
          {project?.description && <p style={{ color: '#6b7280' }}>{project.description}</p>}
        </div>
        <button className="btn btn-primary" onClick={() => setShowForm(true)}>+ New Task</button>
      </div>

      {showForm && (
        <div className="card" style={{ marginBottom: '24px' }}>
          <h2 className="section-title">New Task</h2>
          <TaskForm onSubmit={handleCreate} onCancel={() => setShowForm(false)} loading={saving} />
        </div>
      )}

      <div className="filters-bar">
        <select value={filters.status} onChange={e => setFilter('status', e.target.value)}>
          <option value="">All Statuses</option>
          <option value="Todo">Todo</option>
          <option value="InProgress">In Progress</option>
          <option value="Review">Review</option>
          <option value="Done">Done</option>
        </select>
        <select value={filters.priority} onChange={e => setFilter('priority', e.target.value)}>
          <option value="">All Priorities</option>
          <option value="Low">Low</option>
          <option value="Medium">Medium</option>
          <option value="High">High</option>
          <option value="Critical">Critical</option>
        </select>
        <select value={filters.sortBy} onChange={e => setFilter('sortBy', e.target.value)}>
          <option value="createdAt">Sort: Created</option>
          <option value="dueDate">Sort: Due Date</option>
          <option value="priority">Sort: Priority</option>
        </select>
        <select value={filters.sortDir} onChange={e => setFilter('sortDir', e.target.value)}>
          <option value="desc">Desc</option>
          <option value="asc">Asc</option>
        </select>
      </div>

      {loading ? <Spinner /> : (
        <>
          <div className="task-list">
            {tasksData.data?.map(task => (
              <TaskCard key={task.id} task={task} onDelete={setConfirmDelete} />
            ))}
            {tasksData.data?.length === 0 && (
              <div className="empty-state">No tasks found. Try adjusting your filters.</div>
            )}
          </div>

          {tasksData.totalPages > 1 && (
            <div className="pagination">
              <button
                className="btn btn-secondary btn-sm"
                disabled={filters.page <= 1}
                onClick={() => setFilters(f => ({ ...f, page: f.page - 1 }))}
              >← Prev</button>
              <span>Page {tasksData.page} of {tasksData.totalPages} ({tasksData.totalCount} tasks)</span>
              <button
                className="btn btn-secondary btn-sm"
                disabled={filters.page >= tasksData.totalPages}
                onClick={() => setFilters(f => ({ ...f, page: f.page + 1 }))}
              >Next →</button>
            </div>
          )}
        </>
      )}

      {confirmDelete && (
        <ConfirmDialog
          message={`Delete task "${confirmDelete.title}"?`}
          onConfirm={handleDelete}
          onCancel={() => setConfirmDelete(null)}
        />
      )}
    </div>
  );
}
