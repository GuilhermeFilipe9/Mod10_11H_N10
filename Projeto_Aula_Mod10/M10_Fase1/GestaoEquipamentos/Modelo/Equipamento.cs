using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoEquipamentos.Modelo
{
    public class Equipamento
    {
        // Atributos/Campos
        public string tipo;
        public string marca;
        public string modelo;
        public string sala;
        public int anoAquisicao;
        public decimal precoCompra; // decimal => uso para valores precisos

        // ID
        private static int proximoId = 1;
        private readonly int id;

        public int Id
        {
            get { return id; }
        }

        public decimal PrecoCompra
        {
            get { return precoCompra; }
            set { if(value > 0) { precoCompra = value; } }
        }
        // Construtor da Classe
        public Equipamento(string _tipo, string _marca, string _modelo, string _sala, int _anoAquisicao, decimal _precoCompra)
        {
            tipo = _tipo;
            marca = _marca;
            modelo = _modelo;
            sala = _sala;   
            anoAquisicao = _anoAquisicao;
            precoCompra = _precoCompra;
            id = proximoId;
            proximoId += 1;
        }

        // Metodos
        public string ObterDescricao()
        {
            return $"Marca: {marca}\nModelo: {modelo}\nSala: {sala}\nAno de Aquisição: {anoAquisicao}\nPreço de Compra: {precoCompra}";
        }

        public int ObterId()
        {
            return id;
        }

        public decimal ObterPrecoCompra()
        {
            return precoCompra;
        }

        public bool AlterarPrecoCompra(decimal precoCompra)
        {
            if (precoCompra <= 0)
            {
                return false;
            }

            this.precoCompra = precoCompra;
            return true;
        }
    }
}
