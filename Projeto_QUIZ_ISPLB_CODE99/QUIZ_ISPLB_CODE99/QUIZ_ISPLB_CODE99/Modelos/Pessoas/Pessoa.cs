using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Text;

namespace QUIZ_ISPLB_CODE99.Modelos.Pessoas 
{
    public class Pessoa // Classe base que representa uma pessoa
    {
        private string nome = string.Empty;
        private int idade;
        public string Nome // Propriedade para acessar o nome da pessoa
        {

            get { return nome; } // get permite obter ou ler o valor da propriedade
            set { nome = value; } // set permite alterar o valor apenas dentro da classe, ou seja, é privado para fora da classe

        }
        public int Idade // Propriedade para acessar a idade da pessoa
        { 
        
        get { return idade; } // get permite obter ou ler o valor da propriedade
            set {  idade = value; } // set permite alterar o valor apenas dentro da classe, ou seja, é privado para fora da classe
        }
        public Pessoa ( string nome, int idade) // Construtor da classe Pessoa
        {

            if (string.IsNullOrWhiteSpace(nome)) // verifica se o nome é nulo, vazio ou contém apenas espaços em branco
                throw new ArgumentException("O nome é obrigatório."); // lança uma exceção caso o nome seja inválido

            if ( idade <0) // verifica se a idade é negativa
                throw new ArgumentException("A idade não pode ser negativa."); // lança uma exceção caso a idade seja inválida
        }

        public virtual string Funcao () // Método virtual que pode ser sobrescrito por classes derivadas
        {
            return " Pessoa participante na comepetição de QUIZ ISPLB CODE99"; // Retorna a função da pessoa
        }
        
        public override string ToString() // Sobrescreve o método ToString para fornecer uma representação em string da pessoa
        {
            return $"Nome: {Nome}, Idade: {Idade}"; // Retorna uma string formatada com o nome e idade da pessoa
        }

    }
}