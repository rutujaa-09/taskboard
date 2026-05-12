import React, { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { getDashboard } from '../services/api';
import { Spinner, ErrorMsg } from '../components/Common';

export function Dashboard() {
  const [data, setData] = useState(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const navigate = useNavigate();

  useEffect(() => {
    getDashboard()
      .then(setData)
      .catch(() => setError('Failed to load dashboard'))
      .finally(() => setLoading(false));
  }, []);

  if (loading) return <Spinner />;
  if (error) return <ErrorMsg message={error} />;

  const statuses = [
    { label: 'Todo', count: data.todoCount, color: '#6b7280' },
    { label: 'In Progress', count: data.inProgressCount, color: '#2563eb' },
    { label: 'Review', count: data.reviewCount, color: '#7c3aed' },
    { label: 'Done', count: data.doneCount, color: '#16a34a' },
  ];

  return (
    <div className="page">
      <h1 className="page-title">Dashboard</h1>

      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-value">{data.totalProjects}</div>
          <div className="stat-label">Projects</div>
        </div>
        <div className="stat-card">
          <div className="stat-value">{data.totalTasks}</div>
          <div className="stat-label">Total Tasks</div>
        </div>
        <div className="stat-card stat-danger">
          <div className="stat-value">{data.overdueCount}</div>
          <div className="stat-label">Overdue</div>
        </div>
        <div className="stat-card stat-warning">
          <div className="stat-value">{data.dueSoonCount}</div>
          <div className="stat-label">Due in 7 Days</div>
        </div>
      </div>

      <div className="card">
        <h2 className="section-title">Tasks by Status</h2>
        {statuses.map(s => (
          <div key={s.label} style={{ marginBottom: '14px' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between', marginBottom: '4px' }}>
              <span>{s.label}</span>
              <span><strong>{s.count}</strong></span>
            </div>
            <div className="progress-bar">
              <div
                className="progress-fill"
                style={{
                  width: data.totalTasks ? `${(s.count / data.totalTasks) * 100}%` : '0%',
                  background: s.color,
                }}
              />
            </div>
          </div>
        ))}
      </div>

      <div style={{ marginTop: '24px' }}>
        <button className="btn btn-primary" onClick={() => navigate('/projects')}>
          View All Projects →
        </button>
      </div>
    </div>
  );
}
