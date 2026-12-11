using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GestaoAlunos
{
    public partial class AdicionarEditar : Form
    {
        public Aluno alunoEmCriacao;
        private Aluno alunoEmEdicao;

        public AdicionarEditar()
        {
            InitializeComponent();
            Text = "Criação Aluno";
            lblInformação.Text = "Criação de um novo aluno";
        }

        public AdicionarEditar(Aluno aluno)
        {
            InitializeComponent();
            Text = "Edição Aluno";
            lblInformação.Text = $"Edição do Aluno: {aluno.Nome}";
            txtBoxNome.Text = aluno.Nome;
            txtBoxNotaMat.Text = aluno.NotaMat.ToString();
            txtBoxNotaPort.Text = aluno.NotaPort.ToString();
            txtBoxNotaIng.Text = aluno.NotaIng.ToString();
            txtBoxNotaAi.Text = aluno.NotaAi.ToString();
            txtBoxNotaFq.Text = aluno.NotaFq.ToString();
            txtBoxNotaPsi.Text = aluno.NotaPsi.ToString();
            txtBoxNotaAc.Text = aluno.NotaAc.ToString();
            txtBoxNotaSo.Text = aluno.NotaSo.ToString();
            txtBoxNotaRc.Text = aluno.NotaRc.ToString();
            txtBoxNotaEdf.Text = aluno.NotaEdf.ToString();

            alunoEmEdicao = aluno;
        }
        private bool ConfirmarNota(double nota)
        {
            if (nota >= 0 && nota <= 20)
            {
                return true;
            }

            else
            {
                return false;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtBoxNome.Text == "" || txtBoxNotaMat.Text == "" || txtBoxNotaIng.Text == "" || txtBoxNotaPort.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!");
                return;
            }

            else
            {
                string nome     = txtBoxNome.Text;
                double notaMat  = Math.Round(double.Parse(txtBoxNotaMat.Text), 1);
                double notaIng  = Math.Round(double.Parse(txtBoxNotaIng.Text), 1);
                double notaPort = Math.Round(double.Parse(txtBoxNotaPort.Text), 1);
                double notaAi   = Math.Round(double.Parse(txtBoxNotaAi.Text), 1);
                double notaFq   = Math.Round(double.Parse(txtBoxNotaFq.Text), 1);
                double notaPsi  = Math.Round(double.Parse(txtBoxNotaPsi.Text), 1);
                double notaAc   = Math.Round(double.Parse(txtBoxNotaAc.Text), 1);
                double notaSo   = Math.Round(double.Parse(txtBoxNotaSo.Text), 1);
                double notaRc   = Math.Round(double.Parse(txtBoxNotaRc.Text), 1);
                double notaEdf  = Math.Round(double.Parse(txtBoxNotaEdf.Text), 1);

                if (ConfirmarNota(notaMat) && ConfirmarNota(notaIng) && ConfirmarNota(notaPort) && ConfirmarNota(notaAi) && ConfirmarNota(notaFq) && ConfirmarNota(notaPsi) && ConfirmarNota(notaAc) && ConfirmarNota(notaSo) && ConfirmarNota(notaRc) && ConfirmarNota(notaEdf))
                {
                    if (alunoEmEdicao == null) // Criação
                    {

                        alunoEmCriacao = new Aluno(nome, notaMat, notaIng, notaPort, notaAi, notaFq, notaPsi, notaAc, notaSo, notaRc, notaEdf);
                    }

                    else // Edição
                    {
                        alunoEmEdicao.Nome = nome;
                        alunoEmEdicao.NotaMat = notaMat;
                        alunoEmEdicao.NotaIng = notaIng;
                        alunoEmEdicao.NotaPort = notaPort;
                        alunoEmEdicao.NotaAi = notaAi;
                        alunoEmEdicao.NotaFq = notaFq;
                        alunoEmEdicao.NotaPsi = notaPsi;
                        alunoEmEdicao.NotaAc = notaAc;
                        alunoEmEdicao.NotaSo = notaSo;
                        alunoEmEdicao.NotaRc = notaRc;
                        alunoEmEdicao.NotaEdf = notaEdf;
                    }

                    DialogResult = DialogResult.OK;
                }

                else
                {
                    MessageBox.Show("Valor das Nota são de 0 a 20 valores!");
                }
            }
        }

    }
}
