export function enterHandler(textarea, dotNetHelper) {
    if (!textarea) return null;

    const isDesktopQuery = window.matchMedia('(hover: hover) and (pointer: fine)');
    
    const handler = (e) => {
        if (e.isComposing) return;
        if (!isDesktopQuery.matches) return;

        if (e.key === 'Enter' && !e.shiftKey) {
            e.preventDefault();

            const text = textarea.value.trim();
            if (!text) return;

            textarea.value = '';
            dotNetHelper.invokeMethodAsync('Send', text);
        }
    };

    textarea.addEventListener('keydown', handler);

    return {
        dispose: () => textarea.removeEventListener('keydown', handler)
    };
}

export function consumeValue(textarea) {
    if (!textarea) return '';

    const text = textarea.value.trim();
    textarea.value = '';
    return text;
}