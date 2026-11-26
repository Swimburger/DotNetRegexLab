globalThis.regexLab = {
  insertText(element, token) {
    if (!(element instanceof HTMLTextAreaElement || element instanceof HTMLInputElement)) return token;
    const start = element.selectionStart ?? element.value.length;
    const end = element.selectionEnd ?? start;
    const value = `${element.value.slice(0, start)}${token}${element.value.slice(end)}`;
    element.value = value;
    element.focus();
    element.setSelectionRange(start + token.length, start + token.length);
    return value;
  },
  async copyText(text) {
    try {
      await navigator.clipboard.writeText(text);
      return true;
    } catch {
      return false;
    }
  },
  focus(id) {
    requestAnimationFrame(() => document.getElementById(id)?.focus({ preventScroll: false }));
  }
};

document.addEventListener("click", (event) => {
  if (event.target instanceof HTMLElement && event.target.closest("#blazor-error-ui .dismiss")) {
    const error = document.getElementById("blazor-error-ui");
    if (error) error.style.display = "none";
  }
});
