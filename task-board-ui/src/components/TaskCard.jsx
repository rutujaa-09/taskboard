import React from 'react';
import { useNavigate } from 'react-router-dom';
import { PriorityBadge, StatusBadge } from './Common';

export function TaskCard({ task, onDelete }) {
  const navigate = useNavigate();
  const isOverdue = task.dueDate && new Date(task.dueDate) < new Date() && task.status !== 'Done';

  return (
    <div className="task-card" onClick={() => navigate(`/tasks/${task.id}`)}>
      <div className="task-card-header">
        <span className="task-title">{task.title}</span>
        <PriorityBadge priority={task.priority} />
      </div>
      <div className="task-card-meta">
        <StatusBadge status={task.status} />
        {task.dueDate && (
          <span className={`due-date ${isOverdue ? 'overdue' : ''}`}>
            {isOverdue ? '⚠ ' : ''}Due {new Date(task.dueDate).toLocaleDateString()}
          </span>
        )}
      </div>
      <button
        className="btn btn-danger btn-sm delete-btn"
        onClick={(e) => { e.stopPropagation(); onDelete(task); }}
      >
        Delete
      </button>
    </div>
  );
}
