using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;
using System.IO; // Para conseguir usar o ficheiro CSV

namespace GestaoAlunos
{
    public partial class Form1 : Form
    {
        List<Aluno> alunos = new List<Aluno>();
        string fichAlunos = "../../alunos.csv"; //"C:\\Users\\guilh\\Desktop\\PSI\\CSharp\\GestaoAlunos\\GestaoAlunos\\alunos.csv"

        public Form1()
        {
            InitializeComponent();
            AdicionarDadosAlunos();
            MostrarAlunos();
            lblDescricao.Text = MostrarDescricao();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }


        // Métodos
        public void MostrarAlunos()
        {
            lvAlunos.Items.Clear();

            foreach (Aluno aluno in alunos)
            {
                lvAlunos.Items.Add(CriarLinha(aluno));
            }
        }

        private ListViewItem CriarLinha(Aluno aluno)
        {
            ListViewItem linha = new ListViewItem(aluno.Nome); // nome
            linha.SubItems.Add(Aluno.Turma); // turma
            linha.SubItems.Add(aluno.Numero.ToString()); // numero
            linha.SubItems.Add(aluno.NotaMat.ToString()); // nota Mat
            linha.SubItems.Add(aluno.NotaPort.ToString()); // nota Portugues
            linha.SubItems.Add(aluno.NotaIng.ToString()); // nota Ingles
            linha.SubItems.Add(aluno.NotaAi.ToString()); // nota Ai
            linha.SubItems.Add(aluno.NotaFq.ToString()); // nota Fq
            linha.SubItems.Add(aluno.NotaPsi.ToString()); // nota Psi
            linha.SubItems.Add(aluno.NotaAc.ToString()); // nota Ac
            linha.SubItems.Add(aluno.NotaSo.ToString()); // nota So
            linha.SubItems.Add(aluno.NotaRc.ToString()); // nota Rc
            linha.SubItems.Add(aluno.NotaEdf.ToString()); // nota Edf
            linha.SubItems.Add(aluno.Media.ToString()); // media
            linha.SubItems.Add(EstadoMedia(aluno)); // estado da media
            return linha;
        }

        private Aluno AlunoSelecionado()
        {
            if (lvAlunos.SelectedIndices.Count == 0)
            {
                return null;
            }

            return alunos[lvAlunos.SelectedIndices[0]];
        }

        public string EstadoMedia(Aluno aluno)
        {
            if (aluno.Media > 9.5)
            {
                return "Media Positiva";
            }

            else
            {
                return "Media Negativa";
            }
        }
        
        private void AlunosMediaPositiva()
        {
            lvAlunos.Items.Clear();

            foreach (Aluno aluno in alunos)
            {
                if (aluno.Media >= 9.5)
                {
                    lvAlunos.Items.Add(CriarLinha(aluno));
                }
            }
        }

        private void AlunosMediaNegativa()
        {
            lvAlunos.Items.Clear();

            foreach (Aluno aluno in alunos)
            {
                if (aluno.Media < 9.5)
                {
                    lvAlunos.Items.Add(CriarLinha(aluno));
                }
            }
        }

        private void MostrarAlunoNome() // Pesquisar Aluno por Nome
        {

            if (txtBoxPesquisarNome.Text == "") // Verifico se a textBoc não está vazia
            {
                MessageBox.Show("Preencha o campo de pesquisa!");
                
            }

            else if(ListaNomes(txtBoxPesquisarNome.Text).Count == 0)
            {
                MessageBox.Show("Aluno não encontrado!");
            }

            else
            {
                string nome = txtBoxPesquisarNome.Text;

                lvAlunos.Items.Clear();
                foreach (Aluno aluno in ListaNomes(nome))
                {
                    lvAlunos.Items.Add(CriarLinha(aluno));
                }
            }
        }

        private List<Aluno> ListaNomes(string nome)
        {
            List<Aluno> alunosEncontrados = new List<Aluno>();

            foreach (Aluno aluno in alunos)
            {
                if (aluno.Nome.Contains(nome)) // aluno.Nome == nome
                {
                    alunosEncontrados.Add(aluno);
                }
            }

            return alunosEncontrados;
        }

        private string MostrarDescricao()
        {
            return $"Media Global da Turma: {MediaGlobal()} valores\nAluno com Maior Média: {MaiorMenorNotaMedia("M+")}\nAluno com Menor Média: {MaiorMenorNotaMedia("M-")}\nAlunos com Média Positica: {NumeroAlunosMedia("P")} ({PorcentagemMediaAlunos("P")} %)\nAlunos com Média Negativa: {NumeroAlunosMedia("N")} ({PorcentagemMediaAlunos("N")} %)"; // N => Negativa, P => Positiva
        }

        private double MediaGlobal()
        {
            double mediaGlobal = 0;

            foreach (Aluno aluno in alunos)
            {
                mediaGlobal += aluno.Media;
            }

            return Math.Round((mediaGlobal / alunos.Count), 1);
        }

        private int NumeroAlunosMedia(string _escolha)
        {
            int alunosMediaPositiva = 0;
            int alunosMediaNegativa = 0;

            foreach (Aluno aluno in alunos)
            {
                if (aluno.Media >= 9.5)
                {
                    alunosMediaPositiva += 1;
                }

                else
                {
                    alunosMediaNegativa += 1;
                }
            }

            if (_escolha == "P") //Numero de positivas
            {
                return alunosMediaPositiva;
            }

            else  // Numero de Negativas
            {
                return alunosMediaNegativa;
            }
        }

        private double PorcentagemMediaAlunos(string _escolha)
        {
            double porcentagemMediaPositiva = NumeroAlunosMedia("P") * 100 / alunos.Count;
            double porcentagemMediaNegativa = NumeroAlunosMedia("N") * 100 / alunos.Count;

            if (_escolha == "P")
            {
                return Math.Round(porcentagemMediaPositiva, 2);
            }

            else
            {
                return Math.Round(porcentagemMediaNegativa, 2);
            }
        }

        private string MaiorMenorNotaMedia(string _escolha)
        {
            if (_escolha == "M+")
            {
                double maiorNota = 0;
                string nome = "";

                foreach (Aluno aluno in alunos)
                {
                    if (aluno.Media > maiorNota)
                    {
                        maiorNota = aluno.Media;
                        nome = aluno.Nome;
                    }
                }

                return $"{maiorNota} valores ({nome})";
            }

            else
            {
                double menorNota = 20;
                string nome = "";

                foreach (Aluno aluno in alunos)
                {
                    if (aluno.Media < menorNota)
                    {
                        menorNota = aluno.Media; nome = aluno.Nome;
                    }
                }

                return $"{menorNota} valores ({nome})";
            }
        }

        private void AtualizarMedia()
        {
            foreach (Aluno aluno in alunos)
            {
                aluno.Media = Math.Round((aluno.NotaMat + aluno.NotaPort + aluno.NotaIng + aluno.NotaAi + aluno.NotaFq + aluno.NotaPsi + aluno.NotaAc + aluno.NotaSo + aluno.NotaRc + aluno.NotaEdf) / 10, 1);
            }
        }


        // Métodos para o ficheiro CSV
        private void AdicionarDadosAlunos()
        {
            string[] dadosAluno = File.ReadAllLines(fichAlunos); // Ler todas as linhas

            foreach (string dado in dadosAluno)
            {
                string[] dados = dado.Split(';');

                alunos.Add(new Aluno(dados[0], int.Parse(dados[1]), double.Parse(dados[2]), double.Parse(dados[3]), double.Parse(dados[4]), double.Parse(dados[5]), double.Parse(dados[6]), double.Parse(dados[7]), double.Parse(dados[8]), double.Parse(dados[9]), double.Parse(dados[10]), double.Parse(dados[11])));
            }
        }

        private void GuardarDadosAlunos()
        {
            File.WriteAllText(fichAlunos, string.Empty);
            List<string> alunosGuardar = new List<string>();

            foreach (Aluno aluno in alunos)
            {
                alunosGuardar.Add($"{aluno.Nome};{aluno.Numero};{aluno.NotaMat};{aluno.NotaPort};{aluno.NotaIng};{aluno.NotaAi};{aluno.NotaFq};{aluno.NotaPsi};{aluno.NotaAc};{aluno.NotaSo};{aluno.NotaRc};{aluno.NotaEdf}");
            }

            File.WriteAllLines(fichAlunos, alunosGuardar, Encoding.UTF8);
        }


        // Botoes
        private void lvAlunos_SelectedIndexChanged(object sender, EventArgs e)
        {

        }   

        private void btnRemoevr_Click(object sender, EventArgs e)
        {
            if (AlunoSelecionado() == null)
            {
                MessageBox.Show("Selecione um aluno para remover!");
            }

            else
            {
                alunos.Remove(AlunoSelecionado());
                GuardarDadosAlunos();
                MostrarAlunos();
                lblDescricao.Text = MostrarDescricao();
            }
        }

        private void button1_Click(object sender, EventArgs e) // Adicionar ()
        {
            AdicionarEditar form = new AdicionarEditar();
            form.ShowDialog();

            if (form.DialogResult == DialogResult.OK)
            {
                alunos.Add(form.alunoEmCriacao);
                GuardarDadosAlunos();
                MostrarAlunos();
                lblDescricao.Text = MostrarDescricao();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (AlunoSelecionado() == null)
            {
                MessageBox.Show("Selecione um aluno para editar!");
            }

            else
            {
                AdicionarEditar form = new AdicionarEditar(AlunoSelecionado());
                form.ShowDialog();

                if (form.DialogResult == DialogResult.OK)
                {
                    GuardarDadosAlunos();
                    AtualizarMedia();
                    MostrarAlunos();
                    lblDescricao.Text = MostrarDescricao();
                }
            }
        }

        private void btnMediaPositiva_Click(object sender, EventArgs e) // funciona
        {
            AlunosMediaPositiva();
        }

        private void btnTodosAlunos_Click(object sender, EventArgs e) // Fuciona
        {
            MostrarAlunos();
            lblDescricao.Text = MostrarDescricao();
        }

        private void btnMediaNegativa_Click(object sender, EventArgs e) // Funciona
        {
            AlunosMediaNegativa();
        }

        private void btnPesquisarNome_Click(object sender, EventArgs e)
        {
            MostrarAlunoNome();
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblDescricao_Click(object sender, EventArgs e)
        {

        }

        private void txtBoxPesquisarNome_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
