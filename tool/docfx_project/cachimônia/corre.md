# Corre e proseie

Com o SDK do .NET 10 instalado, rode um arquivo `.gria` em UTF-8 a partir da raiz do repositório:

```sh
dotnet run --project moio/G-Ria.Corre -- rode funfa/G-Ria.Paranauê.Funfa/ola-do-manual.gria
dotnet run --project moio/G-Ria.Corre -- rode funfa/G-Ria.Paranauê.Funfa/functions.gria
```

A saída do programa vai pra saída padrão. Se der ruim, os diagnósticos vão pra saída de erro com código e posição (linha:coluna), e o Corre termina com código diferente de zero.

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

Ao fechar um bloco de `se` sem `senão`, a prosa espera a próxima linha. Digite `senão` para continuar a condição, com ou sem comentários entre os blocos, ou pressione Enter numa linha em branco para rodar o `se` sozinho.
