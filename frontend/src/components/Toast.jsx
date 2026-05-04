export default function Toast({ toast }) {
  if (!toast) {
    return null;
  }

  return (
    <section
      className="toast"
      style={{ background: toast.type === "error" ? "rgba(181, 61, 46, 0.94)" : "rgba(28, 23, 18, 0.92)" }}
    >
      {toast.message}
    </section>
  );
}
