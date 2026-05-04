import { NavLink } from "react-router-dom";

export default function TopBar({ isAuthenticated, user, onLogout }) {
  return (
    <header className="topbar">
      <NavLink className="brand" to="/">
        <span className="brand-mark">P</span>
        <span>
          <strong>PulseTask</strong>
          <small>ASP.NET task tracker</small>
        </span>
      </NavLink>

      <nav className="topnav">
        <NavLink to="/">Trang chủ</NavLink>
        <NavLink to="/dashboard">Dashboard</NavLink>
        {!isAuthenticated && <NavLink to="/login">Đăng nhập</NavLink>}
        {!isAuthenticated && <NavLink to="/register">Đăng ký</NavLink>}
        {isAuthenticated && (
          <button className="button ghost compact" type="button" onClick={onLogout}>
            Đăng xuất {user?.username ? `(${user.username})` : ""}
          </button>
        )}
      </nav>
    </header>
  );
}
