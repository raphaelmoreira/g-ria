# Paranauê: do rabisco ao `.griac`

O Paranauê compila texto, expressões, variáveis, `sepá`/`dalinha`, `tocaOBarco`,
`contaNoDedo`, `bréca`, `pulaEssa`, a saída `Blá`, a entrada `Desembucha`, a conversão `viraPingado`, as funções do usuário (`puxadinho` e `vaza`)
e o tratamento de exceções (`caiDentro`, `deuRuim` e `celoko`). Ele pega o programa já resolvido pelo Xodó: se houver
diagnóstico de fonte, não entrega artefato.

A biblioteca oferece `Compilador.Compile(fonte)`; só com um `Artefato` no
resultado é que o Corre chama `Griac.GraveAtomicamente(artefato, caminho)`.
Pra gravar num stream do chamador, use `Griac.Grave(artefato, destino)`.
`Griac.Leia(origem)` lê o mesmo formato e `Máquina.Rode(artefato)` roda o
bytecode. Nem a gravação nem a leitura fecham o stream do chamador. No Corre,
é só chamar `compile arquivo.gria` e depois `rode arquivo.griac`; pra rodar
o artefato, nem precisa mais do fonte. Veja o [passo a passo no Corre](corre.md#compila-e-roda-na-máquina-virtual).
A [Caranga Web](caranga.md) compila e roda o bytecode em memória, sem gravar um arquivo.

Cada chamada ganha seus próprios slots de parâmetros e variáveis locais. Os
slots globais são compartilhados com o resto do programa. `vaza` sai da
função na hora, mesmo dentro de um laço. Se a chamada for uma instrução, o
retorno é descartado; se for usada numa expressão, precisa devolver valor
(`GR308`). Cabem até 32 chamadas ativas; a seguinte dá `GR307` no trecho da
chamada que não coube. Esse limite não muda o orçamento de instruções da
máquina: ele continua contando ordens do bytecode, inclusive `Fim`.

## Contrato binário, versão 3

Os valores de mais de um byte estão em little-endian, sem preenchimento. A
máquina ainda lê artefatos das versões 1 e 2. A versão 1 não tem funções nem mapa de
origens: nessa versão, pule os itens 4, 5 e 7 e comece na ordem zero. Regravar
um artefato da versão 1 preserva essa versão; compilar ou regravar um artefato
da versão 2 gera a versão 3.

1. Marca ASCII `GRIA` (4 bytes), seguida da versão (`uint16`, valor 3).
2. Número de compartimentos globais (`int32` não negativo). São slots
   numerados a partir de zero, inicialmente indefinidos. A resolução do Xodó
   distingue nomes de escopos diferentes antes da geração; não há instrução
   pra entrar ou sair de bloco.
3. Número de constantes (`int32` não negativo) e seus valores, em ordem de
   índice a partir de zero. Cada valor tem uma etiqueta de 1 byte:
   `1` = Mimimi (`int32` não negativo contando unidades UTF-16, seguido das
   unidades `uint16`, sem BOM ou terminador);
   `2` = Pingado (`int64` com sinal);
   `3` = Sérião (1 byte, `0` = `migué`, `1` = `éVera`);
   `4` = Trocado (quatro `int32`: partes baixa, média e alta da magnitude,
   seguidas dos bits de escala e sinal no formato `decimal` do .NET).
4. Índice da primeira ordem do programa principal, seguido do número de
   funções e da tabela de funções. Cada entrada tem o índice da primeira
   ordem da função, a aridade e o número de slots locais (todos `int32`
   não negativos). Os parâmetros ocupam os primeiros slots, na ordem da
   declaração. As funções começam na ordem zero, em trechos consecutivos
   terminados por `VazaSemValor`; depois vem o programa principal.
5. Número de nomes (`int32` não negativo) e tabela de grafias para
   diagnósticos, codificadas como Mimimi sem etiqueta.
6. Número de instruções (`int32` positivo), seguido do código. Cada instrução
   tem 5 bytes: opcode (`uint8`) e operando (`int32`). Todo salto aponta pro
   índice absoluto da instrução, a partir de zero, não pra um deslocamento em
   bytes, e fica dentro do trecho em execução. O código termina em `Fim`.
7. Mapa de origens, com uma entrada por ordem: deslocamento, linha e coluna
   do início e do fim exclusivo do trecho no fonte, seguidos do índice da
   grafia (`int32` em todos os campos; `-1` indica que não há nome).
   Deslocamentos contam unidades UTF-16 a partir de zero; linhas e colunas
   começam em 1. Trecho todo zerado indica ordem sem posição no fonte.
   Não há bytes depois do mapa.

| Opcode | Ordem | Efeito |
| --- | --- | --- |
| 0 | `Fim` | Encerra. |
| 1 | `Empilhe` | Empilha a constante no índice do operando. |
| 2 | `Carregue` | Empilha o conteúdo do slot no operando; slot indefinido é erro. |
| 3–6 | `Guarde`, `GuardeMimimi`, `GuardePingado`, `GuardeSérião` | Consome o topo e grava no slot do operando. As três variantes tipadas exigem o tipo indicado. |
| 7 | `Blá` | Consome um Mimimi ou Trocado e escreve uma linha. |
| 8–11 | `Some`, `Subtraia`, `Multiplique`, `Divida` | Consomem direita, depois esquerda; empilham o resultado. O resultado é Trocado se algum operando for Trocado; entre Pingados, a divisão é inteira. Estouro dá erro; divisão por zero lança BuracoNegro (`GR301`). `Some` também concatena dois Mimimis. |
| 12–13 | `InvertaSinal`, `Nem` | Substituem o topo pelo oposto de um número ou pela negação de um Sérião. |
| 14–19 | `Igual`, `Diferente`, `Menor`, `MenorOuIgual`, `Maior`, `MaiorOuIgual` | Consomem direita e esquerda e empilham um Sérião. Pingado e Trocado podem ser comparados entre si. Fora dos números, só vale igualdade entre tipos iguais; Mimimis são comparados ordinalmente. |
| 20 | `Pule` | Vai pro destino. |
| 21 | `PuleSeFalso` | Consome um Sérião; vai pro destino se `migué`. |
| 22–23 | `Grudado`, `TantoFaz` | Conferem Sérião no topo. `Grudado` salta se for `migué`; `TantoFaz` salta se for `éVera`. Se o salto for tomado, preservam o topo; se não, consomem o topo e seguem pra expressão da direita. |
| 24 | `ConfiraSérião` | Exige Sérião no topo, sem consumir. |
| 25–29 | `CarregueLocal`, `GuardeLocal`, `GuardeMimimiLocal`, `GuardePingadoLocal`, `GuardeSériãoLocal` | Como as ordens 2–6, mas no quadro da chamada atual. |
| 30–31 | `Chame`, `ChameEDescarte` | O operando indexa a tabela de funções. Retiram os argumentos da pilha, preenchem os parâmetros e entram num quadro novo. A segunda ordem não empilha o retorno. |
| 32–33 | `Vaza`, `VazaSemValor` | Encerram o quadro e retomam o chamador. `Vaza` consome o valor de retorno; `VazaSemValor` sai sem valor. |
| 34–35 | `ArmeTratador`, `DesarmeTratador` | Armam um tratador de exceções apontando pro índice do operando e o removem ao sair normalmente do bloco `caiDentro`. |
| 36 | `Celoko` | Consome um Mimimi e lança exceção (`GR309`), capturável por `deuRuim`. |
| 37 | `Descarte` | Consome e descarta o valor do topo da pilha. |
| 38–39 | `GuardePenca`, `GuardePencaLocal` | Exigem uma Penca e gravam no slot global ou local dado pelo operando. |
| 40 | `MontePenca` | Consome tantos itens quanto diz o operando e empilha uma lista nova, na ordem em que os itens foram avaliados. Pencas não entram na tabela de constantes. |
| 41–42 | `LeiaItem`, `TroqueItem` | Leem ou trocam um item, usando um índice Pingado a partir de zero; índice fora da Penca dá `GR310`. Para a troca, o valor novo fica no topo, seguido do índice e da lista. |
| 43 | `Tentos` | Consome uma Penca. Com operando zero, empilha o comprimento como Pingado; com operando um, descarta o resultado. |
| 44 | `BotaMais` | Consome um valor e uma Penca, e põe o valor no fim da lista. |
| 45 | `Desembucha` | Consome um Mimimi com a pergunta e lê uma linha pelo host. Com operando zero, empilha a resposta como Mimimi; com operando um, descarta o resultado. |
| 46 | `ViraPingado` | Consome um Mimimi e converte o texto num Pingado. Com operando zero, empilha o resultado; com operando um, descarta o resultado. Texto inválido lança uma exceção (`GR312`) em ambos os casos. |
| 47–48 | `GuardeTrocado`, `GuardeTrocadoLocal` | Exigem um Trocado e gravam no slot global ou local dado pelo operando. |
| 49 | `ArmeTratadorBuracoNegro` | Como `ArmeTratador`, mas só pega BuracoNegro. |

Ordens sem operando próprio usam zero. A etiqueta Trocado e as ordens 47–49
só existem a partir da versão 3. A pilha começa vazia e cada expressão compilada deixa
um valor para a instrução que a usa. A leitura verifica a estrutura e os
operandos do artefato, mas não executa o programa nem valida o fluxo da pilha.
