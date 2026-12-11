using System;
using System.Windows.Forms;
using GestaoEquipamentos.Modelo;

namespace GestaoEquipamentos.Interface
{
    public partial class FormEquipamento : Form
    {
        // TODO Fase 1: criar o campo público EquipamentoCriado (do tipo Equipamento)
        public Equipamento EquipamentoCriado;

        // TODO Fase 1: criar o campo privado equipamentoEmEdicao (fica null no modo adicionar)
        private Equipamento equipamentoEmEdicao;
        // Construtor para ADICIONAR
        public FormEquipamento()
        {
            InitializeComponent();
            Text = "Adicionar equipamento";
        }

        public FormEquipamento(Equipamento equipamento)
        {
            InitializeComponent();
            Text = "Editar equipamento";
            equipamentoEmEdicao = equipamento;
        }
        // TODO Fase 1: criar um segundo construtor, para EDITAR, que recebe o equipamento selecionado,
        //              o guarda em equipamentoEmEdicao e preenche as caixas com os dados dele

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbTipo.SelectedItem == null || txtMarca.Text.Trim() == "" || txtModelo.Text.Trim() == "" || txtSala.Text.Trim() == "")
            {
                MessageBox.Show("Preencha todos os campos obrigatórios.");
                return;
            }

            else
            {
                string tipo = cmbTipo.SelectedItem.ToString();
                string marca = txtMarca.Text.Trim();
                string modelo = txtModelo.Text.Trim();
                string sala = txtSala.Text.Trim();
                int anoAquisicao = (int)nudAno.Value;
                decimal precoCompra = nudPreco.Value;

                if (equipamentoEmEdicao == null)
                {
                    // Modo Criar
                    EquipamentoCriado = new Equipamento(tipo, marca, modelo, sala, anoAquisicao, precoCompra);
                }

                else
                {
                    // Modo Editar
                    equipamentoEmEdicao.marca = marca;
                    equipamentoEmEdicao.modelo = modelo;
                    equipamentoEmEdicao.sala = sala;
                    equipamentoEmEdicao.anoAquisicao = anoAquisicao;
                    equipamentoEmEdicao.precoCompra = precoCompra;
                }

                DialogResult = DialogResult.OK;
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void cmbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            // TODO Fase 6: ativar só o grupo do tipo escolhido (grpComputador, grpImpressora, grpProjetor)
        }

        private void FormEquipamento_Load(object sender, EventArgs e)
        {

        }
    }
}
