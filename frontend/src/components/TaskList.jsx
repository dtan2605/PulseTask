import { formatDate, getTaskTypeDisplayName, shorten, statusClass } from "../lib/formatters";

const FILTERS = [
  { label: "Tất cả", value: "" },
  { label: "Pending", value: "1" },
  { label: "Processing", value: "2" },
  { label: "Completed", value: "3" },
  { label: "Failed", value: "4" }
];

export default function TaskList({
  tasks,
  selectedTaskId,
  currentFilter,
  isAuthenticated,
  onFilterChange,
  onSelectTask,
  onEditTask,
  onDeleteTask,
  onRetryTask
}) {
  return (
    <section className="panel">
      <div className="panel-head task-toolbar">
        <div>
          <h3>Danh sách task của tôi</h3>
          <p>Chọn bộ lọc để theo dõi task theo trạng thái.</p>
        </div>
        <div className="filter-row">
          {FILTERS.map((filter) => (
            <button
              key={filter.label}
              className={`filter-chip ${currentFilter === filter.value ? "active" : ""}`}
              type="button"
              onClick={() => onFilterChange(filter.value)}
            >
              {filter.label}
            </button>
          ))}
        </div>
      </div>

      {!tasks.length ? (
        <div className="task-list empty-state">
          {isAuthenticated
            ? "Chưa có task nào trong bộ lọc hiện tại."
            : "Đăng nhập để xem danh sách task hiện tại."}
        </div>
      ) : (
        <div className="task-list">
          {tasks.map((task) => (
            <article
              key={task.taskId}
              className={`task-card ${task.taskId === selectedTaskId ? "selected" : ""}`}
              onClick={() => onSelectTask(task.taskId)}
            >
              <div className="task-card-head">
                <strong>{getTaskTypeDisplayName(task.type, task.customTypeName)}</strong>
                <span className={`badge ${statusClass(task.status)}`}>{task.status}</span>
              </div>
              <p>{shorten(task.inputData, 140)}</p>
              <div className="task-meta">
                <span>Tạo lúc: {formatDate(task.createdAt)}</span>
                <span>{task.completedAt ? `Hoàn tất: ${formatDate(task.completedAt)}` : "Đang chờ kết quả"}</span>
              </div>
              <p className="task-preview">{task.outputPreview || task.failureReason || "Chưa có kết quả xem trước."}</p>
              <div className="task-actions">
                <button className="button ghost compact" type="button" onClick={(e) => { e.stopPropagation(); onEditTask(task); }}>
                  Sửa
                </button>
                {task.status === "Failed" && (
                  <button className="button secondary compact" type="button" onClick={(e) => { e.stopPropagation(); onRetryTask(task.taskId); }}>
                    Thử lại
                  </button>
                )}
                {task.status !== "Processing" && (
                  <button className="button danger compact" type="button" onClick={(e) => { e.stopPropagation(); onDeleteTask(task.taskId); }}>
                    Xóa
                  </button>
                )}
              </div>
            </article>
          ))}
        </div>
      )}
    </section>
  );
}
