using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestaoAlunos
{
    public class Aluno
    {
        // Atributos
        private string nome;
        private static string turma = "11ºH";
        private static int proximoNumero = 0;
        private readonly int numero;
        private double notaMat;
        private double notaPort;
        private double notaIng;
        private double notaAi;
        private double notaFq;
        private double notaPsi;
        private double notaAc;
        private double notaSo;
        private double notaRc;
        private double notaEdf;
        private double media;


        // Propriedades
        public string Nome
        {
            get { return nome; }
            set { nome = value; }
        }
        public static string Turma
        {
            get { return turma; }
        }
        public int Numero
        {
            get { return numero; }
        }
        public double NotaMat
        {
            get { return notaMat; }
            set { notaMat = value; }
        }
        public double NotaPort
        {
            get { return notaPort; }
            set { notaPort = value; }
        }
        public double NotaIng
        {
            get { return notaIng; }
            set { notaIng = value; }
        }
        public double NotaAi
        {
            get { return notaAi; }
            set { notaAi = value; }
        }
        public double NotaFq
        {
            get { return notaFq; }
            set { notaFq = value; }
        }
        public double NotaPsi
        {
            get { return notaPsi; }
            set { notaPsi = value; }
        }
        public double NotaAc
        {
            get { return notaAc; }
            set { notaAc = value; }
        }
        public double NotaSo
        {
            get { return notaSo; }
            set { notaSo = value; }
        }
        public double NotaRc
        {
            get { return notaRc; }
            set { notaRc = value; }
        }
        public double NotaEdf
        {
            get { return notaEdf; }
            set { notaEdf = value; }
        }
        public double Media
        {
            get { return media; }
            set { media = value; }
        }


        // Construtor da Classe
        public Aluno(string _nome, double _notaMat, double _notaPort, double _notaIng, double _notaAi, double _notaFq, double _notaPsi, double _notaAc, double _notaSo, double _notaRc, double _notaEdf)
        {
            nome = _nome;
            proximoNumero += 1;
            numero = proximoNumero;
            notaMat = _notaMat;
            notaPort = _notaPort;
            notaIng = _notaIng;
            notaAi = _notaAi;
            notaFq = _notaFq;
            notaPsi = _notaPsi;
            notaAc = _notaAc;
            notaSo = _notaSo;
            notaRc = _notaRc;
            notaEdf = _notaEdf;
            media = Math.Round((notaMat + notaPort + notaIng + notaAi + notaFq + notaPsi + notaAc + notaSo + notaRc + notaEdf) / 10, 1);
        }

        // Construtor da Classe para o ficheiro CSV (alunos.csv)
        public Aluno(string _nome, int _num, double _notaMat, double _notaPort, double _notaIng, double _notaAi, double _notaFq, double _notaPsi, double _notaAc, double _notaSo, double _notaRc, double _notaEdf) // Para o ficheiro CSV
        {
            nome = _nome;
            proximoNumero = _num;
            numero = _num;
            notaMat = _notaMat;
            notaPort = _notaPort;
            notaIng = _notaIng;
            notaAi = _notaAi;
            notaFq = _notaFq;
            notaPsi = _notaPsi;
            notaAc = _notaAc;
            notaSo = _notaSo;
            notaRc = _notaRc;
            notaEdf = _notaEdf;
            media = Math.Round((notaMat + notaPort + notaIng + notaAi + notaFq + notaPsi + notaAc + notaSo + notaRc + notaEdf) / 10, 1);
        }
    }
}
