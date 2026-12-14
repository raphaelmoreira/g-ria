window.caranga = {
    editores: new WeakMap(),
    preparar(editor, linhas, destaque, dotnet) {
        const painel = document.getElementById('ideias');
        const corpo = painel.querySelector('.completion-body');
        const lista = painel.querySelector('.completion-list');
        const detalhe = painel.querySelector('.completion-detail');
        const ajuda = painel.querySelector('.signature-help');
        const teclas = painel.querySelector('.completion-keys');
        const controle = new AbortController();
        const opções = { signal: controle.signal };
        let consulta, selecionado = 0, versão = 0, timer, últimoValor = editor.value, compondo = false;

        function alinharRolagem() {
            linhas.scrollTop = editor.scrollTop;
            if (destaque) {
                destaque.scrollTop = editor.scrollTop;
                destaque.scrollLeft = editor.scrollLeft;
            }
        }

        function fechar() {
            clearTimeout(timer);
            versão++;
            consulta = null;
            painel.hidden = true;
            editor.setAttribute('aria-expanded', 'false');
            editor.removeAttribute('aria-activedescendant');
        }
        function elemento(tag, classe, texto) {
            const nó = document.createElement(tag);
            if (classe) nó.className = classe;
            if (texto !== undefined) nó.textContent = texto;
            return nó;
        }
        function selecionar(índice) {
            selecionado = índice;
            [...lista.children].forEach((nó, i) => nó.setAttribute('aria-selected', String(i === índice)));
            const item = consulta.sugestões[índice];
            const descrição = elemento('p', '');
            let início = 0;
            for (const negrito of item.negritos) {
                const fim = negrito.início + negrito.comprimento;
                descrição.append(item.descrição.slice(início, negrito.início),
                    elemento('b', '', item.descrição.slice(negrito.início, fim)));
                início = fim;
            }
            descrição.append(item.descrição.slice(início));
            detalhe.replaceChildren(elemento('div', 'completion-category', item.categoria), elemento('strong', '', item.assinatura),
                descrição, elemento('code', '', item.exemplo));
            editor.setAttribute('aria-activedescendant', lista.children[índice].id);
            lista.children[índice].scrollIntoView({ block: 'nearest' });
        }
        function inserir(índice) {
            if (!consulta || editor.readOnly) return;
            if (editor.selectionStart !== editor.selectionEnd || editor.selectionStart !== consulta.início + consulta.prefixo.length) {
                fechar(); return;
            }
            const item = consulta.sugestões[índice];
            editor.focus();
            const início = consulta.início;
            editor.setRangeText(item.inserção, início, consulta.fim, 'end');
            const cursor = início + item.cursor;
            editor.setSelectionRange(cursor, cursor);
            últimoValor = editor.value;
            fechar();
            editor.dispatchEvent(new Event('input', { bubbles: true }));
        }
        async function consultar(manual = false) {
            clearTimeout(timer);
            if (editor.readOnly || compondo || document.activeElement !== editor || editor.selectionStart !== editor.selectionEnd) { fechar(); return; }
            const atual = ++versão, fonte = editor.value, posição = editor.selectionStart;
            try {
                const resultado = await dotnet.invokeMethodAsync('Consultar', fonte, posição);
                if (atual !== versão || fonte !== editor.value || posição !== editor.selectionStart || editor.readOnly || document.activeElement !== editor) return;
                consulta = resultado;
                const mostrarLista = resultado.sugestões.length > 0 && (manual || resultado.prefixo.length > 0);
                corpo.hidden = teclas.hidden = !mostrarLista;
                ajuda.hidden = !resultado.chamada;
                lista.replaceChildren();
                editor.setAttribute('aria-expanded', String(mostrarLista));
                editor.removeAttribute('aria-activedescendant');
                if (mostrarLista) {
                    resultado.sugestões.forEach((item, i) => {
                        const opção = elemento('div', 'completion-option');
                        opção.id = `ideia-${i}`;
                        opção.dataset.indice = i;
                        opção.setAttribute('role', 'option');
                        opção.append(elemento('span', '', item.nome), elemento('small', '', item.categoria));
                        lista.append(opção);
                    });
                    selecionar(0);
                }
                if (resultado.chamada) {
                    const chamada = resultado.chamada;
                    ajuda.replaceChildren(elemento('span', '', `${chamada.nome}(`));
                    chamada.parâmetros.forEach((p, i) => {
                        if (i) ajuda.append(', ');
                        ajuda.append(elemento(i === chamada.ativo ? 'strong' : 'span', '', p));
                    });
                    ajuda.append(')');
                    if (chamada.parâmetros.length) ajuda.append(elemento('small', '', ` · argumento ${chamada.ativo + 1} de ${chamada.parâmetros.length}`));
                }
                painel.hidden = !mostrarLista && !resultado.chamada;
            } catch {
                // Pedidos antigos podem terminar durante a desmontagem do componente.
                if (atual === versão) fechar();
            }
        }
        function agendar() {
            fechar(); // Nunca aceite uma sugestão da versão anterior do código.
            timer = setTimeout(() => consultar(), 100);
        }
        // Não aceite no pointerdown: um toque pode virar rolagem. O click nativo
        // só chega após um toque concluído; mousedown preserva o foco no editor.
        lista.addEventListener('mousedown', event => event.preventDefault(), opções);
        lista.addEventListener('click', event => {
            const opção = event.target.closest('[role="option"]');
            if (opção) inserir(Number(opção.dataset.indice));
        }, opções);
        editor.addEventListener('input', () => { últimoValor = editor.value; agendar(); }, opções);
        editor.addEventListener('click', agendar, opções);
        editor.addEventListener('select', () => { if (editor.selectionStart !== editor.selectionEnd) fechar(); }, opções);
        document.addEventListener('selectionchange', () => {
            if (document.activeElement === editor && consulta &&
                (editor.selectionStart !== editor.selectionEnd || editor.selectionStart !== consulta.início + consulta.prefixo.length)) agendar();
        }, opções);
        editor.addEventListener('blur', fechar, opções);
        editor.addEventListener('compositionstart', () => { compondo = true; fechar(); }, opções);
        editor.addEventListener('compositionend', () => { compondo = false; agendar(); }, opções);
        editor.addEventListener('scroll', alinharRolagem, opções);
        editor.addEventListener('keydown', event => {
            if (event.isComposing || compondo) return;
            if ((event.ctrlKey || event.metaKey) && event.code === 'Space') {
                event.preventDefault(); consultar(true); return;
            }
            if (event.key === 'Escape') { event.preventDefault(); fechar(); return; }
            const navegação = ['ArrowLeft', 'ArrowRight', 'ArrowUp', 'ArrowDown', 'Home', 'End', 'PageUp', 'PageDown'].includes(event.key);
            if ((event.ctrlKey || event.metaKey || event.shiftKey) && (navegação || event.key.toLowerCase() === 'a')) {
                agendar(); return;
            }
            if (event.ctrlKey || event.metaKey || event.altKey) return;
            if (!corpo.hidden && !painel.hidden && consulta) {
                if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
                    event.preventDefault();
                    selecionar((selecionado + (event.key === 'ArrowDown' ? 1 : -1) + consulta.sugestões.length) % consulta.sugestões.length);
                    return;
                }
                if (event.key === 'Tab' || event.key === 'Enter') { event.preventDefault(); inserir(selecionado); return; }
            }
            if (navegação) agendar();
        }, opções);
        document.addEventListener('keydown', event => {
            if ((event.ctrlKey || event.metaKey) && event.key === 'Enter') {
                event.preventDefault(); fechar(); dotnet.invokeMethodAsync('Rodar');
            }
        }, opções);
        alinharRolagem();
        this.editores.set(editor, {
            fechar,
            alinharRolagem,
            sugerir() { editor.focus(); consultar(true); },
            sincronizar() {
                if (editor.value !== últimoValor || editor.readOnly) { últimoValor = editor.value; fechar(); }
                alinharRolagem();
            },
            limpar() { fechar(); controle.abort(); }
        });
    },
    sugerir(editor) { this.editores.get(editor)?.sugerir(); },
    sincronizar(editor) { this.editores.get(editor)?.sincronizar(); },
    limpar(editor) { this.editores.get(editor)?.limpar(); this.editores.delete(editor); },
    pular(editor, inicio, tamanho) {
        const estado = this.editores.get(editor);
        estado?.fechar();
        editor.focus();
        editor.setSelectionRange(inicio, inicio + tamanho);
        const linha = editor.value.slice(0, inicio).split('\n').length - 1;
        editor.scrollTop = Math.max(0, linha * parseFloat(getComputedStyle(editor).lineHeight) - editor.clientHeight / 2);
        estado?.alinharRolagem();
    }
};
