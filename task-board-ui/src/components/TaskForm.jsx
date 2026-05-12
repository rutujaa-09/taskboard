import React, { useState } from 'react';

const PRIORITIES = ['Low', 'Medium', 'High', 'Critical'];
const STATUSES = ['Todo', 'InProgress', 'Review', 'Done'];
const STATUS_LABELS = { Todo: 'Todo', InProgress: 'In Progress', Review: 'Review', Done: 'Done' };

export function TaskForm({ initial = {}, onSubmit, onCancel, loading }) {
  const [title, setTitle] = useState(initial.title || '');
  const [description, setDescription] = useState(initial.description || '');
  const [priority, setPriority] = useState(initial.priority || 'Medium');
  const [status, setStatus] = useState(initial.status || 'Todo');
  const [dueDate, setDueDate] = useState(
    initial.dueDate ? new Date(initial.dueDate).toISOString().split('T')[0] : ''
  );
  const [errors, setErrors] = useState({});

  const handleSubmit = async (e) => {
    e.preventDefault();
    const result = await onSubmit({
      title, description, priority, status,
      dueDate: dueDate || null,
    });
    if (result?.errors) setErrors(result.errors);
  };

  return (
    <form onSubmit={handleSubmit} className="form">
      <div className="form-group">
        <label>Title *</label>
        <input value={title} onChange={e => setTitle(e.target.value)} maxLength={150} />
        {errors.title && <span className="field-error">{errors.title}</span>}
      </div>
      <div className="form-group">
        <label>Description</label>
        <textarea value={description} onChange={e => setDescription(e.target.value)} maxLength={1000} rows={4} />
      </div>
      <div style={{ display: 'flex', gap: '16px' }}>
        <div className="form-group" style={{ flex: 1 }}>
          <label>Priority</label>
          <select value={priority} onChange={e => setPriority(e.target.value)}>
            {PRIORITIES.map(p => <option key={p} value={p}>{p}</option>)}
          </select>
          {errors.priority && <span className="field-error">{errors.priority}</span>}
        </div>
        <div className="form-group" style={{ flex: 1 }}>
          <label>Status</label>
          <select value={status} onChange={e => setStatus(e.target.value)}>
            {STATUSES.map(s => <option key={s} value={s}>{STATUS_LABELS[s]}</option>)}
          </select>
        </div>
      </div>
      <div className="form-group">
        <label>Due Date</label>
        <input type="date" value={dueDate} onChange={e => setDueDate(e.target.value)} />
        {errors.dueDate && <span className="field-error">{errors.dueDate}</span>}
      </div>
      <div style={{ display: 'flex', gap: '10px' }}>
        <button type="submit" className="btn btn-primary" disabled={loading}>
          {loading ? 'Saving...' : 'Save'}
        </button>
        {onCancel && <button type="button" className="btn btn-secondary" onClick={onCancel}>Cancel</button>}
      </div>
    </form>
  );
}
