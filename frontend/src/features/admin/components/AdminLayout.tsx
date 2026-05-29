import { Outlet } from 'react-router-dom';
import { AdminSidebar } from './AdminSidebar';

/**
 * AdminLayout provides the layout structure for admin pages.
 * Includes the AdminSidebar for navigation and an Outlet for nested routes.
 */
export function AdminLayout() {
  return (
    <div className="min-h-screen flex">
      {/* Sidebar */}
      <AdminSidebar />

      {/* Main content area */}
      <main className="flex-1 p-8 bg-background">
        <Outlet />
      </main>
    </div>
  );
}
