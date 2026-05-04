import StatsGrid from "./StatsGrid";
import ProfileCard from "./ProfileCard";
import CreateTaskForm from "./CreateTaskForm";
import TaskList from "./TaskList";
import TaskDetail from "./TaskDetail";

export default function DashboardPage({
  user,
  stats,
  taskForm,
  isEditingTask,
  tasks,
  selectedTaskId,
  selectedTask,
  detailDraft,
  lastTaskSyncAt,
  currentFilter,
  isAuthenticated,
  onTaskFormChange,
  onTaskSubmit,
  onCancelEditTask,
  onEnableCustomType,
  onDisableCustomType,
  onDetailDraftChange,
  onEnableCustomDetailType,
  onDisableCustomDetailType,
  onFilterChange,
  onSelectTask,
  onRefreshProfile,
  onRefreshTasks,
  onRefreshToken,
  onEditTask,
  onDeleteTask,
  onRetryTask,
  onStartTask,
  onCompleteTask,
  onCancelTask
}) {
  return (
    <section className="route route-active dashboard">
      <section className="dashboard-head">
        <div>
          <p className="eyebrow">Không gian làm việc cá nhân</p>
          <h2>Dashboard người dùng</h2>
          <p className="dashboard-subtitle">
            Tạo task mới, theo dõi trạng thái và xem kết quả xử lý trong một màn hình.
          </p>
        </div>
        <div className="dashboard-actions">
          <button className="button ghost" type="button" onClick={onRefreshProfile}>
            Tải profile
          </button>
          <button className="button ghost" type="button" onClick={onRefreshToken}>
            Refresh token
          </button>
          <button className="button secondary" type="button" onClick={onRefreshTasks}>
            Tải danh sách task
          </button>
        </div>
      </section>

      <StatsGrid stats={stats} />

      <section className="dashboard-grid">
        <aside className="side-column">
          <ProfileCard user={user} />
          <CreateTaskForm
            form={taskForm}
            isEditing={isEditingTask}
            onChange={onTaskFormChange}
            onSubmit={onTaskSubmit}
            onCancelEdit={onCancelEditTask}
            onEnableCustomType={onEnableCustomType}
            onDisableCustomType={onDisableCustomType}
          />
        </aside>

        <section className="main-column">
          <TaskList
            tasks={tasks}
            selectedTaskId={selectedTaskId}
            currentFilter={currentFilter}
            isAuthenticated={isAuthenticated}
            onFilterChange={onFilterChange}
            onSelectTask={onSelectTask}
            onEditTask={onEditTask}
            onDeleteTask={onDeleteTask}
            onRetryTask={onRetryTask}
          />
          <TaskDetail
            task={selectedTask}
            isEditing={isEditingTask}
            detailDraft={detailDraft}
            lastSyncedAt={lastTaskSyncAt}
            onDraftChange={onDetailDraftChange}
            onEnableCustomType={onEnableCustomDetailType}
            onDisableCustomType={onDisableCustomDetailType}
            onStartEdit={onEditTask}
            onCancelEdit={onCancelEditTask}
            onSaveEdit={onTaskSubmit}
            onDelete={onDeleteTask}
            onRetry={onRetryTask}
            onStartTask={onStartTask}
            onCompleteTask={onCompleteTask}
            onCancelTask={onCancelTask}
          />
        </section>
      </section>
    </section>
  );
}
