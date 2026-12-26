using System;

namespace QuizConhecimento.Pessoa;

public class Oficial : Pessoa
{
    private string codigoOficial = string.Empty;

    public string CodigoOficial
    {
        get { return codigoOficial; }
        private set { codigoOficial = value; }
    }

    public Oficial(
        string nome,
        int idade,
        string codigoOficial
    ) : base(nome, idade)
    {
        if (string.IsNullOrWhiteSpace(codigoOficial))
            throw new ArgumentException(
                "O código do oficial é obrigatório."
            );

        CodigoOficial = codigoOficial.Trim();
    }

    public override string Funcao()
    {
        return "Apresentador responsável por conduzir a partida.";
    }

    public override string ToString()
    {
        return base.ToString() +
               $" | Código do Oficial: {CodigoOficial}";
    }
}
