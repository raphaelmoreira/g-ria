# Corre e proseie

Com o SDK do .NET 10 instalado, execute os comandos abaixo na raiz do repositório. `dotnet run --project moio/G-Ria.Corre -- …` é o jeito de chamar o Corre a partir do código-fonte.

## Um rabisco pra toda viagem

Salve este programa em UTF-8 como `prosa.gria` na raiz do repositório:

```text
puxadinho saúda(nome) {
    vaza "Ô, " + nome + "!";
}
Blá(saúda("sô"));
```

| Modo | O que funfa |
| --- | --- |
| `rode arquivo.gria` | O Xodó interpreta o fonte em uma execução nova, sem gerar bytecode. |
| `proseie` | O Xodó interpreta trechos numa sessão que guarda variáveis e funções entre comandos. |
| `compile arquivo.gria` / `rode arquivo.griac` | O Paranauê gera bytecode versionado; a máquina virtual roda o artefato sem o fonte. Não é um executável nativo. |
| [Caranga Web](caranga.md) | No navegador, edita fontes e roda pelo interpretador ou pela máquina virtual, sem gravar `.griac`. |

Os dois motores cobrem a [gramática atual](gramatica.md): texto, números, booleanos, variáveis, decisões, laços e funções (inclusive recursão). Os dois limitam texto e profundidade das chamadas. O orçamento de instruções conta passos do interpretador de um lado e ordens do bytecode do outro, então programas compridos podem bater no limite em pontos diferentes.

## Roda direto no Xodó

```sh
dotnet run --project moio/G-Ria.Corre -- rode prosa.gria
```

Sai `Ô, sô!`. Se quiser mais rabiscos sem criar arquivo, rode os exemplos do próprio repositório:

```sh
dotnet run --project moio/G-Ria.Corre -- rode funfa/G-Ria.Paranauê.Funfa/ola-do-manual.gria
dotnet run --project moio/G-Ria.Corre -- rode funfa/G-Ria.Paranauê.Funfa/functions.gria
```

A saída do programa vai pra saída padrão. Se der ruim, os diagnósticos vão pra saída de erro com código e posição (linha:coluna), e o Corre termina com código diferente de zero.

`Desembucha("Qual seu nome?")` imprime a pergunta na saída padrão antes de ler uma linha da entrada padrão. Vale pra `rode` com fonte ou `.griac` e também pra `proseie`. Se a entrada acabar, a resposta é um `Mimimi` vazio.

Pra ler um número em vez de texto, use `Pingado idade = viraPingado(Desembucha("Idade?"));`. Se a resposta não for um inteiro, `viraPingado` lança uma exceção.

## Proseia sem arquivo

Pra prosear sem arquivo:

```sh
dotnet run --project moio/G-Ria.Corre -- proseie
```

```text
prosa> Mimimi texto = "Olár, mundiça!";
prosa> Blá(
...> texto);
Olár, mundiça!
prosa> :sair
```

A prosa guarda as variáveis e funções até você sair, sem rodar de novo os comandos anteriores. Se um comando falhar, as mudanças dele não ficam guardadas. Se uma instrução ficou pela metade, continue na próxima linha; as aspas de cada texto precisam abrir e fechar na mesma linha. Digite `:sair` ou encerre a entrada pra fechar a prosa. Se houve erro, o Corre sinaliza a falha no código de saída mesmo que a prosa tenha continuado.

Ao fechar um bloco de `sepá` sem `dalinha`, a prosa espera a próxima linha. Digite `dalinha` para continuar a condição, com ou sem comentários entre os blocos, ou pressione Enter numa linha em branco para rodar o `sepá` sozinho.

## Compila e roda na máquina virtual

```sh
dotnet run --project moio/G-Ria.Corre -- compile prosa.gria
dotnet run --project moio/G-Ria.Corre -- rode prosa.griac
```

O primeiro comando não imprime nada se der certo. Ele grava `prosa.griac` ao lado do fonte; pra escolher outro destino, passe o caminho `.griac` como segundo argumento de `compile`. O segundo comando escreve `Ô, sô!` sem ler `prosa.gria`: pode até mover o fonte antes de rodar.

Erros de fonte impedem a gravação. Outros erros, como dividir por zero, podem aparecer só na hora de rodar o bytecode. Tem mais detalhes no [manual do Paranauê](paranaue.md).
