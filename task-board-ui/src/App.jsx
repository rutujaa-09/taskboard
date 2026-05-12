import React from 'react';
import { BrowserRouter, Routes, Route, NavLink } from 'react-router-dom';
import { AppProvider, useAppContext } from './context/AppContext';
import { Dashboard } from './pages/Dashboard';
import { ProjectList } from './pages/ProjectList';
import { ProjectBoard } from './pages/ProjectBoard';
import { TaskDetail } from './pages/TaskDetail';
import { Notifications } from './components/Common';
import './App.css';

function Layout() {
  const { notifications } = useAppContext();
  return (
    <>
      <nav className="navbar">
        <NavLink to="/" className="nav-brand">📋 TaskBoard</NavLink>
        <div className="nav-links">
          <NavLink to="/" end className={({ isActive }) => isActive ? 'nav-link active' : 'nav-link'}>Dashboard</NavLink>
          <NavLink to="/projects" className={({ isActive }) => isActive ? 'nav-link active' : 'nav-link'}>Projects</NavLink>
        </div>
      </nav>
      <main className="main-content">
        <Routes>
          <Route path="/" element={<Dashboard />} />
          <Route path="/projects" element={<ProjectList />} />
          <Route path="/projects/:id" element={<ProjectBoard />} />
          <Route path="/tasks/:id" element={<TaskDetail />} />
        </Routes>
      </main>
      <Notifications notifications={notifications} />
    </>
  );
}

export default function App() {
  return (
    <AppProvider>
      <BrowserRouter>
        <Layout />
      </BrowserRouter>
    </AppProvider>
  );
}
