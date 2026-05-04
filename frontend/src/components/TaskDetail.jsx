import { formatDate, getTaskTypeDisplayName, statusClass } from "../lib/formatters";

export default function TaskDetail({
  task,
  isEditing,
  detailDraft,
  lastSyncedAt,
  onDraftChange,
  onEnableCustomType,
  onDisableCustomType,
  onStartEdit,
  onCancelEdit,
  onSaveEdit,
  onDelete,
  onRetry,
  onStartTask,
  onCompleteTask,
  onCancelTask
}) {
  const isCustomType = detailDraft.type === "Custom";

  return (
    <section className="panel task-detail-shell">
      <div className="panel-head task-detail-head">
        <div>
          <p className="eyebrow">Trình theo dõi task trực tiếp</p>
          <h3>Chi tiết task</h3>
        </div>

        <div className="detail-actions">
          <span className={`badge live-badge ${task ? statusClass(task.status) : ""}`}>
            <span className={`live-dot ${task ? statusClass(task.status) : ""}`}></span>
            {task?.status || "Chưa chọn"}
          </span>
          {task && !isEditing && (
            <button className="button ghost compact" type="button" onClick={() => onStartEdit(task)}>
              Chỉnh sửa
            </button>
          )}
          {task?.status === "Failed" && !isEditing && (
            <button className="button secondary compact" type="button" onClick={() => onRetry(task.taskId)}>
              Thử lại
            </button>
          )}
          {task?.status !== "Processing" && !isEditing && (
            <button className="button danger compact" type="button" onClick={() => onDelete(task.taskId)}>
              Xóa
            </button>
          )}
        </div>
      </div>

      {!task ? (
        <div className="task-detail empty-state">
          Chọn một task để xem thông tin chi tiết, chỉnh sửa nội dung và theo dõi kết quả theo thời gian thực.
        </div>
      ) : (
        <div className="task-detail-layout">
          <section className="detail-editor-card">
            <div className="detail-editor-top">
              <div>
                <span className="detail-kicker">Trình chỉnh sửa task</span>
                <h4>Nội dung và loại task</h4>
              </div>
              <div className="detail-sync">
                <span>Đồng bộ lần cuối</span>
                <strong>{lastSyncedAt ? formatDate(lastSyncedAt) : "-"}</strong>
              </div>
            </div>

            <div className="detail-meta-strip">
              <article>
                <span>Task ID</span>
                <strong>{task.taskId}</strong>
              </article>
              <article>
                <span>User ID</span>
                <strong>{task.userId}</strong>
              </article>
            </div>

            <div className="editor-form-grid">
              <label>
                Loại task
                <select name="type" value={detailDraft.type} onChange={onDraftChange} disabled={!isEditing}>
                  <option value="TextSummarization">Text Summarization</option>
                  <option value="SpeechToText">Speech To Text</option>
                  <option value="Translation">Translation</option>
                  <option value="Custom">Loại tùy chỉnh</option>
                </select>
              </label>

              {isEditing && (
                <div className="task-type-actions">
                  {!isCustomType ? (
                    <button className="button ghost compact" type="button" onClick={onEnableCustomType}>
                      Thêm loại task
                    </button>
                  ) : (
                    <button className="button ghost compact" type="button" onClick={onDisableCustomType}>
                      Dùng loại có sẵn
                    </button>
                  )}
                </div>
              )}

              {isCustomType && (
                <label>
                  Tên loại task
                  <input
                    type="text"
                    name="customTypeName"
                    value={detailDraft.customTypeName}
                    onChange={onDraftChange}
                    disabled={!isEditing}
                    placeholder="Ví dụ: Sentiment Analysis"
                    maxLength="100"
                    required={isEditing}
                  />
                </label>
              )}

              <label>
                Thời gian bắt đầu dự kiến
                <input
                  type="datetime-local"
                  name="scheduledStartAt"
                  value={detailDraft.scheduledStartAt}
                  onChange={onDraftChange}
                  disabled={!isEditing}
                />
              </label>

              <label>
                Thời gian kết thúc dự kiến
                <input
                  type="datetime-local"
                  name="scheduledEndAt"
                  value={detailDraft.scheduledEndAt}
                  onChange={onDraftChange}
                  disabled={!isEditing}
                />
              </label>

              <label className="editor-textarea">
                Nội dung input
                <textarea
                  name="inputData"
                  rows="12"
                  value={detailDraft.inputData}
                  onChange={onDraftChange}
                  disabled={!isEditing}
                  placeholder="Nội dung task sẽ hiển thị tại đây..."
                />
              </label>
            </div>

            <div className="editor-actions">
              {!isEditing ? (
                <>
                  <button className="button primary" type="button" onClick={() => onStartEdit(task)}>
                    Sửa nội dung task
                  </button>
                  {task.status === "Pending" && (
                    <button className="button success" type="button" onClick={() => onStartTask(task.taskId)}>
                      Bắt đầu task
                    </button>
                  )}
                  {task.status === "Processing" && (
                    <button className="button warning" type="button" onClick={() => onCompleteTask(task.taskId)}>
                      Kết thúc task
                    </button>
                  )}
                  {(task.status === "Pending" || task.status === "Processing") && (
                    <button className="button danger compact" type="button" onClick={() => onCancelTask(task.taskId)}>
                      Hủy task
                    </button>
                  )}
                </>
              ) : (
                <>
                  <button className="button primary" type="button" onClick={onSaveEdit}>
                    Lưu và chạy lại
                  </button>
                  <button className="button ghost" type="button" onClick={onCancelEdit}>
                    Hủy sửa
                  </button>
                </>
              )}
            </div>
          </section>

          <section className="detail-monitor-grid">
            <article className="detail-status-card">
              <span className="detail-kicker">Trạng thái thời gian thực</span>
              <h4>{task.status}</h4>
              <p>
                {task.status === "Processing"
                  ? "Task đang được worker xử lý. Giao diện sẽ tiếp tục đồng bộ kết quả mới."
                  : task.status === "Pending"
                    ? "Task đã vào hàng đợi và đang chờ worker nhận xử lý."
                    : task.status === "Completed"
                      ? "Task đã hoàn tất. Bạn có thể chỉnh sửa nội dung để chạy lại."
                      : "Task gặp lỗi. Bạn có thể thử lại hoặc sửa nội dung rồi chạy lại."}
              </p>
            </article>

            <article className="detail-timeline-card">
              <span className="detail-kicker">Dòng thời gian</span>
              <div className="timeline-list">
                <div>
                  <small>Tạo lúc</small>
                  <strong>{formatDate(task.createdAt)}</strong>
                </div>
                <div>
                  <small>Bắt đầu xử lý</small>
                  <strong>{formatDate(task.startedAt)}</strong>
                </div>
                <div>
                  <small>Hoàn tất</small>
                  <strong>{formatDate(task.completedAt)}</strong>
                </div>
              </div>
            </article>

            <article className="detail-output-card">
              <span className="detail-kicker">Loại task hiển thị</span>
              <pre>{getTaskTypeDisplayName(task.type, task.customTypeName)}</pre>
            </article>

            <article className="detail-output-card">
              <span className="detail-kicker">Kết quả AI</span>
              <pre>{task.result?.outputData || "Chưa có kết quả để hiển thị."}</pre>
            </article>

            <article className="detail-output-card">
              <span className="detail-kicker">Thông tin mở rộng</span>
              <pre>
                {JSON.stringify(
                  {
                    type: task.type,
                    customTypeName: task.customTypeName,
                    failureReason: task.failureReason,
                    modelName: task.result?.modelName,
                    tokensUsed: task.result?.tokensUsed,
                    processingTimeMs: task.result?.processingTimeMs
                  },
                  null,
                  2
                )}
              </pre>
            </article>
          </section>
        </div>
      )}
    </section>
  );
}
