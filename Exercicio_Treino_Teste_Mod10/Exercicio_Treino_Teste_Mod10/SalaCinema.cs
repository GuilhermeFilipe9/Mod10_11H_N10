using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class SalaCinema
    {
        private float valorBilhete;
        private int lugaresMax;
        private int lugaresOcupados;

        public SalaCinema(float valorBilhete, int lugaresMax)
        {
            this.valorBilhete = valorBilhete;
            this.lugaresMax = lugaresMax;
            lugaresOcupados = 0;
        }

        public void ComprarBilhete(int pessoas, float valorPago)
        {
            if (lugaresOcupados <= lugaresMax && pessoas <= lugaresMax - lugaresOcupados)
            {
                if (valorPago >= valorBilhete * pessoas)
                {
                    lugaresOcupados += pessoas;
                    Console.WriteLine($"Troco {valorPago - (valorBilhete * pessoas)}");
                    Console.WriteLine("Compra realizada com sucesso.");
                }

                else
                {
                    Console.WriteLine("Valor insuficiente para a compra dos bilhetes.");
                }

            }

            else
            {
                Console.WriteLine("Não há lugares disponíveis para a quantidade de pessoas informada.");
            }
        }

        public void MostrarLugaresDisponiveis()
        {
            Console.WriteLine($"Lugares disponíveis: {lugaresMax - lugaresOcupados}");
            Console.WriteLine($"Lugares ocupados: {lugaresOcupados}");
        }
    }
}
