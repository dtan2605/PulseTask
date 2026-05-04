export default function StatsGrid({ stats }) {
  return (
    <section className="stats-grid">
      <article className="stat-card">
        <span>Tổng task</span>
        <strong>{stats.total}</strong>
      </article>
      <article className="stat-card">
        <span>Đang chờ / đang xử lý</span>
        <strong>{stats.active}</strong>
      </article>
      <article className="stat-card">
        <span>Hoàn tất</span>
        <strong>{stats.completed}</strong>
      </article>
      <article className="stat-card">
        <span>Thất bại</span>
        <strong>{stats.failed}</strong>
      </article>
    </section>
  );
}
