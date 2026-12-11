using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class Automovel
    {
        private static int numeroChassi = 1;
        private string modelo;
        private string cor;
        private const int velocidadeMaxPermitida = 120;

        public int NumeroChassi
        {
            get { return numeroChassi; }
        }

        public string Modelo
        {
            get { return modelo; }
        }

        public string Cor
        {
            get { return cor; }
            set { cor = value; }
        }

        public Automovel(string modelo, string cor)
        {
            this.modelo = modelo;
            this.cor = cor;
            numeroChassi += 1;
        }

        public static void AutomoveisFrabricados()
        {
            Console.WriteLine($"Numero de automoveis fabricados: {numeroChassi}");
            Console.WriteLine($"Velocidade maxima permitida: {velocidadeMaxPermitida} km/h");
        }
    }
}
