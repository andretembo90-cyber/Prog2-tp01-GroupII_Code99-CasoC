using System;

namespace QuizConhecimento.Pessoa;

public class Membro : Pessoa
{
    private int numero;
    private string turma = string.Empty;

    public int Numero
    {
        get { return numero; }
        private set { numero = value; }
    }

    public string Turma
    {
        get { return turma; }
        private set { turma = value; }
    }

    public Membro(
        string nome,
        int idade,
        int numero,
        string turma
    ) : base(nome, idade)
    {
        if (numero < 1 || numero > 99)
            throw new ArgumentException(
                "O número do membro deve estar entre 1 e 99."
            );

        if (string.IsNullOrWhiteSpace(turma))
            throw new ArgumentException("A turma é obrigatória.");

        Numero = numero;
        Turma = turma.Trim();
    }

    public override string Funcao()
    {
        return $"Concorrente da turma {Turma}, número {Numero}.";
    }

    public override string ToString()
    {
        return base.ToString() +
               $" | Número: {Numero} | Turma: {Turma}";
    }
}

