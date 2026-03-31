using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsCapCode
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }
        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormCadastroUsuarios formCadastro = new FormCadastroUsuarios();
            formCadastro.ShowDialog();

        }
        private void fornecedoresToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormFornecedores formfornecedores = new FormFornecedores();
            formfornecedores.ShowDialog();
        }
        private void produtoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormProduto formProduto = new FormProduto();
            formProduto.ShowDialog();
        }
        private void estoqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormEstoque formEstoque = new FormEstoque();    
            formEstoque.ShowDialog();
        }
     
        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConsultaUsuario formConsulta = new FormConsultaUsuario();
            formConsulta.ShowDialog();
        }
        private void relatoriosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormRelatorios formRelatorios = new FormRelatorios();
            formRelatorios.ShowDialog();
        }

        private void qRCODESToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormQRcodes formQRcodes = new FormQRcodes();
            formQRcodes.ShowDialog();    
        }

        private void usuariosToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormConsultaUsuario formConsultaUsuario = new FormConsultaUsuario();
            formConsultaUsuario.ShowDialog();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormConsultaProduto formConsultaProduto = new FormConsultaProduto();
            formConsultaProduto.ShowDialog();
        }

        private void qRcodesToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormConsultaQRcodes formConsultaQRcodes = new FormConsultaQRcodes();
            formConsultaQRcodes.ShowDialog();
        }

        private void fornecedoresToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FormConsultaFornecedores formConsultaFornecedores = new FormConsultaFornecedores();
            formConsultaFornecedores.ShowDialog();
        }

        private void FormMenu_Load(object sender, EventArgs e)
        {

        }
    }
}
