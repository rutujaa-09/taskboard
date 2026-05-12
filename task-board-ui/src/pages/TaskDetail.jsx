import React, { useEffect, useState } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { getTask, updateTask, deleteComment, createComment } from '../services/api';
import { Spinner, ErrorMsg, PriorityBadge, StatusBadge, ConfirmDialog } from '../components/Common';
import { TaskForm } from '../components/TaskForm';
import { useApi } from '../hooks/useApi';
import { useAppContext } from '../context/AppContext';

export function TaskDetail() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { notify } = useAppContext();
  const { execute, loading: saving } = useApi();

  const [task, setTask] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [editing, setEditing] = useState(false);
  const [confirmDelete, setConfirmDelete] = useState(null);
  const [commentAuthor, setCommentAuthor] = useState('');
  const [commentBody, setCommentBody] = useState('');
  const [commentErrors, setCommentErrors] = useState({});

  const load = () => {
    setLoading(true);
    getTask(id)
      .then(setTask)
      .catch(() => setError('Task not found'))
      .finally(() => setLoading(false));
  };

  useEffect(() => { load(); }, [id]);

  const handleUpdate = async (data) => {
    const { errors } = await execute(updateTask, id, data);
    if (errors) return { errors };
    notify('Task updated!');
    setEditing(false);
    load();
  };

  const handleDeleteComment = async () => {
    await execute(deleteComment, confirmDelete.id);
    notify('Comment deleted.', 'info');
    setConfirmDelete(null);
    load();
  };

  const handleAddComment = async (e) => {
    e.preventDefault();
    const { data: result, errors } = await execute(createComment, id, {
      author: commentAuthor,
      body: commentBody,
    });
    if (errors) { setCommentErrors(errors); return; }
    if (result) {
      notify('Comment added!');
      setCommentAuthor('');
      setCommentBody('');
      setCommentErrors({});
      load();
    }
  };

  if (loading) return <Spinner />;
  if (error) return <ErrorMsg message={error} />;
  if (!task) return null;

  const isOverdue = task.dueDate && new Date(task.dueDate) < new Date() && task.status !== 'Done';

  return (
    <div className="page">
      <button className="btn btn-secondary btn-sm" onClick={() => navigate(-1)} style={{ marginBottom: '16px' }}>
        ← Back
      </button>

      {editing ? (
        <div className="card">
          <h2 className="section-title">Edit Task</h2>
          <TaskForm initial={task} onSubmit={handleUpdate} onCancel={() => setEditing(false)} loading={saving} />
        </div>
      ) : (
        <div className="card">
          <div className="page-header">
            <h1 className="page-title" style={{ fontSize: '24px' }}>{task.title}</h1>
            <button className="btn btn-secondary" onClick={() => setEditing(true)}>Edit</button>
          </div>
          <div style={{ display: 'flex', gap: '10px', marginBottom: '16px', flexWrap: 'wrap' }}>
            <PriorityBadge priority={task.priority} />
            <StatusBadge status={task.status} />
            {task.dueDate && (
              <span className={`due-date ${isOverdue ? 'overdue' : ''}`}>
                {isOverdue ? '⚠ Overdue — ' : 'Due: '}
                {new Date(task.dueDate).toLocaleDateString()}
              </span>
            )}
          </div>
          {task.description && <p style={{ color: '#374151', marginBottom: '16px' }}>{task.description}</p>}
          <div style={{ color: '#6b7280', fontSize: '13px' }}>
            Created: {new Date(task.createdAt).toLocaleString()} ·
            Updated: {new Date(task.updatedAt).toLocaleString()}
          </div>
        </div>
      )}

      <div className="card" style={{ marginTop: '24px' }}>
        <h2 className="section-title">Comments ({task.comments?.length || 0})</h2>

        {task.comments?.map(c => (
          <div key={c.id} className="comment">
            <div className="comment-header">
              <strong>{c.author}</strong>
              <span style={{ color: '#6b7280', fontSize: '13px' }}>{new Date(c.createdAt).toLocaleString()}</span>
              <button
                className="btn btn-danger btn-sm"
                style={{ marginLeft: 'auto' }}
                onClick={() => setConfirmDelete(c)}
              >Delete</button>
            </div>
            <p className="comment-body">{c.body}</p>
          </div>
        ))}

        {(!task.comments || task.comments.length === 0) && (
          <p style={{ color: '#6b7280', marginBottom: '16px' }}>No comments yet.</p>
        )}

        <h3 style={{ marginTop: '20px', marginBottom: '12px', fontSize: '15px' }}>Add Comment</h3>
        <form onSubmit={handleAddComment} className="form">
          <div className="form-group">
            <label>Author *</label>
            <input value={commentAuthor} onChange={e => setCommentAuthor(e.target.value)} maxLength={50} />
            {commentErrors.author && <span className="field-error">{commentErrors.author}</span>}
          </div>
          <div className="form-group">
            <label>Comment *</label>
            <textarea value={commentBody} onChange={e => setCommentBody(e.target.value)} maxLength={500} rows={3} />
            {commentErrors.body && <span className="field-error">{commentErrors.body}</span>}
          </div>
          <button type="submit" className="btn btn-primary" disabled={saving}>
            {saving ? 'Posting...' : 'Add Comment'}
          </button>
        </form>
      </div>

      {confirmDelete && (
        <ConfirmDialog
          message="Delete this comment?"
          onConfirm={handleDeleteComment}
          onCancel={() => setConfirmDelete(null)}
        />
      )}
    </div>
  );
}
