# Caranga Studio: compila esse trem

No Windows, com o SDK do .NET 10 instalado, abra a oficina a partir da raiz do repositório:

```sh
dotnet run --project moio/G-Ria.Caranga
```

1. Clique **Novo rabisco** e cole no **Cebolinha** o [exemplo com `puxadinho`](corre.md#um-rabisco-pra-toda-viagem).
2. Clique **Dá partida**. A **Matraca** deve dizer `Ô, sô!`. Esse botão roda o texto aberto pelo interpretador Xodó, sem gerar arquivo; **Puxa o freio** pede pra parar essa execução.
3. Clique **Compila esse trem**. Se o rabisco ainda não tem nome, a Caranga pede pra salvar: escolha `prosa.gria` na raiz do repositório. Se já tem nome, ela compila o texto que tá no editor, sem salvar alterações no fonte. O `.griac` sai na mesma pasta, com o mesmo nome-base, e o caminho aparece na Matraca.
4. No terminal, ainda na raiz, rode o artefato. A mesma frase sai de novo, agora pela máquina virtual:

   ```sh
   dotnet run --project moio/G-Ria.Corre -- rode prosa.griac
   ```

Quer ver a Caranga catar cavaco? Troque a última linha do exemplo por `Blá(semNome);`, sem precisar salvar, e compile de novo. A Matraca mostra `GR201` na linha 4, coluna 5. Clique no diagnóstico: o Cebolinha seleciona `semNome`. A compilação com erro não troca o `.griac` anterior; uma compilação bem-sucedida substitui o arquivo de uma vez, sem deixar um artefato pela metade.

O compilador é o mesmo Paranauê do Corre, com suporte a funções. **Compila esse trem** só gera bytecode; não roda o programa nem promete que ele não vai dar erro ao rodar. Pra executar o `.griac`, use o Corre. A Caranga não tem depurador nem abre `.griac` no editor.
