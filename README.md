# Mano, seja bem vindo ao g-RIA
_Reverberação duma Indiscutível Arenga_

Linguagem de programação singular, de escrita emblemática, semântica prosáica, sintaxe rupestre e ostentação em gírias 
caboclas é o que você irá encontrar em **g-RIA**. Uma plataforma barroca e descompromissada com a realidade, cuja finalidade 
é exercitar a prática austera da edificação de um compilador _ad-hoc-pt-BR-interiorano_, sem quaisquer fins acadêmicos.

Puxe um caixote de tomate, sente-se confortavelmente e vamos prozear!

Todo pitaco serve!

# Primeiros passos

## Brincar agora, sem instalar nada

Abra o **[Caranga Web](https://raphaelmoreira.github.io/g-ria/)**, escolha um causo e clique em **Dar partida** (ou `Ctrl+Enter` / `⌘+Enter`).
O g-RIA roda inteiro no navegador: escolha **Interpretador** ou **Compilador + VM** para usar o mesmo núcleo do CLI.
Os diagnósticos são clicáveis e selecionam o trecho do código. Nenhum rabisco é enviado a um servidor.

O **Soprar ideias** sugere funções e comandos, como `tocaOBarco`, `contaNoDedo`, `bréca`, `pulaEssa` e `vaza`, com assinatura, explicação e exemplo durante a digitação.
O painel de detalhes também mostra a categoria. O catálogo vem dos comentários XML do núcleo (`summary`, `remarks`, `example` e metadados `completion`), compilados e incorporados automaticamente ao playground. Edite a documentação junto aos comandos em `Basicão/Lexador.cs` e às funções nativas em `Basicão/Validador.cs`; `Mimimi` herda seu resumo de `Vareiável.Mimimi`. Não existe uma segunda cópia das descrições na interface nem um arquivo XML para atualizar à mão.
No desktop, código e Matraca ficam lado a lado; no celular, a saída fica abaixo do editor.
O seletor de visual alterna entre **Sou Foda** (o escuro original), **Pé Vermeio** (janelas e botões inspirados no Windows 98) e **Véi paia** (oficina industrial: cobre, canos, saca de café e máquina de escrever). A escolha fica salva só neste navegador, sem mexer no seu código.
Use **Ctrl+Espaço** (ou o botão) para explorar tudo, **↑/↓** para navegar, **Tab/Enter** para inserir e **Esc** para fechar.
Reconhece funções nativas como `Blá` e `Desembucha`, as palavras da linguagem e funções declaradas com `puxadinho` no próprio rabisco, mesmo com código ainda incompleto.
Para booleanos, use `Sérião` com `éVera` ou `migué`: `Sérião temCor = migué;`.
Use `grudado` quando as duas condições precisam valer, `tantoFaz` quando basta uma e `nem` para inverter.
Ao abrir uma chamada, mostra os parâmetros e destaca o argumento atual. Não oferece sugestões dentro de textos ou comentários.

Pra puxar conversa, use `Mimimi nome = Desembucha("Qual seu nome?");`. Rode o causo **Desembucha, sô!**: a Caranga Web abre uma caixinha e o Corre lê uma linha do terminal. Os dois motores devolvem a resposta como `Mimimi`.

Se a resposta precisa virar número, use `Pingado idade = viraPingado(Desembucha("Idade?"));`. No causo **Vira número, sô!**, experimente digitar `5` e depois `abacate`: texto que não representa um inteiro lança uma exceção que dá pra pegar com `caiDentro`/`deuRuim`.

Pra conta com fração, use `Trocado café = 3.5;`. No causo **Cadê meu Trocado?**, `deuRuim (BuracoNegro erro)` pega só divisão por zero.

Pra juntar uma porção de valores, use `Penca`. Os índices começam no zero; `tentos` conta os itens e `botaMais` põe mais um no fim. Rode o causo **Uma Penca de quitutes** em qualquer um dos dois motores:

```text
Penca quitutes = ["café", "bolo"];
quitutes[1] = "bolo de fubá";
botaMais(quitutes, "pão de queijo");
contaNoDedo (i = 0; i < tentos(quitutes); i = i + 1) {
    Blá(quitutes[i]);
}
```

O primeiro acesso baixa o runtime .NET; depois é só prosear. O playground limita fonte, instruções, texto, memória das listas e saída para não engasgar a aba.
Os rabiscos ficam apenas na aba: recarregar a página descarta suas alterações.

Para desenvolver o playground (qualquer sistema com .NET 10):

```sh
dotnet run --project moio/G-Ria.Caranga.Web
```

O workflow [Caranga Web](.github/workflows/caranga-web.yml) compila e testa a solução, publica o WebAssembly em PRs e o entrega no GitHub Pages a cada push em `main`.
Na primeira publicação, o repositório deve usar **Settings → Pages → Source: GitHub Actions**.
O workflow ajusta o `<base href>` para `/g-ria/`; não precisa de backend, banco ou chave de API.

## Dependências

- [SDK do .NET 10](https://dotnet.microsoft.com/download/dotnet/10.0) (único requisito; sem dependências externas no runtime).

## Rodar localmente

```sh
git clone https://github.com/raphaelmoreira/g-ria.git
cd g-ria

# Interpretar um arquivo .gria (exemplo incluso no repo)
dotnet run --project moio/G-Ria.Corre -- rode funfa/G-Ria.Paranauê.Funfa/ola-do-manual.gria

# Abrir o modo interativo (REPL)
dotnet run --project moio/G-Ria.Corre -- proseie

# Compilar para bytecode (.griac) e rodar na VM
dotnet run --project moio/G-Ria.Corre -- compile funfa/G-Ria.Paranauê.Funfa/ola-do-manual.gria ola.griac
dotnet run --project moio/G-Ria.Corre -- rode ola.griac

# Rodar os testes
dotnet test G-Ria.slnx
```

Guias completos: [Corre (CLI e REPL)](docs/corre.md), [Caranga Web](docs/caranga.md), [gramática](docs/gramatica.md) e [Paranauê (bytecode e VM)](docs/paranaue.md).
