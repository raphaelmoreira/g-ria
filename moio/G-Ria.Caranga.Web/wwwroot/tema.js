// Aplica antes dos estilos e do Blazor para evitar piscar no tema errado.
window.carangaTema = (() => {
    const chave = 'caranga-tema';
    function aplicar(tema, salvar = true) {
        const atual = tema === 'pe-vermelho' ? 'pe-vermelho' : 'bonzao';
        document.documentElement.dataset.tema = atual;
        document.querySelector('meta[name="theme-color"]')?.setAttribute('content',
            atual === 'pe-vermelho' ? '#008080' : '#141719');
        if (salvar) {
            try { localStorage.setItem(chave, atual); }
            catch { /* Tema continua funcionando quando o armazenamento está bloqueado. */ }
        }
        return atual;
    }
    let salvo;
    try { salvo = localStorage.getItem(chave); }
    catch { /* Navegação sem armazenamento usa o visual original. */ }
    aplicar(salvo, false);
    return { aplicar, atual: () => document.documentElement.dataset.tema };
})();
