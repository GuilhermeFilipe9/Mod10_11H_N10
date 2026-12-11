using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class ContaPoupança
    {
        private string nome;
        private double valorPretendido;
        private double valorAtual;

        public ContaPoupança(string nome, double valorPretendido)
        {
            this.nome = nome;
            this.valorPretendido = valorPretendido;
            valorAtual = 0;
        }

        public void Depositar(double valor)
        {
            valorAtual += valor;
            Console.WriteLine("Valor depositado com sucesso.");
        }

        public void MostrarValorPretendido()
        {
            Console.WriteLine($"Valor pretendido: {valorAtual}");
            Console.WriteLine($"Ainda falta {valorPretendido - valorAtual}");
        }

        public void LevantarValor()
        {
            if (valorAtual >= valorPretendido)
            {
                Console.WriteLine($"Valor levantado com sucesso.");
                valorAtual -= valorPretendido;
            }

            else
            {
                Console.WriteLine("Não é possível levantar, pois ainda não alcançou o valor pretendido.");
            }
        }

        public void CancelarObjetivo()
        {
            valorAtual = 0;
        }
    }
}
