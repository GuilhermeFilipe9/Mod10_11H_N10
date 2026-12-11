using System;
using System.Collections.Generic;
using System.Text;

namespace Exercicio_Treino_Teste_Mod10
{
    public class GestaoEstacionamento // Parque Estacionamento
    {
        // Atributos
        private int limiteLugares;
        private int lugaresOcupados;
        private double precoHora;
        private string? matricula;
        private DateTime dataEntrada;

        // Construtor
        public GestaoEstacionamento(int limiteLugares, double precoHora)
        {
            this.limiteLugares = limiteLugares;
            this.precoHora = precoHora;
            lugaresOcupados = 0;
        }

        // Métodos
        public void CarroEntrada(string matricula)
        {
            if (lugaresOcupados < limiteLugares)
            {
                this.matricula = matricula;
                dataEntrada = DateTime.Now;
                lugaresOcupados += 1;
                Console.WriteLine("Carro entrou no estacionamento.");
            }
            else
            {
                Console.WriteLine("Estacionamento cheio. Não é possível entrar.");
            }
        }

        public void CarroSaida()
        {
            int tempoUtilizado = (int)(DateTime.Now - dataEntrada).TotalHours;
            double valorAPagar = tempoUtilizado * precoHora;
            Console.WriteLine($"Tempo utilizado: {tempoUtilizado} horas");
            Console.WriteLine($"Valor a pagar: {valorAPagar:F2} euros");
        }

        public void GestaoEstacionamento2()
        {
            Console.WriteLine($"Lugares disponíveis: {limiteLugares - lugaresOcupados}");
            Console.WriteLine($"Preço por hora: {precoHora:F2} euros");
        }
    }
}
