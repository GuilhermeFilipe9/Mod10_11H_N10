using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class CartaoPontos
    {
        private int pontos;
        private int desconto;

        public CartaoPontos()
        {
            pontos = 0;
            desconto = 20; // 20% de desconto
        }

        public void GanharPontos(double valorCompra)
        {
            pontos += (int)(valorCompra * 0.1); // Ganha 10% dos pontos com base no valor da compra
            Console.WriteLine();
        }

        public void TrocarPontos(int pontosNecessarios)
        {
            if (pontos >= pontosNecessarios)
            {
                pontos -= pontosNecessarios;
                Console.WriteLine($"Pontos trocados com sucesso, ganhou {desconto}% de desconto na próxima compra. Pontos restantes: {pontos}");

            }

            else
            {
                Console.WriteLine("Não há pontos suficientes para a troca.");
            }
        }

        public void ConsultarPontos()
        {
            Console.WriteLine($"Pontos disponíveis: {pontos}");
        }
    }
}
