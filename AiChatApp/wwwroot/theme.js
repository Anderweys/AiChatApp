(function () {
    const KEY = "ui-theme";
    const HTML = document.documentElement;
    const BTN_SEL = "#themeToggleBtn";

    const cur = () => (localStorage.getItem(KEY) === "light" ? "light" : "dark");

    function apply(mode) {
        if (mode === "light") HTML.classList.add("light"); else HTML.classList.remove("light");
        localStorage.setItem(KEY, mode);
        HTML.setAttribute("data-theme", mode);
        setBtn(mode);
        console.log("[theme] apply", mode);
    }

    function setBtn(mode) {
        const btn = document.querySelector(BTN_SEL);
        if (!btn) return;
        btn.textContent = mode === "light" ? "☀️ Light" : "🌙 Dark";
        btn.setAttribute("aria-label", "Toggle theme (" + mode + ")");
    }

    // делегирование — работает даже если кнопка пересоздалась
    document.addEventListener("click", (e) => {
        const btn = e.target.closest?.(BTN_SEL);
        if (!btn) return;
        e.preventDefault();
        apply(cur() === "light" ? "dark" : "light");
    });

    document.addEventListener("DOMContentLoaded", () => setBtn(cur()));
    window.addEventListener("blazor:navigation-end", () => apply(cur()));
    document.addEventListener("visibilitychange", () => { if (!document.hidden) apply(cur()); });

    // экспорт на всякий случай
    window.theme = { current: cur, apply, toggle: () => apply(cur() === "light" ? "dark" : "light") };
})();
