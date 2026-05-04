export default function CreateTaskForm({
  form,
  isEditing,
  onChange,
  onSubmit,
  onCancelEdit,
  onEnableCustomType,
  onDisableCustomType
}) {
  const isCustomType = form.type === "Custom";

  return (
    <form className="panel" onSubmit={onSubmit}>
      <div className="panel-head">
        <h3>{isEditing ? "Cập nhật task" : "Tạo task mới"}</h3>
        <span className="badge subtle">{isEditing ? "Chế độ chỉnh sửa" : "Hàng đợi trực tiếp"}</span>
      </div>

      <label>
        Loại task
        <select name="type" value={form.type} onChange={onChange} required>
          <option value="TextSummarization">Text Summarization</option>
          <option value="SpeechToText">Speech To Text</option>
          <option value="Translation">Translation</option>
          <option value="Custom">Loại tùy chỉnh</option>
        </select>
      </label>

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

      {isCustomType && (
        <label>
          Tên loại task
          <input
            type="text"
            name="customTypeName"
            value={form.customTypeName}
            onChange={onChange}
            placeholder="Ví dụ: Sentiment Analysis"
            maxLength="100"
            required
          />
        </label>
      )}

      <label>
        Thời gian bắt đầu dự kiến
        <input
          type="datetime-local"
          name="scheduledStartAt"
          value={form.scheduledStartAt}
          onChange={onChange}
        />
      </label>

      <label>
        Thời gian kết thúc dự kiến
        <input
          type="datetime-local"
          name="scheduledEndAt"
          value={form.scheduledEndAt}
          onChange={onChange}
        />
      </label>

      <label>
        Nội dung input
        <textarea
          name="inputData"
          rows="8"
          value={form.inputData}
          onChange={onChange}
          placeholder="Nhập dữ liệu cần xử lý..."
          required
        />
      </label>

      <button className="button primary" type="submit">
        {isEditing ? "Lưu và chạy lại" : "Gửi task"}
      </button>

      {isEditing && (
        <button className="button ghost" type="button" onClick={onCancelEdit}>
          Hủy sửa
        </button>
      )}
    </form>
  );
}
