# Rachar, alinhar e sacar a fita.
Já que o esquema da línguagem tá todo certo (<i>é nois</i>), a vibe que brotou na minha mente foi: <i>por onde começar, 
parça?</i> Na minha mente, o trem fluí de boas quando visualizo o esquema montado. Tipo... para criar um carro, primeiro 
mando ver na lataria, sacou? Mesmo que seja de papelão (não sem antes ter descido o barranco... em dia de chuva).

## Papo reto
Pode parecer brisado, e de fato é mesmo. Mais loko que o Batman, capaz de deixar [a galera dos padrões de projetos](https://balta.io/blog/clean-code) 
comendo o elástico da cueca. Na real, [martelinho de ouro](https://www.devmedia.com.br/introducao-a-refatoracao/21377) faz 
parte do corre, então deixemos isso pro _nóis do futuro_. Não vamos nos prender no fato de o pato ser macho ou fêmea: nóis 
tá na pista pelo zoião estalado, beleza? Portanto, nessa fita inicial, nossa [lataria](https://www.alura.com.br/artigos/o-que-e-uma-ide), 
a qual apelidei carinhosamente de `Caranga Studio`, será o ponto de partida, junto com alguns rabiscos do capeta de 
estruturas que vão nortear o caminho das predas.

## Compila a dor?
Pô, já que a tamo no grau, bora falar de [compiladores](https://pt.wikipedia.org/wiki/Compilador): onde se aninham, o que 
rangam e como copulam. Dá um confere no rolê maneiro do [Joel Pobar](https://learn.microsoft.com/pt-br/archive/msdn-magazine/2008/february/create-a-language-compiler-for-the-net-framework-using-csharp), que manda ver em vários tópicos, sendo o primeiro 
deles, seu propósito de existir. 

E nesse quesito, tô ligado que tamo na fita: nóis qué é botar a prova esse [.Net](https://dotnet.microsoft.com/pt-br/learn/dotnet/what-is-dotnet) 
interiorano, levando-o ao limite, fazendo-o rodar uma linguagem <b>HueBR</b> mermão!

## Sim, taxe!
Não, não vamos falar sobre pagá boleto. Esse esquema é a tal da sintaxe. Ela tem que ser enxuta e lisa feito bagre ensaboado.
O mano Joel apelidou de metassintaxe. É tipo c*gar num funil pra garantir que a b*sta entra na privada, manja? Apesar de 
existir por aí mais sintaxe do que mosquito no verão, o Joel joga a brisa de aderir ao "Good for Nothing EBNF (Extended Backus-Naur Form)",
que foi um boladão feito pelo seu John Backus, o cara que levou o Prêmio Turing e era o xerife do FORTRAN, saqualé?

Porém, parei de ler o artigo no "Good for Nothing" (bom pra nada). A vibe tá muito na pegada do que a gente quer aqui. 
Olha que propósito musical, poético, nos dando aquele tranco no espírito. 

Bom para nada

Check! Próximo!

## Tendi nada
Dizem que a ordem dos fatores não altera o produto, mas experimenta c*gar primeiro e baixar as calças depois. Dado este
ensinamento bucólico e pastoril, os primeiros lances que vamo botar pilha são:

- Declarações (tudo que vareia, que recebe, que da rolê, que da rima);
- Expressões (os cordão da cueca, os números da mega-sena, os malabares matemáticos);
- Identificadores (como a gente vai chamar cada pedaço do que a língua manda ver).

Sendo assim, façamos um minuto de silêncioso respeito para a definição "parcial" disso, nas diretrizes da EBNF:

```
<stmt>:= var <ident> = <expr> 
    | <ident> = <expr> 
    | for <ident> = <expr> to <expr> do <stmt> end 
    | read_int <ident> 
    | print <expr>
    | <stmt>;
    
<stmt><expr> := <string> 
    | <int> 
    | <arith_expr> 
    | <ident> <arith_expr> := <expr> <arith_op> <expr> <arith_op> := + 
    | - 
    | * 
    | / <ident> := <char> <ident_rest>* <ident_rest> := <char> 
    | <digit> <int> := <digit>+ <digit> := 0 
    | 1 
    | 2 
    | 3 
    | 4 
    | 5 
    | 6 
    | 7 
    | 8 
    | 9 <string> := " <string_elem>* " <string_elem> := <any char other than ">
```

Se você não se espantou com a sintaxe acima ou sentiu aquela familiaridade esquisita, é porque tu já viu isso na documentação
dos produtos da Microsoft, como por exemplo, o comando [`print` do Sql Server](https://learn.microsoft.com/pt-br/sql/t-sql/language-elements/print-transact-sql?view=sql-server-ver16#syntax).

```
1 PRINT msg_str 
2     | @local_variable 
3     | string_expr
```

Mesma coisa, certo? A definição acima descreve as seguintes possibilidades:

### Vai
Exibe o texto literalmente.

```
PRINT 'Orô?'
```

### Ou
Exibe o texto proveniente da vareiável, seja interna o externa (via parâmetro).

```
var @texto as varchar(3) = 'Orô?'
PRINT @texto
```

### Racha
Exibe o texto proveniente de outra expressão, que por sua vez, pode ser encadeada ao infinito e além com outra.

```
PRINT LEN('Orô?')
```

Loko, né? Tem muito mais de onde isso veio, como números negativos, maiores de 32 bits, etc..., mas para aqueles que brisaram
junto e por respeito também a nossa sanidade mental, vamos sintetizar o cerol em algo mais palatável, em `C#`:

```
var quantidadeLikes = 0; 

Console.WriteLine("De 0 a 10, quanto você entendeu disso tudo?");
quantidadeLikes = Console.ReadLine();

for(var i = 0; i <= quantidadeLikes; i++)
{ 
    Console.WriteLine("👍");
} 

Console.WriteLine($"Obrigado pelos '{quantidadeLikes}' likes, parça!");
```

Agora a bagaça tá tomando forma, mermão. Deu pra sacar? As declarações podem ser `1` ou `n`, e cada uma poderá conter
outras `1` ou `n` do mesmo tipo ou diferentes, e assim sucessivamente, até o fim da eternidade lógica de possibilidades
inimagináveis... <i>dentro de uma lampadazinha</i>.

Com isso, aprendemos que o foco em nossa primeira jornada será resolver esse vai e volta filosofal, focado no mais mundano
dos requisitos: <i>"Olar Mundice!"</i>.

## Que brisa é essa, mermão?
Se você chegou até aqui precisando dum Marlboro maço, vremeio, vamos simplificar focando numa sintaxe que nos permita,
em linguagem boçal, fazer o famigerado `Print(<alguma coisa>)`. Porém, considerando que não devemos nos desvincilhar de
nosso propósito, a sintaxe, declaração e objetivo condizente será:

```
Blá("Olar Mundice!");
```

Mas antes disso, vamos engatar as bobinas para dar a partida na nossa `Caranga Studio`!