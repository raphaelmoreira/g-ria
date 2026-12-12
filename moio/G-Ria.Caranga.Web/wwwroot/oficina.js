window.caranga = {
    preparar(editor, linhas, dotnet) {
        editor.addEventListener('scroll', () => { linhas.scrollTop = editor.scrollTop; });
        document.addEventListener('keydown', event => {
            if ((event.ctrlKey || event.metaKey) && event.key === 'Enter') {
                event.preventDefault();
                dotnet.invokeMethodAsync('Rodar');
            }
        });
    },
    pular(editor, inicio, tamanho) {
        editor.focus();
        editor.setSelectionRange(inicio, inicio + tamanho);
        const linha = editor.value.slice(0, inicio).split('\n').length - 1;
        editor.scrollTop = Math.max(0, linha * parseFloat(getComputedStyle(editor).lineHeight) - editor.clientHeight / 2);
    }
};
