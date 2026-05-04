export function formatDate(value) {
  if (!value) {
    return "-";
  }

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return value;
  }

  return new Intl.DateTimeFormat("vi-VN", {
    dateStyle: "medium",
    timeStyle: "short"
  }).format(date);
}

export function shorten(value, maxLength) {
  if (!value || value.length <= maxLength) {
    return value || "";
  }

  return `${value.slice(0, maxLength - 3)}...`;
}

export function statusClass(status) {
  switch (status) {
    case "Pending":
      return "status-pending";
    case "Processing":
      return "status-processing";
    case "Completed":
      return "status-completed";
    case "Failed":
      return "status-failed";
    default:
      return "";
  }
}

export function statusToNumber(status) {
  switch (status) {
    case "Pending":
      return 1;
    case "Processing":
      return 2;
    case "Completed":
      return 3;
    case "Failed":
      return 4;
    default:
      return 0;
  }
}

export function mapTaskTypeToValue(type) {
  switch (type) {
    case "TextSummarization":
    case "Text Summarization":
    case 1:
      return "TextSummarization";
    case "SpeechToText":
    case "Speech To Text":
    case 2:
      return "SpeechToText";
    case "Translation":
    case 3:
      return "Translation";
    case "Custom":
    case 99:
      return "Custom";
    default:
      return "TextSummarization";
  }
}

export function getTaskTypeDisplayName(type, customTypeName) {
  if (type === "Custom") {
    return customTypeName || "Custom";
  }

  switch (type) {
    case "TextSummarization":
      return "Text Summarization";
    case "SpeechToText":
      return "Speech To Text";
    case "Translation":
      return "Translation";
    default:
      return customTypeName || type || "-";
  }
}

export function toDateTimeLocal(value) {
  if (!value) {
    return "";
  }

  const date = new Date(value);
  if (Number.isNaN(date.getTime())) {
    return "";
  }

  const tzOffset = date.getTimezoneOffset();
  const localDate = new Date(date.getTime() - tzOffset * 60000);
  return localDate.toISOString().slice(0, 16);
}
