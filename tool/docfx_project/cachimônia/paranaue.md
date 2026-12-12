# Paranauê: do rabisco ao `.griac`

O Paranauê compila texto, expressões, variáveis, `se`/`senão`, `enquanto`,
`percorre`, `pare` e a saída `Blá` (ou `escreva`). Ele pega o programa já
resolvido pelo Xodó: se houver diagnóstico de fonte, não entrega artefato.
Funções do usuário e `devolve` ficam pro pacote 10.

A biblioteca oferece `Compilador.Compile(fonte)`; só com um `Artefato` no
resultado é que o chamador abre o destino e chama `Griac.Grave(artefato, destino)`.
`Griac.Leia(origem)` lê o mesmo formato. Nenhum dos dois fecha o stream do
chamador. Por enquanto é só pra compilar e inspecionar o bytecode: a máquina
virtual e a integração do `.griac` com o Corre vêm no pacote 9.

## Contrato binário, versão 1

Os valores de mais de um byte estão em little-endian, sem preenchimento.

1. Marca ASCII `GRIA` (4 bytes), seguida da versão (`uint16`, valor 1).
2. Número de compartimentos de variável (`int32` não negativo). São slots
   numerados a partir de zero, inicialmente indefinidos. A resolução do Xodó
   distingue nomes de escopos diferentes antes da geração; não há instrução
   pra entrar ou sair de bloco, nem frames de chamada nesta versão.
3. Número de constantes (`int32` não negativo) e seus valores, em ordem de
   índice a partir de zero. Cada valor tem uma etiqueta de 1 byte:
   `1` = Mimimi (`int32` não negativo contando unidades UTF-16, seguido das
   unidades `uint16`, sem BOM ou terminador);
   `2` = Pingado (`int64` com sinal);
   `3` = Bão (1 byte, `0` falso, `1` verdadeiro).
4. Número de instruções (`int32` positivo), seguido do código. Cada instrução
   tem 5 bytes: opcode (`uint8`) e operando (`int32`). Todo salto aponta pro
   índice absoluto da instrução, a partir de zero, não pra um deslocamento em
   bytes. O código termina com uma única instrução `Fim`, sem bytes depois.

| Opcode | Ordem | Efeito |
| --- | --- | --- |
| 0 | `Fim` | Encerra. |
| 1 | `Empilhe` | Empilha a constante no índice do operando. |
| 2 | `Carregue` | Empilha o conteúdo do slot no operando; slot indefinido é erro. |
| 3–6 | `Guarde`, `GuardeMimimi`, `GuardePingado`, `GuardeBão` | Consome o topo e grava no slot do operando. As três variantes tipadas exigem o tipo indicado. |
| 7 | `Blá` | Consome um Mimimi e escreve uma linha. |
| 8–11 | `Some`, `Subtraia`, `Multiplique`, `Divida` | Consomem direita, depois esquerda; empilham o resultado. Contas com Pingado têm verificação de estouro; a divisão é inteira e não aceita zero. `Some` também concatena dois Mimimis. |
| 12–13 | `InvertaSinal`, `Negue` | Substituem o topo pelo oposto de um Pingado (com verificação de estouro) ou pela negação de um Bão. |
| 14–19 | `Igual`, `Diferente`, `Menor`, `MenorOuIgual`, `Maior`, `MaiorOuIgual` | Consomem direita e esquerda, e empilham um Bão. Igualdade exige tipos iguais, comparando Mimimis ordinalmente; ordenação exige Pingados. |
| 20 | `Pule` | Vai pro destino. |
| 21 | `PuleSeFalso` | Consome um Bão; vai pro destino se falso. |
| 22–23 | `CurtoSeFalso`, `CurtoSeVerdadeiro` | Conferem Bão no topo. Se o salto for tomado, preservam o topo; se não, consomem o topo e seguem pra expressão da direita. |
| 24 | `ConfiraBão` | Exige Bão no topo, sem consumir. |

Ordens sem índice, slot ou destino usam operando zero. Não há conversão
implícita de tipos. A pilha começa vazia e cada expressão compilada deixa
um valor para a instrução que a usa. A leitura verifica a estrutura e os
operandos do artefato, mas não executa o programa nem valida o fluxo da pilha.
