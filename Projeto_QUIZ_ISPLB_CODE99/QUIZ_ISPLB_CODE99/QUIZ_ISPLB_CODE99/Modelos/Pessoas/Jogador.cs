using System;
using System.Collections.Generic;
using System.Text;

namespace QUIZ_ISPLB_CODE99.Modelos.Pessoas;

    public class Jogador : Pessoa
    {
        private int pontuacao;

        public int Pontuacao
        {
            get { return pontuacao; }
            private set { pontuacao = value; } // Propriedade para acessar a pontuação do jogador, com set privado para impedir alterações externas
    }

        public Jogador(string nome, int idade)
            : base(nome, idade) // base chama o construtor da classe base Pessoa para inicializar o nome e a idade
    {
            Pontuacao = 0;
        }

        public void AdicionarPontos(int pontos)
        {
            if (pontos < 0)
                throw new ArgumentException("Os pontos não podem ser negativos.");

            Pontuacao += pontos;
        }

        public override string Funcao()
        {
            return "Jogador participante no Quiz Lusíada de Conhecimento.";
        }

        public override string ToString()
        {
            return base.ToString() + $" | Pontuação: {Pontuacao}";
        }
    }
