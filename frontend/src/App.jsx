import { startTransition, useEffect, useMemo, useState } from "react";
import { Navigate, Route, Routes, useLocation, useNavigate } from "react-router-dom";
import TopBar from "./components/TopBar";
import HomePage from "./components/HomePage";
import AuthPage from "./components/AuthPage";
import DashboardPage from "./components/DashboardPage";
import Toast from "./components/Toast";
import { apiRequest, clearSession, persistSession, readSession } from "./lib/api";
import { statusToNumber, mapTaskTypeToValue, toDateTimeLocal } from "./lib/formatters";

const initialRegisterForm = {
  username: "",
  email: "",
  password: ""
};

const initialLoginForm = {
  usernameOrEmail: "",
  password: ""
};

const initialTaskForm = {
  type: "TextSummarization",
  customTypeName: "",
  inputData: "",
  scheduledStartAt: "",
  scheduledEndAt: ""
};

const initialDetailDraft = {
  type: "TextSummarization",
  customTypeName: "",
  inputData: "",
  scheduledStartAt: "",
  scheduledEndAt: ""
};

export default function App() {
  const navigate = useNavigate();
  const location = useLocation();
  const [session, setSession] = useState(() => readSession());
  const [healthLabel, setHealthLabel] = useState("Đang kiểm tra...");
  const [registerForm, setRegisterForm] = useState(initialRegisterForm);
  const [loginForm, setLoginForm] = useState(initialLoginForm);
  const [taskForm, setTaskForm] = useState(initialTaskForm);
  const [editingTaskId, setEditingTaskId] = useState("");
  const [allTasks, setAllTasks] = useState([]);
  const [selectedTaskId, setSelectedTaskId] = useState("");
  const [selectedTask, setSelectedTask] = useState(null);
  const [detailDraft, setDetailDraft] = useState(initialDetailDraft);
  const [lastTaskSyncAt, setLastTaskSyncAt] = useState("");
  const [currentFilter, setCurrentFilter] = useState("");
  const [toast, setToast] = useState(null);

  const isAuthenticated = Boolean(session.accessToken && session.refreshToken);
  const isEditingTask = Boolean(editingTaskId);
  const tasks = useMemo(
    () => (currentFilter ? allTasks.filter((task) => String(statusToNumber(task.status)) === currentFilter) : allTasks),
    [allTasks, currentFilter]
  );

  const stats = useMemo(() => {
    const active = allTasks.filter((task) => task.status === "Pending" || task.status === "Processing").length;
    const completed = allTasks.filter((task) => task.status === "Completed").length;
    const failed = allTasks.filter((task) => task.status === "Failed").length;

    return {
      total: allTasks.length,
      active,
      completed,
      failed
    };
  }, [allTasks]);

  useEffect(() => {
    checkHealth();
  }, []);

  useEffect(() => {
    if (location.pathname === "/dashboard" && !isAuthenticated) {
      navigate("/login", { replace: true });
    }
  }, [isAuthenticated, location.pathname, navigate]);

  useEffect(() => {
    if (isAuthenticated) {
      void hydrateDashboard();
    } else {
      setAllTasks([]);
      setSelectedTaskId("");
      setSelectedTask(null);
    }
  }, [isAuthenticated]);

  useEffect(() => {
    if (!selectedTaskId) {
      setSelectedTask(null);
      setDetailDraft(initialDetailDraft);
      return;
    }

    void loadTaskDetail(selectedTaskId);
  }, [selectedTaskId]);

  useEffect(() => {
    if (!isAuthenticated) {
      return undefined;
    }

    const hasRunningTasks = tasks.some((task) => task.status === "Pending" || task.status === "Processing");
    if (!hasRunningTasks) {
      return undefined;
    }

    const timer = window.setInterval(() => {
      void loadTasks();
    }, 8000);

    return () => window.clearInterval(timer);
  }, [isAuthenticated, tasks]);

  function updateSession(nextSession) {
    setSession(nextSession);
    persistSession(nextSession);
  }

  function resetAuthState() {
    clearSession();
    setSession({ accessToken: "", refreshToken: "", user: null });
    setTaskForm(initialTaskForm);
    setEditingTaskId("");
    setDetailDraft(initialDetailDraft);
    setLastTaskSyncAt("");
    setAllTasks([]);
    setSelectedTaskId("");
    setSelectedTask(null);
  }

  async function request(path, options = {}) {
    const apiBase = import.meta.env.VITE_REACT_APP_API_BASE_URL ?? "";
    const fullPath = path.startsWith('http') ? path : `${apiBase}${path}`;
    return apiRequest(fullPath, options, session, async () => {
      resetAuthState();
      navigate("/login");
    });
  }

  async function checkHealth() {
    try {
      const apiBase = import.meta.env.VITE_REACT_APP_API_BASE_URL ?? "";
      const response = await fetch(`${apiBase}/health`);
      setHealthLabel(response.ok ? "API sẵn sàng" : "API không kết nối được");
    } catch {
      setHealthLabel("API không kết nối được");
    }
  }

  async function hydrateDashboard() {
    await Promise.all([loadProfile(), loadTasks()]);
  }

  async function loadProfile() {
    if (!isAuthenticated) {
      return;
    }

    try {
      const profile = await request("/api/users/me");
      updateSession({ ...session, user: profile });
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function loadTasks(showFeedback = false) {
    if (!isAuthenticated) {
      return;
    }

    try {
      const nextTasks = await request("/api/tasks");
      const nextSelectedTaskId =
        !selectedTaskId && nextTasks.length > 0
          ? nextTasks[0].taskId
          : selectedTaskId && !nextTasks.some((task) => task.taskId === selectedTaskId)
            ? nextTasks[0]?.taskId || ""
            : selectedTaskId;

      startTransition(() => {
        setAllTasks(nextTasks);

        setSelectedTaskId(nextSelectedTaskId);

        if (editingTaskId && !nextTasks.some((task) => task.taskId === editingTaskId)) {
          setEditingTaskId("");
          setTaskForm(initialTaskForm);
        }
      });

      if (nextSelectedTaskId) {
        await loadTaskDetail(nextSelectedTaskId);
      } else {
        setSelectedTask(null);
      }

      if (showFeedback) {
        showToast("Danh sách task đã được cập nhật.");
      }
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function loadTaskDetail(taskId) {
    if (!taskId || !isAuthenticated) {
      return;
    }

    try {
      const task = await request(`/api/tasks/${taskId}`);
      setSelectedTask(task);
      setDetailDraft({
        type: mapTaskTypeToValue(task.type),
        customTypeName: task.customTypeName || "",
        inputData: task.inputData || "",
        scheduledStartAt: toDateTimeLocal(task.startedAt),
        scheduledEndAt: toDateTimeLocal(task.completedAt)
      });
      setLastTaskSyncAt(new Date().toISOString());
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleRegisterSubmit(event) {
    event.preventDefault();

    try {
      const result = await request("/api/auth/register", {
        method: "POST",
        body: JSON.stringify(registerForm),
        handleUnauthorized: false
      });

      updateSession({
        accessToken: result.accessToken || "",
        refreshToken: result.refreshToken || "",
        user: result.user || null
      });
      setRegisterForm(initialRegisterForm);
      showToast("Đăng ký thành công. Dashboard đã sẵn sàng.");
      navigate("/dashboard");
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleLoginSubmit(event) {
    event.preventDefault();

    try {
      const result = await request("/api/auth/login", {
        method: "POST",
        body: JSON.stringify(loginForm),
        handleUnauthorized: false
      });

      updateSession({
        accessToken: result.accessToken || "",
        refreshToken: result.refreshToken || "",
        user: result.user || null
      });
      setLoginForm(initialLoginForm);
      showToast("Đăng nhập thành công.");
      navigate("/dashboard");
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleRefreshToken() {
    if (!session.refreshToken) {
      showToast("Không tìm thấy refresh token.", "error");
      return;
    }

    try {
      const result = await request("/api/auth/refresh-token", {
        method: "POST",
        body: JSON.stringify({ refreshToken: session.refreshToken })
      });

      updateSession({
        accessToken: result.accessToken || "",
        refreshToken: result.refreshToken || "",
        user: result.user || session.user || null
      });
      showToast("Đã refresh token thành công.");
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleTaskSubmit(event) {
    event?.preventDefault?.();

    if (!isAuthenticated) {
      showToast("Bạn cần đăng nhập trước khi tạo task.", "error");
      navigate("/login");
      return;
    }

    try {
      const draft = isEditingTask ? detailDraft : taskForm;
      const payload = {
        type: draft.type,
        customTypeName: draft.type === "Custom" ? draft.customTypeName : null,
        inputData: draft.inputData,
        startedAt: draft.scheduledStartAt ? new Date(draft.scheduledStartAt).toISOString() : null,
        completedAt: draft.scheduledEndAt ? new Date(draft.scheduledEndAt).toISOString() : null
      };

      const result = isEditingTask
        ? await request(`/api/tasks/${editingTaskId}`, {
            method: "PUT",
            body: JSON.stringify(payload)
          })
        : await request("/api/tasks", {
            method: "POST",
            body: JSON.stringify(payload)
          });

      setTaskForm(initialTaskForm);
      setEditingTaskId("");
      setDetailDraft(initialDetailDraft);
      setSelectedTaskId(result.taskId);
      showToast(isEditingTask ? "Task đã được cập nhật." : "Task đã được tạo.");
      await loadTasks();
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleDeleteTask(taskId) {
    try {
      await request(`/api/tasks/${taskId}`, { method: "DELETE" });

      if (editingTaskId === taskId) {
        setEditingTaskId("");
        setTaskForm(initialTaskForm);
        setDetailDraft(initialDetailDraft);
      }

      if (selectedTaskId === taskId) {
        setSelectedTaskId("");
        setSelectedTask(null);
      }

      showToast("Task đã được xóa.");
      await loadTasks();
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleRetryTask(taskId) {
    try {
      const result = await request(`/api/tasks/${taskId}/retry`, { method: "POST" });
      setSelectedTaskId(result.taskId);
      showToast("Task đã được đưa vào hàng đợi lại.");
      await loadTasks();
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleStartTask(taskId) {
    try {
      const result = await request(`/api/tasks/${taskId}/start`, { method: "POST" });
      setSelectedTaskId(result.taskId);
      showToast("Task đã bắt đầu xử lý.");
      await loadTasks();
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleCompleteTask(taskId) {
    try {
      const result = await request(`/api/tasks/${taskId}/complete`, { method: "POST" });
      setSelectedTaskId(result.taskId);
      showToast("Task đã kết thúc xử lý.");
      await loadTasks();
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  async function handleCancelTask(taskId) {
    try {
      await request(`/api/tasks/${taskId}/cancel`, { method: "POST" });
      if (selectedTaskId === taskId) {
        setSelectedTaskId("");
        setSelectedTask(null);
      }
      showToast("Task đã được hủy.");
      await loadTasks();
    } catch (error) {
      showToast(error.message, "error");
    }
  }

  function handleEditTask(task) {
    setEditingTaskId(task.taskId);
    setDetailDraft({
      type: mapTaskTypeToValue(task.type),
      customTypeName: task.customTypeName || "",
      inputData: task.inputData || "",
      scheduledStartAt: toDateTimeLocal(task.startedAt),
      scheduledEndAt: toDateTimeLocal(task.completedAt)
    });
    setTaskForm({
      type: mapTaskTypeToValue(task.type),
      customTypeName: task.customTypeName || "",
      inputData: task.inputData || "",
      scheduledStartAt: toDateTimeLocal(task.startedAt),
      scheduledEndAt: toDateTimeLocal(task.completedAt)
    });
  }

  function handleCancelEditTask() {
    setEditingTaskId("");
    setDetailDraft(initialDetailDraft);
    setTaskForm(initialTaskForm);
  }

  function handleDetailDraftChange(event) {
    const { name, value } = event.target;
    setDetailDraft((prev) => ({
      ...prev,
      [name]: value,
      ...(name === "type" && value !== "Custom" ? { customTypeName: "" } : {})
    }));
  }

  function handleLogout() {
    resetAuthState();
    showToast("Bạn đã đăng xuất.");
    navigate("/");
  }

  function showToast(message, type = "success") {
    setToast({ message, type });
  }

  useEffect(() => {
    if (!toast) {
      return undefined;
    }

    const timer = window.setTimeout(() => setToast(null), 3200);
    return () => window.clearTimeout(timer);
  }, [toast]);

  function handleRegisterChange(event) {
    const { name, value } = event.target;
    setRegisterForm((current) => ({ ...current, [name]: value }));
  }

  function handleLoginChange(event) {
    const { name, value } = event.target;
    setLoginForm((current) => ({ ...current, [name]: value }));
  }

  function handleTaskFormChange(event) {
    const { name, value } = event.target;
    setTaskForm((current) => ({
      ...current,
      [name]: value,
      ...(name === "type" && value !== "Custom" ? { customTypeName: "" } : {})
    }));
  }

  function enableCustomTaskType() {
    setTaskForm((current) => ({ ...current, type: "Custom" }));
  }

  function disableCustomTaskType() {
    setTaskForm((current) => ({ ...current, type: "TextSummarization", customTypeName: "" }));
  }

  function enableCustomDetailType() {
    setDetailDraft((current) => ({ ...current, type: "Custom" }));
  }

  function disableCustomDetailType() {
    setDetailDraft((current) => ({ ...current, type: "TextSummarization", customTypeName: "" }));
  }

  const sessionLabel = isAuthenticated && session.user ? `Xin chào, ${session.user.username}` : "Chưa đăng nhập";
  const sessionDetail =
    isAuthenticated && session.user
      ? `Role: ${session.user.role} | Email: ${session.user.email}`
      : "Đăng nhập để tạo và theo dõi task của bạn.";

  return (
    <>
      <div className="page-glow page-glow-a"></div>
      <div className="page-glow page-glow-b"></div>

      <TopBar isAuthenticated={isAuthenticated} user={session.user} onLogout={handleLogout} />

      <main className="shell">
        <Routes>
          <Route
            path="/"
            element={
              <HomePage
                healthLabel={healthLabel}
                sessionLabel={sessionLabel}
                sessionDetail={sessionDetail}
                apiBase={import.meta.env.VITE_REACT_APP_API_BASE_URL || window.location.origin}
                isAuthenticated={isAuthenticated}
              />
            }
          />
          <Route
            path="/login"
            element={
              isAuthenticated ? (
                <Navigate to="/dashboard" replace />
              ) : (
                <AuthPage mode="login" form={loginForm} onChange={handleLoginChange} onSubmit={handleLoginSubmit} />
              )
            }
          />
          <Route
            path="/register"
            element={
              isAuthenticated ? (
                <Navigate to="/dashboard" replace />
              ) : (
                <AuthPage
                  mode="register"
                  form={registerForm}
                  onChange={handleRegisterChange}
                  onSubmit={handleRegisterSubmit}
                />
              )
            }
          />
          <Route
            path="/dashboard"
            element={
              <DashboardPage
                user={session.user}
                stats={stats}
                taskForm={taskForm}
                isEditingTask={isEditingTask}
                tasks={tasks}
                selectedTaskId={selectedTaskId}
                selectedTask={selectedTask}
                detailDraft={detailDraft}
                lastTaskSyncAt={lastTaskSyncAt}
                currentFilter={currentFilter}
                isAuthenticated={isAuthenticated}
                onTaskFormChange={handleTaskFormChange}
                onTaskSubmit={handleTaskSubmit}
                onCancelEditTask={handleCancelEditTask}
                onEnableCustomType={enableCustomTaskType}
                onDisableCustomType={disableCustomTaskType}
                onDetailDraftChange={handleDetailDraftChange}
                onEnableCustomDetailType={enableCustomDetailType}
                onDisableCustomDetailType={disableCustomDetailType}
                onFilterChange={setCurrentFilter}
                onSelectTask={setSelectedTaskId}
                onRefreshProfile={loadProfile}
                onRefreshTasks={() => loadTasks(true)}
                onRefreshToken={handleRefreshToken}
                onEditTask={handleEditTask}
                onDeleteTask={handleDeleteTask}
                onRetryTask={handleRetryTask}
                onStartTask={handleStartTask}
                onCompleteTask={handleCompleteTask}
                onCancelTask={handleCancelTask}
              />
            }
          />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>

      <Toast toast={toast} />
    </>
  );
}
