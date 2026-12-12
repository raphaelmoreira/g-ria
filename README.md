# Mano, seja bem vindo ao g-RIA
_Reverberação dum Indiscutível Desenvolvimento_

Linguagem de programação singular, de escrita emblemática, semântica prosáica, sintaxe rupestre e ostentação em gírias 
caboclas é o que você irá encontrar em **g-RIA**. Uma plataforma barroca e descompromissada com a realidade, cuja finalidade 
é exercitar a prática austera da edificação de um compilador _ad-hoc-pt-BR-interiorano_, sem quaisquer fins acadêmicos.

Puxe um caixote de tomate, sente-se confortavelmente e vamos prozear!

Todo pitaco serve!

# Primeiros passos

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
