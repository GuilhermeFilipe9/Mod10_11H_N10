using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class MaquinaCafe
    {
        private int capacidadeMaxAgua;
        private int capacidadeDisponivel;
        private double valorTotal;

        public MaquinaCafe(int capacidadeMaxAgua)
        {
            this.capacidadeMaxAgua = capacidadeMaxAgua;
            capacidadeDisponivel = capacidadeMaxAgua;
            valorTotal = 0;
        }

        public void TirarCafe()
        {
            if (capacidadeDisponivel > 0)
            {
                capacidadeDisponivel -= 1;
                valorTotal += 0.5; // Valor ganho por cada café
                Console.WriteLine("Café tirado com sucesso.");
            }

            else
            {
                Console.WriteLine("Não há água suficiente para tirar café.");
            }
        }

        public void EncherAgua()
        {
            capacidadeDisponivel = capacidadeMaxAgua;
            Console.WriteLine("Agua abastecida.");
        }

        public void RecolherDinheiro()
        {
            Console.WriteLine($"Dinheiro recolhido. Total: {valorTotal}");
        }
    }
}
