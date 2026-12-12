# Gramática do primeiro rabisco

O Xodó já roda programas de texto. Use `Mimimi` pra declarar uma variável e `Blá` pra mandar uma linha pra saída. O `escreva` do artigo faz a mesma coisa.

```text
Mimimi texto = "Olár, mundiça!";
Blá(texto);
```

## O que já funfa

```ebnf
programa  = { instrução } ;
instrução = "Mimimi" nome "=" expressão ";"
          | nome "=" expressão ";"
          | chamada ";" ;
expressão = primário { "+" primário } ;
primário  = texto | nome | chamada | "(" expressão ")" ;
chamada   = nome "(" [ expressão { "," expressão } ] ")" ;
```

- O fonte é UTF-8. Comentários começam com `//` e vão até o fim da linha. Textos ficam entre aspas duplas, numa só linha.
- Nomes começam por letra Unicode ou `_`; depois também valem dígitos decimais e marcas combinantes. Maiúsculas e acentos fazem diferença; grafias Unicode equivalentes em NFC têm o mesmo nome. O conteúdo do texto não é normalizado.
- Os diagnósticos usam linha e coluna a partir de 1. Os deslocamentos começam em 0, em unidades UTF-16 do texto decodificado, com fim exclusivo.
- Atribuir a um nome novo já cria a variável. Ler antes de atribuir dá erro. O `+` junta dois textos, sem conversão automática.
- As únicas chamadas disponíveis são `Blá(texto)` e seu apelido `escreva(texto)`: cada uma aceita um texto, escreve uma linha e não devolve valor. Por isso elas não podem ser usadas como valor de outra expressão.

```text
// A atribuição também pode apresentar a variável.
texto = "Raphael";
escreva("Olá, " + texto);
```

## Ainda é conversa pro próximo causo

Números (`Pingado`), booleanos (`Bão`), blocos, decisões, laços e funções do usuário fazem parte da proposta, mas ainda não rodam. O mesmo vale pro compilador e pra integração do motor com o painel da Caranga.

Já dá pra [rodar arquivos e prosear com o Corre](corre.md).
