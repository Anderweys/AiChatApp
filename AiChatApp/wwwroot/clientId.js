window.clientId = {
    getOrCreate: () => {
        const KEY = 'ai_chat_aid';
        let v = localStorage.getItem(KEY);
        if (!v) {

            const bytes = new Uint8Array(16);
            crypto.getRandomValues(bytes);
            v = btoa(String.fromCharCode(...bytes));
            localStorage.setItem(KEY, v);
        }
        return v;
    }
};
