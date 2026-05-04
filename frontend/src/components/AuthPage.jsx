import { Link } from "react-router-dom";

export default function AuthPage({ mode, form, onChange, onSubmit }) {
  const isLogin = mode === "login";

  return (
    <section className="route route-active auth-grid">
      <section className="auth-copy">
        <p className="eyebrow">{isLogin ? "Chào mừng trở lại" : "Bắt đầu nhanh"}</p>
        <h2>
          {isLogin
            ? "Đăng nhập để mở khóa khu vực quản lý task của bạn."
            : "Tạo tài khoản để theo dõi task trên hệ thống."}
        </h2>
        <p>
          {isLogin
            ? "Token sẽ được lưu để bạn tiếp tục xem task trong trình duyệt, refresh session và theo dõi tiến độ."
            : "Sau khi đăng ký thành công, hệ thống sẽ đăng nhập tự động và đưa bạn vào dashboard."}
        </p>
      </section>

      <form className="form-card" onSubmit={onSubmit}>
        <h3>{isLogin ? "Đăng nhập" : "Đăng ký"}</h3>

        {isLogin ? (
          <>
            <label>
              Username hoặc Email
              <input
                name="usernameOrEmail"
                value={form.usernameOrEmail}
                onChange={onChange}
                placeholder="Nhập username hoặc email"
                required
              />
            </label>
            <label>
              Mật khẩu
              <input
                name="password"
                type="password"
                value={form.password}
                onChange={onChange}
                placeholder="Nhập mật khẩu"
                required
              />
            </label>
          </>
        ) : (
          <>
            <label>
              Username
              <input
                name="username"
                value={form.username}
                onChange={onChange}
                placeholder="Ví dụ: an.nguyen"
                required
              />
            </label>
            <label>
              Email
              <input
                name="email"
                type="email"
                value={form.email}
                onChange={onChange}
                placeholder="ban@example.com"
                required
              />
            </label>
            <label>
              Mật khẩu
              <input
                name="password"
                type="password"
                value={form.password}
                onChange={onChange}
                placeholder="Tối thiểu 8 ký tự"
                required
              />
            </label>
            <p className="input-hint">
              Mật khẩu phải có ít nhất 8 ký tự, bao gồm chữ hoa, chữ thường, số và ký tự đặc biệt.
            </p>
          </>
        )}

        <button className="button primary" type="submit">
          {isLogin ? "Đăng nhập" : "Tạo tài khoản"}
        </button>

        <p className="form-switch">
          {isLogin ? "Chưa có tài khoản? " : "Đã có tài khoản? "}
          <Link to={isLogin ? "/register" : "/login"}>{isLogin ? "Đăng ký ngay" : "Đăng nhập"}</Link>
        </p>
      </form>
    </section>
  );
}
