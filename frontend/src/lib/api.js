const storageKeys = {
  accessToken: "pulse_task_access_token",
  refreshToken: "pulse_task_refresh_token",
  user: "pulse_task_user"
};

export function readSession() {
  return {
    accessToken: localStorage.getItem(storageKeys.accessToken) || "",
    refreshToken: localStorage.getItem(storageKeys.refreshToken) || "",
    user: safeJsonParse(localStorage.getItem(storageKeys.user))
  };
}

export function persistSession(session) {
  localStorage.setItem(storageKeys.accessToken, session.accessToken || "");
  localStorage.setItem(storageKeys.refreshToken, session.refreshToken || "");
  localStorage.setItem(storageKeys.user, JSON.stringify(session.user || null));
}

export function clearSession() {
  persistSession({ accessToken: "", refreshToken: "", user: null });
}

export async function apiRequest(path, options = {}, session, onUnauthorized) {
  const { handleUnauthorized = true, ...fetchOptions } = options;
  const headers = {
    ...(fetchOptions.body ? { "Content-Type": "application/json" } : {}),
    ...(fetchOptions.headers || {})
  };

  if (session?.accessToken) {
    headers.Authorization = `Bearer ${session.accessToken}`;
  }

  const response = await fetch(path, {
    ...fetchOptions,
    headers
  });

  if (response.status === 401 && handleUnauthorized && onUnauthorized) {
    await onUnauthorized();
    throw new Error("Session expired. Please sign in again.");
  }

  const contentType = response.headers.get("content-type") || "";
  const payload = contentType.includes("application/json")
    ? await response.json()
    : await response.text();

  if (!response.ok) {
    throw new Error(extractErrorMessage(payload, response.status));
  }

  return payload;
}

function safeJsonParse(value) {
  try {
    return value ? JSON.parse(value) : null;
  } catch {
    return null;
  }
}

function extractErrorMessage(payload, status) {
  if (typeof payload === "string") {
    return payload || `Request failed with status ${status}.`;
  }

  if (payload?.detail) {
    return payload.detail;
  }

  if (payload?.title) {
    return payload.title;
  }

  if (payload?.errors) {
    const firstError = Object.values(payload.errors).flat()[0];
    if (firstError) {
      return firstError;
    }
  }

  return `Request failed with status ${status}.`;
}
