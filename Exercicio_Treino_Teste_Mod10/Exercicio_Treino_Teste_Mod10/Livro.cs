using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class Livro
    {
        private readonly string codigoInterno;
        private readonly string titulo;
        private bool estado;
        private static int diasPermitidos = 7;  
        private const double multaDiaria = 0.50;
        private static int livrosEmprestados = 0;
        
        public bool Estado
        {
            get { return estado; }
        }

        public static int LivrosEmprestados
        {
            get { return livrosEmprestados; }
        }

        public Livro(string codigoInterno, string titulo)
        {
            this.codigoInterno = codigoInterno;
            this.titulo = titulo;
            estado = true;
        }

        public void RequesiarLivro()
        {
            if (estado)
            {
                estado = false;
                livrosEmprestados += 1;
                Console.WriteLine($"O livro ({titulo}) foi requesitado.");
            }

            else
            {
                Console.WriteLine("O livro está indisponivel para requesição.");
            }
        }

        public void DevolverLivro(int dias)
        {
            Console.WriteLine($"O livro ({titulo}) foi devolvido.");
         
            if (dias > diasPermitidos)
            {
                Console.WriteLine($"Entregou com {diasPermitidos - dias}. A sua multa é de {(diasPermitidos - dias) * multaDiaria} €.");
                estado = true;
            }

            else
            {
                Console.WriteLine("Entregou o livro sem nenhum dia de atraso e não pagou multa.");
            }
        }
    }
}
