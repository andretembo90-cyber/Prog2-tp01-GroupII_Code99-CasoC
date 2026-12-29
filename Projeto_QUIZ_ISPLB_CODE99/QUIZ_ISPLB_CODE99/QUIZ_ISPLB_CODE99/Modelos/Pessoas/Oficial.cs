using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZ_ISPLB_CODE99.Modelos.Pessoas
{
    public class Oficial : Pessoa
    {
        private string codigoOficial = string.Empty; // Campo privado para armazenar o código do oficial
        

        public string Codificial // Propriedade para acessar o código do oficial
        {
            get { return codigoOficial; } // get permite obter ou ler o valor da propriedade
            set { codigoOficial = value; } // set permite alterar o valor apenas dentro da classe, ou seja, é privado para fora da classe
        }
        public Oficial(
            string nome,
            int idade,
            string codigoOficial)
            : base(nome, idade)
        {
            if (string.IsNullOrWhiteSpace(codigoOficial)) // verifica se o código do oficial é nulo, vazio ou contém apenas espaços em branco
                throw new ArgumentException("O código do oficial é obrigatório."); // lança uma exceção caso o código do oficial seja inválido)
            codigoOficial = codigoOficial.Trim(); // Trim remove espaços em branco no início e no final da string
        }

        //Override é usado para sobrescrever um método virtual da classe base. Isso permite que a classe derivada forneça uma implementação específica para o método, substituindo o comportamento definido na classe base.
        public override string Funcao() // Sobrescreve o método Funcao da classe base Pessoa
        {
            return "Oficial responsavel por dirigir o QUIZ ISPLB CODE99"; // Retorna a função do oficial
        }
        public override string ToString() // Sobrescreve o método ToString para fornecer uma representação em string do oficial
        {
            return $"{base.ToString()}, Código do Oficial: {codigoOficial}"; // Retorna uma string formatada com o nome, idade e código do oficial
        }
    }
}
