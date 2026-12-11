using GestaoEquipamentos.Modelo; // (Reconhece a classe Equipamento e pode usar)
using System;
using System.Collections.Generic;
using System.Reflection.Metadata.Ecma335;
using System.Windows.Forms;

namespace GestaoEquipamentos.Interface
{
    public partial class FormPrincipal : Form
    {
        // TODO Fase 1: criar o campo List<Equipamento> equipamentos (já com new)
        List<Equipamento> equipamentos = new List<Equipamento> {new Equipamento("Computador", "HP", "PRODESK", "C09", 2021, 540.99m) };

        public FormPrincipal()
        {
            InitializeComponent();

            equipamentos.Add(new Equipamento("Computador", "HP", "PRODESK", "B12", 2020, 650.00m));
            // TODO Fase 1: no fim do construtor, chamar MostrarEquipamentos()
            MostrarEquipamentos();
            equipamentos[0].ObterId();
        }
   
        public void MostrarEquipamentos()
        {
            lvEquipamentos.Items.Clear();

            foreach (Equipamento equipamento in equipamentos)
            {
                lvEquipamentos.Items.Add(CriarLinha(equipamento));
            }

            AtualizarResumo();
        }

        private ListViewItem CriarLinha(Equipamento equipamento)
        {
            ListViewItem linha = new ListViewItem();
            linha.SubItems.Add(MostrarIdEquipamento(equipamento).ToString()); // ID ((equipamentos.IndexOf(equipamento)) + 1).ToString() && MostrarIdEquipamento(equipamento).ToString()
            linha.SubItems.Add(""); // Tipo
            linha.SubItems.Add(equipamento.marca);
            linha.SubItems.Add(equipamento.modelo);
            linha.SubItems.Add(""); // Nº de serie
            linha.SubItems.Add(equipamento.sala);
            linha.SubItems.Add(equipamento.anoAquisicao.ToString());
            linha.SubItems.Add(equipamento.ObterPrecoCompra().ToString());
            linha.SubItems.Add(""); // Estado
            linha.SubItems.Add(ValorAtual(equipamento.precoCompra, equipamento.anoAquisicao).ToString()); // Valor atual

            return linha;
        }

        private int MostrarIdEquipamento(Equipamento equipamento)
        {
            int indice = equipamentos.IndexOf(equipamento);
            return indice + 1;
        }
        
        private void AtualizarResumo() // Atualiza a quantidade de equipamentos
        {
            lblResumo.Text = $"Equipamentos na lista {equipamentos.Count}";
        }

        private decimal ValorAtual(decimal valor, int ano)
        {
            for (int i = 0; i < (2026 - ano); i++)
            {
                decimal valorDescontar = 0.2m * valor;
                valor -= valorDescontar;
            }

            return Math.Round(valor, 2);
        }
        
        private Equipamento EquipamentoSelecionado()
        {
            if (lvEquipamentos.SelectedIndices.Count == 0)
            {
                MessageBox.Show("Selecione um equipamento!");
                return null;
            }

            Equipamento equipamentoSelecionado = equipamentos[lvEquipamentos.SelectedIndices[0]];
            return equipamentoSelecionado;
        }

        // ---------- Botões ----------
        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            FormEquipamento form = new FormEquipamento();
            form.ShowDialog();

            if (form.DialogResult == DialogResult.OK)
            {
                equipamentos.Add(form.EquipamentoCriado);
                MostrarEquipamentos();
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            // TODO Fase 1: obter o equipamento selecionado (se não houver, mostrar uma mensagem),
            //              abrir new FormEquipamento(equipamento) e, se devolver OK,
            //              chamar MostrarEquipamentos()
        }

        private void btnRemover_Click(object sender, EventArgs e)
        {
            // TODO Fase 1: obter o equipamento selecionado (se não houver, mostrar uma mensagem),
            //              pedir confirmação, retirar da lista e pôr a variável a null
            Equipamento equipamentoRemover = EquipamentoSelecionado();
            if (equipamentoRemover == null)
            {
                return;
            }

            Confirmacao confirmar = new Confirmacao();
            confirmar.ShowDialog();

            if (confirmar.resultado == DialogResult.OK)
            {
                equipamentos.Remove(equipamentoRemover);
                MostrarEquipamentos();
            }
        }

        private void lvEquipamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO Fase 1: mostrar em txtDetalhes os dados do equipamento selecionado
            EquipamentoSelecionado();
        }

        // Duplo clique numa linha = Editar
        private void lvEquipamentos_DoubleClick(object sender, EventArgs e)
        {
            btnEditar_Click(sender, e);
        }

        private void btnAlterarResponsavel_Click(object sender, EventArgs e)
        {
            // TODO Fase 2: alterar o responsável de informática com Escola.AlterarResponsavel(...)
        }

        // ---------- Pesquisa e filtros ----------

        private void btnPesquisar_Click(object sender, EventArgs e)
        {
            // TODO Fase 5: mostrar só os equipamentos devolvidos por gestor.Pesquisar(txtPesquisa.Text)
        }

        private void btnMostrarTodos_Click(object sender, EventArgs e)
        {
            txtPesquisa.Text = "";
        }

        private void btnImpressorasCores_Click(object sender, EventArgs e)
        {
            // TODO Fase 7: mostrar só as impressoras a cores (gestor.ObterImpressorasACores())
        }

        private void btnPoucaRam_Click(object sender, EventArgs e)
        {
            // TODO Fase 7: mostrar só os computadores com 4 GB de RAM ou menos
            //              (gestor.ObterComputadoresComPoucaRam(4))
        }

        private void cmbFiltroEstado_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO Fase 8: mostrar só os equipamentos do estado escolhido (gestor.Pesquisar(estado))
        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void txtResponsavel_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
