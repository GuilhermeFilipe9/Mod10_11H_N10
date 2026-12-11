using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class Termostato
    {
        private string estado;
        private int temperaturaAtual;
        private int temperaturaDesejada;

        public Termostato(string estado, int temperaturaAtual, int temperaturaDesejada)
        {
            this.estado = estado;
            this.temperaturaAtual = temperaturaAtual;
            this.temperaturaDesejada = temperaturaDesejada;
        }

        public void AlterarTemperatura()
        {
            if (estado == "Ligado")
            {
                if (temperaturaAtual < temperaturaDesejada)
                {
                    Console.WriteLine("Aquecendo a temperatura.");
                    temperaturaAtual += (temperaturaDesejada - temperaturaAtual);
                }

                else if (temperaturaAtual > temperaturaDesejada)
                {
                    Console.WriteLine("Modo de espera ativado.");
                }
            }

            else
            {
                Console.WriteLine("Não pode alterar a temperatura ou ativar o aquecimento.");
            }
        }
    }
}
