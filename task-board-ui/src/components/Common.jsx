import React from 'react';

export function Spinner() {
  return (
    <div style={{ display: 'flex', justifyContent: 'center', padding: '40px' }}>
      <div className="spinner" />
    </div>
  );
}

export function ErrorMsg({ message }) {
  if (!message) return null;
  return <div className="error-box">{message}</div>;
}

export function PriorityBadge({ priority }) {
  const colors = {
    Low: '#6b7280',
    Medium: '#2563eb',
    High: '#d97706',
    Critical: '#dc2626',
  };
  return (
    <span className="badge" style={{ background: colors[priority] || '#6b7280' }}>
      {priority}
    </span>
  );
}

export function StatusBadge({ status }) {
  const colors = {
    Todo: '#6b7280',
    InProgress: '#2563eb',
    Review: '#7c3aed',
    Done: '#16a34a',
  };
  const labels = {
    Todo: 'Todo',
    InProgress: 'In Progress',
    Review: 'Review',
    Done: 'Done',
  };
  return (
    <span className="badge" style={{ background: colors[status] || '#6b7280' }}>
      {labels[status] || status}
    </span>
  );
}

export function ConfirmDialog({ message, onConfirm, onCancel }) {
  return (
    <div className="modal-overlay">
      <div className="modal">
        <p style={{ marginBottom: '20px', fontSize: '16px' }}>{message}</p>
        <div style={{ display: 'flex', gap: '10px', justifyContent: 'flex-end' }}>
          <button className="btn btn-secondary" onClick={onCancel}>Cancel</button>
          <button className="btn btn-danger" onClick={onConfirm}>Delete</button>
        </div>
      </div>
    </div>
  );
}

export function Notifications({ notifications }) {
  return (
    <div className="notifications">
      {notifications.map(n => (
        <div key={n.id} className={`notification notification-${n.type}`}>
          {n.message}
        </div>
      ))}
    </div>
  );
}
