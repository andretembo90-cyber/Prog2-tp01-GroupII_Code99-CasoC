using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZ_ISPLB_CODE99.Modelos.Pessoas;
public static class DadosTeste
{
    public static List<Pessoa> CriarPessoas() // Método estático que cria uma lista de pessoas para teste
    {
        return new List<Pessoa>
        {
            new Membro("André Tembo", 22, 10, "Informática"),
            new Jogador("Adelino Sapalo", 21),
            new Oficial("Valdemar Cruz", 30, "OF001"),
            new Membro("Pascoal Ambrosio", 23, 15, "Informática"),
            new Jogador("Denizio Chiteculo", 20)
        };
    }
}
