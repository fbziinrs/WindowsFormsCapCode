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
            FormEstoque formEstoque = new FormEstoque();
            formEstoque.ShowDialog();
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
            FormConsulta formConsulta = new FormConsulta();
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

    
    }
}
