function insertAtCursor(elementId, syntax) {
    const el = document.getElementById(elementId);
    if (!el) return;
    const start = el.selectionStart;
    const end = el.selectionEnd;
    const text = el.value;
    const before = text.substring(0, start);
    const after = text.substring(end, text.length);
    el.value = before + syntax + after;
    el.selectionStart = el.selectionEnd = start + syntax.length;
    el.focus();
    // Trigger Blazor change
    el.dispatchEvent(new Event('input', { bubbles: true }));
}
