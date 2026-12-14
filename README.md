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
O g-RIA roda inteiro no navegador: escolha **Interpretador** ou **Compilador + VM** para usar o mesmo núcleo do CLI e da IDE.
Os diagnósticos são clicáveis e selecionam o trecho do código. Nenhum rabisco é enviado a um servidor.

O **Soprar ideias** sugere funções e comandos, como `tocaOBarco`, `contaNoDedo`, `bréca` e `vaza`, com assinatura, explicação e exemplo durante a digitação.
O painel de detalhes também mostra a categoria. O catálogo vem dos comentários XML do núcleo (`summary`, `remarks`, `example` e metadados `completion`), compilados e incorporados automaticamente ao playground. Edite a documentação junto aos comandos em `Basicão/Lexador.cs` e à instrução `Blá` em `Basicão/Validador.cs`; `Mimimi` herda seu resumo de `Vareiável.Mimimi`. Não existe uma segunda cópia das descrições na interface nem um arquivo XML para atualizar à mão.
No desktop, código e Matraca ficam lado a lado; no celular, a saída fica abaixo do editor.
O seletor de visual alterna entre **Sou Foda** (o escuro original) e **Pé Vermeio** (janelas e botões inspirados no Windows 98). A escolha fica salva só neste navegador, sem mexer no seu código.
Use **Ctrl+Espaço** (ou o botão) para explorar tudo, **↑/↓** para navegar, **Tab/Enter** para inserir e **Esc** para fechar.
Reconhece funções nativas como `Blá`, as palavras da linguagem e funções declaradas com `puxadinho` no próprio rabisco, mesmo com código ainda incompleto.
Para booleanos, use `Sérião` com `éVera` ou `migué`: `Sérião temCor = migué;`.
Use `grudado` quando as duas condições precisam valer e `tantoFaz` quando basta uma.
Ao abrir uma chamada, mostra os parâmetros e destaca o argumento atual. Não oferece sugestões dentro de textos ou comentários.

Pra juntar uma porção de valores, use `Penca`. Os índices começam no zero; `quantos` conta os itens e `botaMais` põe mais um no fim. Rode o causo **Uma Penca de quitutes** em qualquer um dos dois motores:

```text
Penca quitutes = ["café", "bolo"];
quitutes[1] = "bolo de fubá";
botaMais(quitutes, "pão de queijo");
contaNoDedo (i = 0; i < quantos(quitutes); i = i + 1) {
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
- **Windows** apenas para a IDE **Caranga Studio** (WPF). O CLI **Corre**, o interpretador e os testes rodam em Linux, macOS e Windows.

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

# Abrir a IDE Caranga Studio (somente Windows)
dotnet run --project moio/G-Ria.Caranga

# Rodar os testes
dotnet test G-Ria.slnx                                  # Windows
dotnet test G-Ria.slnx -p:EnableWindowsTargeting=true   # Linux / macOS
```

Guias completos: [Corre (CLI e REPL)](tool/docfx_project/cachimônia/corre.md), [Caranga Studio (IDE)](tool/docfx_project/cachimônia/caranga.md) e [gramática](tool/docfx_project/cachimônia/gramatica.md).

# Dicionário
Aqui vão ficar o significado de cada gíria usada no sistema, a título de conhecimento cultural desnecessário


# Comandos úteis

```
Checkout
git checkout --orphan latest_branch

Add all the files
git add -A

Commit the changes
git commit -am "commit message"

Delete the branch
git branch -D main

Rename the current branch to main
git branch -m main

Finally, force update your repository
git push -f origin main

git gc --aggressive --prune=all
```
