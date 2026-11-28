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
  },
  getInitialState() {
    const payload = readSharedPayload();
    const remember = localStorage.getItem(rememberKey) === "true";
    if (payload) return { payload, source: "share", remember };
    return { payload: remember ? localStorage.getItem(stateKey) : null, source: "saved", remember };
  },
  async copyShareUrl(payload) {
    const bytes = new TextEncoder().encode(payload);
    if (bytes.byteLength > 18_000) return "too-large";
    const encoded = bytesToBase64Url(bytes);
    const url = new URL(location.href);
    url.search = "";
    url.hash = `state=${encoded}`;
    try {
      await navigator.clipboard.writeText(url.href);
      return "copied";
    } catch {
      return "failed";
    }
  },
  saveState(payload) {
    localStorage.setItem(rememberKey, "true");
    localStorage.setItem(stateKey, payload);
  },
  clearSavedState() {
    localStorage.removeItem(rememberKey);
    localStorage.removeItem(stateKey);
  },
  clearShareFragment() {
    if (location.hash.startsWith("#state=")) history.replaceState(null, "", `${location.pathname}${location.search}`);
  }
};

const stateKey = "swimburger.regex.state.v1";
const rememberKey = "swimburger.regex.remember.v1";

function bytesToBase64Url(bytes) {
  let binary = "";
  for (let index = 0; index < bytes.length; index += 0x8000) {
    binary += String.fromCharCode(...bytes.subarray(index, index + 0x8000));
  }
  return btoa(binary).replaceAll("+", "-").replaceAll("/", "_").replace(/=+$/u, "");
}

function readSharedPayload() {
  if (!location.hash.startsWith("#state=")) return null;
  try {
    const encoded = location.hash.slice(7);
    if (!encoded || encoded.length > 30_000) return null;
    const base64 = encoded.replaceAll("-", "+").replaceAll("_", "/").padEnd(Math.ceil(encoded.length / 4) * 4, "=");
    const binary = atob(base64);
    const bytes = Uint8Array.from(binary, character => character.charCodeAt(0));
    return new TextDecoder("utf-8", { fatal: true }).decode(bytes);
  } catch {
    return null;
  }
}

document.addEventListener("click", (event) => {
  if (event.target instanceof HTMLElement && event.target.closest("#blazor-error-ui .dismiss")) {
    const error = document.getElementById("blazor-error-ui");
    if (error) error.style.display = "none";
  }
});
