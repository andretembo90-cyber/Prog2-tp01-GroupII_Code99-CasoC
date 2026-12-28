using System;

namespace QuizConhecimento.Pessoa;

public class Pessoa
{
    private string nome = string.Empty;
    private int idade;

    public string Nome
    {
        get { return nome; }
        private set { nome = value; }
    }

    public int Idade
    {
        get { return idade; }
        private set { idade = value; }
    }

    public Pessoa(string nome, int idade)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome é obrigatório.");

        if (idade < 0)
            throw new ArgumentException("A idade não pode ser negativa.");

        Nome = nome.Trim();
        Idade = idade;
    }

    public virtual string Funcao()
    {
        return "Pessoa participante na competição.";
    }

    public override string ToString()
    {
        return $"Nome: {Nome} | Idade: {Idade}";
    }
}


