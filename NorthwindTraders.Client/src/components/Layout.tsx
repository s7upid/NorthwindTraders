import { Link, Outlet } from "react-router-dom";

export function Layout() {
  return (
    <div className="app-shell">
      <header className="app-header">
        <div className="nav-bar page-edge">
          <span className="brand">Northwind Traders</span>
          <nav className="nav" aria-label="Main">
            <Link to="/customers">Customers</Link>
            <Link to="/products">Products</Link>
          </nav>
        </div>
      </header>
      <Outlet />
    </div>
  );
}
