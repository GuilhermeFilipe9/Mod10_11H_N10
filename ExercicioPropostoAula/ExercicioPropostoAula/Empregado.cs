using System;
using System.Collections.Generic;
using System.Text;

namespace ExercicioPropostoAula
{
    public class Empregado
    {
        private static string diretor;
        private string nome;
        private string numTelefone;
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public string NumTelefone
        {
            get { return numTelefone; }
            set { numTelefone = value; }
        }

        static Empregado()
        {
            diretor = "Diretor";
        }

        public Empregado() // Declarar o nome como sem nome e o telefone como sem telefone (Explicado pelo Stores)
        {
            nome = "Sem nome";
            numTelefone = "Sem telefone";
        }

        public Empregado(string _nome, string _numTelefone)
        {
            nome = _nome;
            numTelefone = _numTelefone;
        }

        public static string DevolverDiretor()
        {
            return diretor;
        }

        public static void MudarDiretor(string novoDiretor)
        {
            diretor = novoDiretor;
        }
    }
}
