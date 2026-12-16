# Gramática do primeiro rabisco

O Xodó já roda programas com texto, números, booleanos, listas, decisões, laços, funções e exceções. Use `Mimimi` pra declarar texto e `Blá` pra mandar uma linha pra saída.

```text
Mimimi texto = "Olár, mundiça!";
Blá(texto);
```

## O que já funfa

```ebnf
programa   = { função | instrução } ;
função     = "puxadinho" nome "(" [ nome { "," nome } ] ")" bloco ;
instrução  = tipo atribuição ";"
           | atribuição ";"
           | ( nome | chamada ) índice { índice } "=" expressão ";"
           | chamada ";"
           | "sepá" "(" expressão ")" bloco [ "dalinha" bloco ]
           | "tocaOBarco" "(" expressão ")" bloco
           | "contaNoDedo" "(" atribuição ";" expressão ";" atribuição ")" bloco
           | "bréca" ";"
           | "pulaEssa" ";"
           | "vaza" [ expressão ] ";"
           | "caiDentro" bloco "deuRuim" [ "(" [ "BuracoNegro" ] nome ")" ] bloco
           | "celoko" expressão ";" ;
tipo       = "Mimimi" | "Pingado" | "Trocado" | "Sérião" | "Penca" ;
atribuição = nome "=" expressão ;
bloco      = "{" { instrução } "}" ;
expressão  = conjunção { "tantoFaz" conjunção } ;
conjunção  = igualdade { "grudado" igualdade } ;
igualdade  = comparação { ( "==" | "!=" ) comparação } ;
comparação = soma [ ( "<" | "<=" | ">" | ">=" ) soma ] ;
soma       = produto { ( "+" | "-" ) produto } ;
produto    = unário { ( "*" | "/" ) unário } ;
unário     = ( "-" | "nem" ) unário | primário { índice } ;
primário   = texto | inteiro | decimal | "éVera" | "migué" | nome | chamada | "(" expressão ")" | lista ;
decimal    = inteiro "." inteiro ;
lista      = "[" [ expressão { "," expressão } ] "]" ;
índice     = "[" expressão "]" ;
chamada    = nome "(" [ expressão { "," expressão } ] ")" ;
```

- O fonte é UTF-8. Comentários começam com `//` e vão até o fim da linha. Textos ficam entre aspas duplas, numa só linha.
- Nomes começam por letra Unicode ou `_`; depois também valem dígitos decimais e marcas combinantes. Maiúsculas e acentos fazem diferença; grafias Unicode equivalentes em NFC têm o mesmo nome. O conteúdo do texto não é normalizado.
- Os diagnósticos usam linha e coluna a partir de 1. Os deslocamentos começam em 0, em unidades UTF-16 do texto decodificado, com fim exclusivo.
- `Pingado` é um inteiro de 64 bits com sinal. A divisão entre dois `Pingado` descarta a parte fracionária.
- `Trocado` é decimal, com 28 a 29 dígitos de precisão. Escreva `3.5`: a vírgula separa argumentos. Se pelo menos um lado da conta for `Trocado`, o outro pode ser `Pingado` e o resultado de `+`, `-`, `*` ou `/` é `Trocado`. Os dois tipos também podem ser comparados entre si. Uma declaração tipada continua exigindo o tipo declarado.
- O `+` também junta dois textos. Fora dos números, `==` e `!=` exigem operandos do mesmo tipo; as comparações de ordem são só pra números.
- `Sérião` é o tipo de `éVera` e `migué`. Condições e operadores lógicos pedem booleanos. `grudado` não avalia a direita se a esquerda der `migué`; `tantoFaz` não avalia a direita se a esquerda der `éVera`.
- `Penca` é uma lista mutável. Pode começar vazia (`[]`) ou juntar valores de tipos diferentes, até outras listas. O índice tem que ser um `Pingado`, de zero até um a menos que o tamanho. Fora dessa faixa, dá `GR310`; atribuir a um índice só troca um item que já existe.
- `tentos(lista)` devolve o número de itens como `Pingado`; `botaMais(lista, valor)` acrescenta no fim e não devolve valor. Atribuir ou passar uma lista pra função não tira cópia. Dois nomes pra mesma lista veem as mesmas alterações; `==` só dá `éVera` se for a mesma lista, não só os mesmos itens.
- Atribuir a um nome novo cria a variável no escopo atual. Ler antes de definir dá erro. Uma declaração explícita fixa o tipo e, dentro de um bloco, pode esconder um nome de fora. Uma atribuição sem declaração atualiza a variável visível; nomes criados no bloco não saem dele.
- `contaNoDedo` executa a primeira atribuição uma vez, testa a condição antes de cada volta e executa o passo depois do corpo. Nomes novos no cabeçalho não saem do laço. `bréca` sai só do laço mais próximo, sem executar o passo. `pulaEssa` pula o resto da volta do laço mais próximo: no `contaNoDedo` executa o passo e testa de novo; no `tocaOBarco` vai direto pro teste. Fora de um laço, os dois dão erro (`GR206` e `GR210`).
- `Blá(valor)` aceita `Mimimi` ou `Trocado`, escreve uma linha e não devolve valor. O decimal sai com ponto quando tem parte fracionária.
- `Desembucha(pergunta)` aceita um `Mimimi`, mostra a pergunta e devolve o texto digitado como `Mimimi`. Fim de entrada ou cancelamento da caixinha devolve texto vazio.
- `viraPingado(mimimi)` aceita um `Mimimi` com um inteiro decimal, com sinal opcional e espaços em volta, e devolve um `Pingado`. Texto vazio, frações ou valores fora do intervalo de 64 bits lançam uma exceção (`GR312`) que `caiDentro`/`deuRuim` pode capturar. Por exemplo, `viraPingado("abacate")` dá: `Ô loco, "abacate" não é número nem aqui nem na China, sô!`.
- Declare funções com `puxadinho` fora dos blocos. Dá pra chamar antes da declaração, inclusive em recursão. Passe um argumento pra cada parâmetro; os argumentos são avaliados da esquerda pra direita antes de entrar na função.
- Cada chamada tem seus próprios parâmetros e variáveis locais: não enxerga as variáveis locais de quem chamou. Nomes globais continuam visíveis, mas precisam ter recebido um valor pra poder ser lidos.
- `vaza` sai da função na hora, até de dentro de um laço. `vaza;` e chegar ao fim do corpo não dão valor; se a chamada estiver numa expressão, ela precisa devolver um valor. Uma chamada usada sozinha descarta o valor devolvido.
- `celoko expressão;` exige um `Mimimi` e lança uma exceção. Sem um `caiDentro` cercando, a execução para com `GR309`.
- `caiDentro { ... } deuRuim (erro) { ... }` (ou sem `(erro)`) captura `celoko` e erros de execução (como divisão por zero ou tipo errado), inclusive vindos de funções chamadas lá dentro. A variável de `deuRuim` recebe a mensagem como `Mimimi` e só existe nesse bloco. Limites de proteção do host (instruções, tamanho de texto, memória das listas e cancelamento) não são capturados.
- Dividir por zero lança `BuracoNegro` (`GR301`): “Dividiu por zero e abriu um buraco negro, sô!”. Use `deuRuim (BuracoNegro erro)` pra pegar só essa exceção. Outros erros passam direto.

```text
// A atribuição também pode apresentar a variável.
texto = "Raphael";
Blá("Olá, " + texto);
```

```text
Pingado soma = 0;
contaNoDedo (i = 1; i <= 4; i = i + 1) {
    soma = soma + i;
}
sepá (soma == 10 grudado nem migué) {
    Blá("Deu certinho!");
} dalinha {
    Blá("Uai, essa conta não bateu.");
}
```

Por padrão, o Xodó para depois de 100.000 instruções (cada teste de condição de um laço e cada chamada de função do usuário também contam) ou se um texto passar de 1.000.000 de unidades UTF-16. Os dois motores também param com `GR311` se esgotarem o orçamento de memória das listas (64 MiB por execução, ou 1 MiB na Caranga Web). A conta é aproximada e soma cada lista criada, cada espaço novo e cada texto guardado, mesmo que o texto seja compartilhado ou que a lista já tenha sido descartada. O host pode ajustar esses limites em `OpçõesDeExecução` e cancelar a execução pelo `Pasquale`. A pilha tem espaço pra até 32 chamadas de funções do usuário ao mesmo tempo.

Já dá pra [rodar arquivos, prosear e compilar com o Corre](corre.md) ou [mexer no rabisco pela Caranga Web](caranga.md).
