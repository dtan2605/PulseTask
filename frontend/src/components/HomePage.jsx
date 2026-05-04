import { Link } from "react-router-dom";

export default function HomePage({ healthLabel, sessionLabel, sessionDetail, apiBase, isAuthenticated }) {
  return (
    <section className="route route-active">
      <section className="hero-card">
        <div className="hero-copy">
          <p className="eyebrow">Quản lý công việc thông minh</p>
          <h1>Theo dõi task, đăng nhập nhanh và xem tiến độ theo thời gian thực</h1>
          <p className="lede">
            PulseTask kết hợp trang chủ giới thiệu, đăng ký đăng nhập và dashboard cá nhân để theo dõi, lọc
            và xem chi tiết tất cả task trên một giao diện duy nhất.
          </p>
          <div className="hero-actions">
            {!isAuthenticated && (
              <Link className="button primary" to="/register">
                Tạo tài khoản
              </Link>
            )}
            <Link className="button secondary" to="/dashboard">
              Mở dashboard
            </Link>
          </div>
        </div>

        <div className="hero-panel">
          <div className="hero-metric">
            <span>API</span>
            <strong>{healthLabel}</strong>
            <small>{apiBase}</small>
          </div>
          <div className="hero-metric">
            <span>Session</span>
            <strong>{sessionLabel}</strong>
            <small>{sessionDetail}</small>
          </div>
        </div>
      </section>

      <section className="feature-grid">
        <article className="feature-card">
          <h2>Trang chủ rõ ràng</h2>
          <p>Landing page trình bày mục đích sản phẩm, tính năng chính và lợi ích cho người dùng.</p>
        </article>
        <article className="feature-card">
          <h2>Xác thực đầy đủ</h2>
          <p>Hỗ trợ đăng ký, đăng nhập, lưu session, refresh token và đăng xuất an toàn.</p>
        </article>
        <article className="feature-card">
          <h2>Dashboard theo dõi task</h2>
          <p>Xem tổng quan, lọc theo trạng thái, tạo task mới và mở chi tiết từng task.</p>
        </article>
      </section>
    </section>
  );
}
