using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsForms_BancodeDados
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            alunosDataGridView.RowTemplate.Height = 28;
        }

        private void alunosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.alunosBindingSource.EndEdit();
                this.tableAdapterManager.UpdateAll(this.bancodedadosConjunto);
            }
            catch (NoNullAllowedException)
            {
                MessageBox.Show("Preencha o Nome antes de salvar.", "Atenção",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // TODO: esta linha de código carrega dados na tabela 'bancodedadosConjunto.Alunos'. Você pode movê-la ou removê-la conforme necessário.
            this.alunosTableAdapter.Fill(this.bancodedadosConjunto.Alunos);

        }

        private void bindingNavigatorAddNewItem_Click(object sender, EventArgs e)
        {
            try
            {
                alunosBindingSource.AddNew();
            }
            catch (NoNullAllowedException)
            {
                MessageBox.Show("Preencha o Nome do aluno atual antes de adicionar outro.",
                                "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void Buscar()
        {
            string texto = txtBusca.Text.Trim().Replace("'", "''");

            try
            {
                alunosBindingSource.Filter = (texto == "")
                    ? ""
                    : "Nome LIKE '%" + texto + "%' OR Curso LIKE '%" + texto + "%'";
            }
            catch (EvaluateException)
            {
                alunosBindingSource.Filter = "";
            }
        }


        private void txtBusca_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // evita o "plim" do Enter
                Buscar();
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            Buscar();
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            txtBusca.Text = "";
            Buscar();
        }
    }
}
