import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { getProjects, createProject, updateProject, deleteProject } from '../services/api';
import { Spinner, ErrorMsg, ConfirmDialog } from '../components/Common';
import { ProjectForm } from '../components/ProjectForm';
import { useApi } from '../hooks/useApi';
import { useAppContext } from '../context/AppContext';

export function ProjectList() {
  const [projects, setProjects] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [showForm, setShowForm] = useState(false);
  const [editProject, setEditProject] = useState(null);
  const [confirmDelete, setConfirmDelete] = useState(null);
  const { execute, loading: saving } = useApi();
  const { notify } = useAppContext();
  const navigate = useNavigate();

  const load = () => {
    setLoading(true);
    getProjects()
      .then(setProjects)
      .catch(() => setError('Failed to load projects'))
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(); }, []);

  const handleCreate = async (data) => {
    const { data: result, errors } = await execute(createProject, data);
    if (errors) return { errors };
    if (result) { notify('Project created!'); setShowForm(false); load(); }
  };

  const handleUpdate = async (data) => {
    const { errors } = await execute(updateProject, editProject.id, data);
    if (errors) return { errors };
    notify('Project updated!');
    setEditProject(null);
    load();
  };

  const handleDelete = async () => {
    await execute(deleteProject, confirmDelete.id);
    notify('Project deleted.', 'info');
    setConfirmDelete(null);
    load();
  };

  if (loading) return <Spinner />;

  return (
    <div className="page">
      <div className="page-header">
        <h1 className="page-title">Projects</h1>
        <button className="btn btn-primary" onClick={() => setShowForm(true)}>+ New Project</button>
      </div>

      <ErrorMsg message={error} />

      {showForm && (
        <div className="card" style={{ marginBottom: '24px' }}>
          <h2 className="section-title">New Project</h2>
          <ProjectForm onSubmit={handleCreate} onCancel={() => setShowForm(false)} loading={saving} />
        </div>
      )}

      {editProject && (
        <div className="modal-overlay">
          <div className="modal">
            <h2 className="section-title">Edit Project</h2>
            <ProjectForm
              initial={editProject}
              onSubmit={handleUpdate}
              onCancel={() => setEditProject(null)}
              loading={saving}
            />
          </div>
        </div>
      )}

      {confirmDelete && (
        <ConfirmDialog
          message={`Delete project "${confirmDelete.name}"? All tasks and comments will be removed.`}
          onConfirm={handleDelete}
          onCancel={() => setConfirmDelete(null)}
        />
      )}

      <div className="project-grid">
        {projects.map(p => (
          <div key={p.id} className="project-card" onClick={() => navigate(`/projects/${p.id}`)}>
            <div className="project-card-header">
              <h3>{p.name}</h3>
              <div style={{ display: 'flex', gap: '8px' }}>
                <button className="btn btn-secondary btn-sm"
                  onClick={e => { e.stopPropagation(); setEditProject(p); }}>Edit</button>
                <button className="btn btn-danger btn-sm"
                  onClick={e => { e.stopPropagation(); setConfirmDelete(p); }}>Delete</button>
              </div>
            </div>
            {p.description && <p className="project-desc">{p.description}</p>}
            <div className="project-status-bar">
              {p.todoCount > 0 && <span className="status-chip chip-todo">{p.todoCount} Todo</span>}
              {p.inProgressCount > 0 && <span className="status-chip chip-progress">{p.inProgressCount} In Progress</span>}
              {p.reviewCount > 0 && <span className="status-chip chip-review">{p.reviewCount} Review</span>}
              {p.doneCount > 0 && <span className="status-chip chip-done">{p.doneCount} Done</span>}
            </div>
          </div>
        ))}
        {projects.length === 0 && (
          <div className="empty-state">No projects yet. Create your first one!</div>
        )}
      </div>
    </div>
  );
}
