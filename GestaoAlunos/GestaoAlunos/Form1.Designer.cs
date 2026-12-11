namespace GestaoAlunos
{
    partial class Form1
    {
        /// <summary>
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        /// <summary>
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.ListViewItem listViewItem1 = new System.Windows.Forms.ListViewItem("");
            this.lvAlunos = new System.Windows.Forms.ListView();
            this.colNome = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colTurma = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNum = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaMat = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaPort = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaIng = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaAI = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaFQ = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaPSi = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaAC = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaSO = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaRC = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaEDF = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNotaMedia = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colEstado = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.button1 = new System.Windows.Forms.Button();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnRemoevr = new System.Windows.Forms.Button();
            this.btnMediaPositiva = new System.Windows.Forms.Button();
            this.btnMediaNegativa = new System.Windows.Forms.Button();
            this.btnTodosAlunos = new System.Windows.Forms.Button();
            this.btnDesign = new System.Windows.Forms.Button();
            this.txtBoxPesquisarNome = new System.Windows.Forms.TextBox();
            this.btnPesquisarNome = new System.Windows.Forms.Button();
            this.lblPesquisar = new System.Windows.Forms.Label();
            this.btnSair = new System.Windows.Forms.Button();
            this.btnDescricao = new System.Windows.Forms.Button();
            this.lblDescricao = new System.Windows.Forms.Label();
            this.lblDescricao2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lvAlunos
            // 
            this.lvAlunos.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colNome,
            this.colTurma,
            this.colNum,
            this.colNotaMat,
            this.colNotaPort,
            this.colNotaIng,
            this.colNotaAI,
            this.colNotaFQ,
            this.colNotaPSi,
            this.colNotaAC,
            this.colNotaSO,
            this.colNotaRC,
            this.colNotaEDF,
            this.colNotaMedia,
            this.colEstado});
            this.lvAlunos.FullRowSelect = true;
            this.lvAlunos.GridLines = true;
            this.lvAlunos.HideSelection = false;
            this.lvAlunos.Items.AddRange(new System.Windows.Forms.ListViewItem[] {
            listViewItem1});
            this.lvAlunos.Location = new System.Drawing.Point(11, 91);
            this.lvAlunos.MultiSelect = false;
            this.lvAlunos.Name = "lvAlunos";
            this.lvAlunos.ShowGroups = false;
            this.lvAlunos.Size = new System.Drawing.Size(1442, 268);
            this.lvAlunos.TabIndex = 11;
            this.lvAlunos.UseCompatibleStateImageBehavior = false;
            this.lvAlunos.View = System.Windows.Forms.View.Details;
            this.lvAlunos.SelectedIndexChanged += new System.EventHandler(this.lvAlunos_SelectedIndexChanged);
            // 
            // colNome
            // 
            this.colNome.Text = "Nome";
            this.colNome.Width = 156;
            // 
            // colTurma
            // 
            this.colTurma.Text = "Turma";
            this.colTurma.Width = 95;
            // 
            // colNum
            // 
            this.colNum.Text = "Número";
            this.colNum.Width = 96;
            // 
            // colNotaMat
            // 
            this.colNotaMat.Text = "Nota Matemática";
            this.colNotaMat.Width = 192;
            // 
            // colNotaPort
            // 
            this.colNotaPort.Text = "Nota Português";
            this.colNotaPort.Width = 177;
            // 
            // colNotaIng
            // 
            this.colNotaIng.Text = "Nota Inglês";
            this.colNotaIng.Width = 128;
            // 
            // colNotaAI
            // 
            this.colNotaAI.Text = "Nota AI";
            this.colNotaAI.Width = 94;
            // 
            // colNotaFQ
            // 
            this.colNotaFQ.Text = "Nota FQ";
            this.colNotaFQ.Width = 96;
            // 
            // colNotaPSi
            // 
            this.colNotaPSi.Text = "Nota PSI";
            this.colNotaPSi.Width = 105;
            // 
            // colNotaAC
            // 
            this.colNotaAC.Text = "Nota AC";
            this.colNotaAC.Width = 103;
            // 
            // colNotaSO
            // 
            this.colNotaSO.Text = "Nota SO";
            this.colNotaSO.Width = 106;
            // 
            // colNotaRC
            // 
            this.colNotaRC.Text = "Nota RC";
            this.colNotaRC.Width = 98;
            // 
            // colNotaEDF
            // 
            this.colNotaEDF.Text = "Nota EDF";
            this.colNotaEDF.Width = 113;
            // 
            // colNotaMedia
            // 
            this.colNotaMedia.Text = "Media";
            this.colNotaMedia.Width = 77;
            // 
            // colEstado
            // 
            this.colEstado.Text = "Estado Media";
            this.colEstado.Width = 115;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(9, 368);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(172, 101);
            this.button1.TabIndex = 12;
            this.button1.Text = "Adicionar";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnEditar
            // 
            this.btnEditar.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnEditar.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEditar.Location = new System.Drawing.Point(200, 368);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(172, 101);
            this.btnEditar.TabIndex = 13;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = false;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnRemoevr
            // 
            this.btnRemoevr.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnRemoevr.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemoevr.Location = new System.Drawing.Point(392, 368);
            this.btnRemoevr.Name = "btnRemoevr";
            this.btnRemoevr.Size = new System.Drawing.Size(172, 101);
            this.btnRemoevr.TabIndex = 14;
            this.btnRemoevr.Text = "Remover";
            this.btnRemoevr.UseVisualStyleBackColor = false;
            this.btnRemoevr.Click += new System.EventHandler(this.btnRemoevr_Click);
            // 
            // btnMediaPositiva
            // 
            this.btnMediaPositiva.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnMediaPositiva.Location = new System.Drawing.Point(284, 488);
            this.btnMediaPositiva.Name = "btnMediaPositiva";
            this.btnMediaPositiva.Size = new System.Drawing.Size(172, 117);
            this.btnMediaPositiva.TabIndex = 15;
            this.btnMediaPositiva.Text = "Mostrar Alunos com Media Positiva";
            this.btnMediaPositiva.UseVisualStyleBackColor = false;
            this.btnMediaPositiva.Click += new System.EventHandler(this.btnMediaPositiva_Click);
            // 
            // btnMediaNegativa
            // 
            this.btnMediaNegativa.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnMediaNegativa.Location = new System.Drawing.Point(472, 488);
            this.btnMediaNegativa.Name = "btnMediaNegativa";
            this.btnMediaNegativa.Size = new System.Drawing.Size(172, 117);
            this.btnMediaNegativa.TabIndex = 16;
            this.btnMediaNegativa.Text = "Mostrar Alunos com Media Negativa";
            this.btnMediaNegativa.UseVisualStyleBackColor = false;
            this.btnMediaNegativa.Click += new System.EventHandler(this.btnMediaNegativa_Click);
            // 
            // btnTodosAlunos
            // 
            this.btnTodosAlunos.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnTodosAlunos.Location = new System.Drawing.Point(97, 488);
            this.btnTodosAlunos.Name = "btnTodosAlunos";
            this.btnTodosAlunos.Size = new System.Drawing.Size(172, 117);
            this.btnTodosAlunos.TabIndex = 17;
            this.btnTodosAlunos.Text = "Mostrar Todos os Alunos";
            this.btnTodosAlunos.UseVisualStyleBackColor = false;
            this.btnTodosAlunos.Click += new System.EventHandler(this.btnTodosAlunos_Click);
            // 
            // btnDesign
            // 
            this.btnDesign.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnDesign.Enabled = false;
            this.btnDesign.Location = new System.Drawing.Point(85, 474);
            this.btnDesign.Name = "btnDesign";
            this.btnDesign.Size = new System.Drawing.Size(575, 144);
            this.btnDesign.TabIndex = 18;
            this.btnDesign.UseVisualStyleBackColor = false;
            // 
            // txtBoxPesquisarNome
            // 
            this.txtBoxPesquisarNome.Location = new System.Drawing.Point(11, 41);
            this.txtBoxPesquisarNome.Name = "txtBoxPesquisarNome";
            this.txtBoxPesquisarNome.Size = new System.Drawing.Size(361, 31);
            this.txtBoxPesquisarNome.TabIndex = 19;
            this.txtBoxPesquisarNome.TextChanged += new System.EventHandler(this.txtBoxPesquisarNome_TextChanged);
            // 
            // btnPesquisarNome
            // 
            this.btnPesquisarNome.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnPesquisarNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPesquisarNome.Location = new System.Drawing.Point(392, 9);
            this.btnPesquisarNome.Name = "btnPesquisarNome";
            this.btnPesquisarNome.Size = new System.Drawing.Size(152, 66);
            this.btnPesquisarNome.TabIndex = 20;
            this.btnPesquisarNome.Text = "Pesquisar";
            this.btnPesquisarNome.UseVisualStyleBackColor = false;
            this.btnPesquisarNome.Click += new System.EventHandler(this.btnPesquisarNome_Click);
            // 
            // lblPesquisar
            // 
            this.lblPesquisar.AutoSize = true;
            this.lblPesquisar.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPesquisar.Location = new System.Drawing.Point(4, 9);
            this.lblPesquisar.Name = "lblPesquisar";
            this.lblPesquisar.Size = new System.Drawing.Size(352, 29);
            this.lblPesquisar.TabIndex = 21;
            this.lblPesquisar.Text = "Pesquisar Alunos pelo Nome";
            // 
            // btnSair
            // 
            this.btnSair.BackColor = System.Drawing.SystemColors.ButtonFace;
            this.btnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSair.Location = new System.Drawing.Point(580, 368);
            this.btnSair.Name = "btnSair";
            this.btnSair.Size = new System.Drawing.Size(172, 101);
            this.btnSair.TabIndex = 22;
            this.btnSair.Text = "Sair";
            this.btnSair.UseVisualStyleBackColor = false;
            this.btnSair.Click += new System.EventHandler(this.btnSair_Click);
            // 
            // btnDescricao
            // 
            this.btnDescricao.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btnDescricao.Enabled = false;
            this.btnDescricao.Location = new System.Drawing.Point(764, 368);
            this.btnDescricao.Name = "btnDescricao";
            this.btnDescricao.Size = new System.Drawing.Size(689, 250);
            this.btnDescricao.TabIndex = 23;
            this.btnDescricao.UseVisualStyleBackColor = false;
            // 
            // lblDescricao
            // 
            this.lblDescricao.AutoSize = true;
            this.lblDescricao.BackColor = System.Drawing.SystemColors.ControlLight;
            this.lblDescricao.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao.Location = new System.Drawing.Point(778, 440);
            this.lblDescricao.Name = "lblDescricao";
            this.lblDescricao.Size = new System.Drawing.Size(130, 29);
            this.lblDescricao.TabIndex = 24;
            this.lblDescricao.Text = "Descrição";
            this.lblDescricao.Click += new System.EventHandler(this.lblDescricao_Click);
            // 
            // lblDescricao2
            // 
            this.lblDescricao2.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.lblDescricao2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescricao2.Location = new System.Drawing.Point(764, 368);
            this.lblDescricao2.Name = "lblDescricao2";
            this.lblDescricao2.Size = new System.Drawing.Size(689, 62);
            this.lblDescricao2.TabIndex = 25;
            this.lblDescricao2.Text = "Descrição:";
            this.lblDescricao2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1469, 650);
            this.Controls.Add(this.btnPesquisarNome);
            this.Controls.Add(this.lblDescricao2);
            this.Controls.Add(this.lblDescricao);
            this.Controls.Add(this.btnDescricao);
            this.Controls.Add(this.btnSair);
            this.Controls.Add(this.txtBoxPesquisarNome);
            this.Controls.Add(this.btnTodosAlunos);
            this.Controls.Add(this.btnMediaNegativa);
            this.Controls.Add(this.btnMediaPositiva);
            this.Controls.Add(this.btnRemoevr);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lvAlunos);
            this.Controls.Add(this.btnDesign);
            this.Controls.Add(this.lblPesquisar);
            this.Name = "Form1";
            this.Text = "Gestão de Alunos";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView lvAlunos;
        private System.Windows.Forms.ColumnHeader colTurma;
        private System.Windows.Forms.ColumnHeader colNum;
        private System.Windows.Forms.ColumnHeader colNotaMat;
        private System.Windows.Forms.ColumnHeader colNotaPort;
        private System.Windows.Forms.ColumnHeader colNotaIng;
        private System.Windows.Forms.ColumnHeader colNotaMedia;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnRemoevr;
        private System.Windows.Forms.ColumnHeader colEstado;
        private System.Windows.Forms.Button btnMediaPositiva;
        private System.Windows.Forms.Button btnMediaNegativa;
        private System.Windows.Forms.Button btnTodosAlunos;
        private System.Windows.Forms.ColumnHeader colNome;
        private System.Windows.Forms.Button btnDesign;
        private System.Windows.Forms.TextBox txtBoxPesquisarNome;
        private System.Windows.Forms.Button btnPesquisarNome;
        private System.Windows.Forms.ColumnHeader colNotaAI;
        private System.Windows.Forms.ColumnHeader colNotaFQ;
        private System.Windows.Forms.ColumnHeader colNotaPSi;
        private System.Windows.Forms.ColumnHeader colNotaAC;
        private System.Windows.Forms.ColumnHeader colNotaSO;
        private System.Windows.Forms.ColumnHeader colNotaRC;
        private System.Windows.Forms.ColumnHeader colNotaEDF;
        private System.Windows.Forms.Label lblPesquisar;
        private System.Windows.Forms.Button btnSair;
        private System.Windows.Forms.Button btnDescricao;
        private System.Windows.Forms.Label lblDescricao;
        private System.Windows.Forms.Label lblDescricao2;
    }
}

