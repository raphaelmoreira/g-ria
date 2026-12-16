# Caranga Web: compila esse trem

Abra a [Caranga Web](https://raphaelmoreira.github.io/g-ria/) no navegador, sem instalar nada.
Para desenvolver localmente, rode na raiz do repositório com o SDK do .NET 10:

```sh
dotnet run --project moio/G-Ria.Caranga.Web
```

1. Cole no editor o [exemplo com `puxadinho`](corre.md#um-rabisco-pra-toda-viagem).
2. Selecione **Interpretador** e clique em **Dar partida**. A **Matraca** deve dizer `Ô, sô!`.
3. Selecione **Compilador + VM** e dê partida de novo. A mesma frase sai pela máquina virtual, sem gravar um arquivo.

No causo **Desembucha, sô!**, os dois motores abrem uma caixinha quando chegam a `Desembucha`. Digite seu nome e confirme pra ver a saudação na Matraca. Cancelar devolve um `Mimimi` vazio.

No causo **Vira número, sô!**, digite uma idade inteira pra ver `viraPingado` converter a resposta. Digite `abacate` pra ver o recado que `deuRuim` captura e mostra na Matraca.

No causo **Cadê meu Trocado?**, faça conta com decimal e veja `deuRuim (BuracoNegro erro)` pegar só divisão por zero.

Clique num diagnóstico na Matraca para selecionar o trecho correspondente no editor.
Pra gravar ou rodar um arquivo `.griac`, [use o Corre](corre.md#compila-e-roda-na-máquina-virtual).
