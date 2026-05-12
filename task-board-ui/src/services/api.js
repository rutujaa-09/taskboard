import axios from 'axios';

const api = axios.create({
  baseURL: process.env.REACT_APP_API_URL || 'http://localhost:5000',
});

// Projects
export const getProjects = () => api.get('/api/projects').then(r => r.data);
export const getProject = (id) => api.get(`/api/projects/${id}`).then(r => r.data);
export const createProject = (data) => api.post('/api/projects', data).then(r => r.data);
export const updateProject = (id, data) => api.put(`/api/projects/${id}`, data);
export const deleteProject = (id) => api.delete(`/api/projects/${id}`);

// Tasks
export const getTasks = (projectId, params) =>
  api.get(`/api/projects/${projectId}/tasks`, { params }).then(r => r.data);
export const getTask = (id) => api.get(`/api/tasks/${id}`).then(r => r.data);
export const createTask = (projectId, data) =>
  api.post(`/api/projects/${projectId}/tasks`, data).then(r => r.data);
export const updateTask = (id, data) => api.put(`/api/tasks/${id}`, data);
export const deleteTask = (id) => api.delete(`/api/tasks/${id}`);

// Comments
export const getComments = (taskId) =>
  api.get(`/api/tasks/${taskId}/comments`).then(r => r.data);
export const createComment = (taskId, data) =>
  api.post(`/api/tasks/${taskId}/comments`, data).then(r => r.data);
export const deleteComment = (id) => api.delete(`/api/comments/${id}`);

// Dashboard
export const getDashboard = () => api.get('/api/dashboard').then(r => r.data);

export default api;
