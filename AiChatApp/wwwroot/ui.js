window.ui = {
    scrollEnd: () => {
        const el = document.getElementById('__end');
        if (el) el.scrollIntoView({ behavior: 'auto', block: 'end' });
    }
};
