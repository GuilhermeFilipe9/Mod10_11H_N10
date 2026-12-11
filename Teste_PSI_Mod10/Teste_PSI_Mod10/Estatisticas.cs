using System;
using System.Collections.Generic;
using System.Text;

namespace Teste_PSI_Mod10
{
    internal class Estatisticas
    {
        public static double Media(int[] vetor)
        {
            int soma = 0;
            foreach (int valor in vetor) { soma += valor; }
            double media = soma / vetor.Length;
            return Math.Round(media, 2);
        }

        public static double Media(int num1, int num2)
        {
            double media = (num1 + num2) / 2;
            return Math.Round(media, 2);
        }
    }
}
