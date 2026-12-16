namespace G_Ria.Caranga.Web.Playground;

public sealed record Exemplo(string Nome, string Resumo, string Arquivo, string Código);

public static class Exemplos
{
    public static IReadOnlyList<Exemplo> Todos { get; } =
    [
        new("Ô, mundo!", "A primeira prosa", "ola-mundo.gria", """
            // Puxe um caixote. A prosa começa aqui.
            Mimimi nome = "mundo";
            Blá("Ô, " + nome + "!");
            Blá("A Caranga tá rodando no navegador, sô.");
            """),
        new("Café com repetição", "Variáveis e tocaOBarco", "cafe.gria", """
            // Um cafezinho pra cada visita.
            Pingado visita = 1;
            tocaOBarco (visita <= 5) {
                Blá("Um cafezinho passado na hora!");
                visita = visita + 1;
            }
            Blá("Passa o bolo de fubá!");
            """),
        new("Pão de queijo na conta", "Laço com contaNoDedo, pulaEssa e bréca", "pao-de-queijo.gria", """
            contaNoDedo (fornada = 1; fornada <= 5; fornada = fornada + 1) {
                sepá (fornada == 2) {
                    Blá("Essa fornada queimou. Pula essa!");
                    pulaEssa;
                }
                Blá("Saiu uma fornada de pão de queijo!");
                sepá (fornada == 4) { bréca; }
            }
            Blá("Agora pode apagar o forno, sô.");
            """),
        new("É bão ou num é?", "Decisões e booleanos", "decisoes.gria", """
            Pingado temperatura = 32;
            Sérião temCafé = éVera;
            Sérião temCaféNaGarrafa = migué;
            sepá (temperatura > 30 grudado (temCafé tantoFaz temCaféNaGarrafa)) {
                Blá("Tá quente, mas café nóis aceita.");
            } dalinha {
                Blá("Põe a chaleira no fogo, sô.");
            }
            """),
        new("Fatorial da roça", "Funções e recursão", "fatorial.gria", """
            puxadinho fatorial(n) {
                sepá (n <= 1) { vaza 1; }
                vaza n * fatorial(n - 1);
            }
            sepá (fatorial(5) == 120) {
                Blá("Fatorial de 5 deu 120. Certinho, sô!");
            }
            """),
        new("Se der ruim, celoko!", "Tratamento de exceções", "excecao.gria", """
            puxadinho passarCafé(temPó) {
                sepá (nem temPó) {
                    celoko "Acabou o pó de café, sô!";
                }
                vaza "Café passado na hora!";
            }
            caiDentro {
                Blá(passarCafé(migué));
            } deuRuim (erro) {
                Blá("Deu ruim: " + erro);
            }
            """),
        new("Cadê meu Trocado?", "Decimais e divisão por zero", "trocado.gria", """
            Trocado café = 3.5;
            Blá(café * 2);

            caiDentro {
                Blá(café / 0);
            } deuRuim (BuracoNegro erro) {
                Blá(erro);
            }
            """),
        new("Uma Penca de quitutes", "Listas, índices e contaNoDedo", "penca.gria", """
            Penca quitutes = ["café", "bolo"];
            quitutes[1] = "bolo de fubá";
            botaMais(quitutes, "pão de queijo");
            contaNoDedo (i = 0; i < tentos(quitutes); i = i + 1) {
                Blá("Tem " + quitutes[i] + " na mesa, sô!");
            }
            """),
        new("Desembucha, sô!", "Leitura de teclado", "desembucha.gria", """
            Mimimi nome = Desembucha("Qual seu nome?");
            Blá("Ô, " + nome + "!");
            """),
        new("Vira número, sô!", "Converte texto em Pingado", "vira-pingado.gria", """
            caiDentro {
                Pingado idade = viraPingado(Desembucha("Idade?"));
                Blá("Idade anotada, sô!");
            } deuRuim (erro) {
                Blá(erro);
            }
            """),
        new("Um tropeço de propósito", "Encontre e corrija o erro", "tropeco.gria", """
            // Rode e clique no diagnóstico pra achar o tropeço.
            Mimimi nome = "Zé";
            Blá(apelido);
            """)
    ];
}
