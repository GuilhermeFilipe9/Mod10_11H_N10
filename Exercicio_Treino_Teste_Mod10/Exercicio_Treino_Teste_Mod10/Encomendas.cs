using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Exercicio_Treino_Teste_Mod10
{
    internal class Encomendas
    {
        private static int proximoCodigo = 1;
        private readonly int codigo;
        private double valorProdutos;
        private string estado;
        private const double taxaIva = 23;
        private static double valorPortesEnvio = 4.99;
        private double precoTotal;

        public static double ValorPortesEnvio
        {
            get { return valorPortesEnvio; }
            set { valorPortesEnvio = value; }
        }

        public Encomendas(double valorProdutos)
        {
            estado = "Pendente";
            codigo = proximoCodigo;
            proximoCodigo += 1;
            this.valorProdutos = valorProdutos;
            precoTotal = (valorProdutos * (taxaIva / 100)) + valorPortesEnvio;
        }
    }
}
