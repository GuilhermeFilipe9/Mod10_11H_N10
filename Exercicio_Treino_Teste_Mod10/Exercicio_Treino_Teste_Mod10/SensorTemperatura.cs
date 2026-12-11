using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class SensorTemperatura
    {
        private readonly string localizacaoFisica;
        private double temperaturaAtual;
        private int contadorGlobal = 0;

        public double TemperaturaAtual
        {
            get { return temperaturaAtual; }
            set { if (value > -50 && value < 150) { temperaturaAtual = value; } }
        }

        public SensorTemperatura(string localizacaoFisica, double temperaturaAtual)
        {
            this.localizacaoFisica = localizacaoFisica;
            this.temperaturaAtual = temperaturaAtual;
        }

        public void IncrementarContadorGlobal()
        {
            if (temperaturaAtual >= 40)
            {
                contadorGlobal += 1;
            }
        }

        public void MostrarContadorGlobal()
        {
            Console.WriteLine(contadorGlobal);
        }
    }
}
