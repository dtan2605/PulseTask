import { formatDate } from "../lib/formatters";

export default function ProfileCard({ user }) {
  return (
    <section className="panel profile-panel">
      <div className="panel-head">
        <h3>User profile</h3>
        <span className="badge">{user?.role || "Guest"}</span>
      </div>
      <dl className="profile-list">
        <div><dt>Username</dt><dd>{user?.username || "-"}</dd></div>
        <div><dt>Email</dt><dd>{user?.email || "-"}</dd></div>
        <div><dt>Trạng thái</dt><dd>{user ? (user.isActive ? "Dang hoat dong" : "Da khoa") : "-"}</dd></div>
        <div><dt>Tạo lúc</dt><dd>{formatDate(user?.createdAt)}</dd></div>
        <div><dt>Lần đăng nhập cuối</dt><dd>{formatDate(user?.lastLoginAt)}</dd></div>
      </dl>
    </section>
  );
}
