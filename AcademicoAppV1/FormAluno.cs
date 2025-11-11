using ReaLTaiizor.Controls;
using ReaLTaiizor.Forms;

//ImagenList esta na pasta imagens

namespace AcademicoAppV1
{
    public partial class FormAluno : MaterialForm
    {
        #region Variaveis
        string alunosFileName = "alunos.txt";
        bool isEditMod = false;
        int indexSelecionado = 0;
        #endregion

        #region Metodos
        public FormAluno()
        {
            InitializeComponent();
        }

        private void LimpaCampos()
        {
            isEditMod = false;
            foreach (var control in tabPageCadastro.Controls)
            {
                if (control is MaterialTextBoxEdit textBox)
                {
                    textBox.Clear();
                }
                if (control is MaterialMaskedTextBox maskedTextBox)
                {
                    maskedTextBox.Clear();
                }

            }
        }

        private void Salvar()
        {
            var line = $"{txtMatricula.Text};" +
                       $"{txtDataNascimento.Text};" +
                       $"{txtNome.Text};" +
                       $"{txtEndereco.Text};" +
                       $"{txtBairro.Text};" +
                       $"{txtCidade.Text};" +
                       $"{cboEstado.Text};" +
                       $"{txtSenha.Text};";
            if (!isEditMod)
            {
                using (StreamWriter sw = new StreamWriter(alunosFileName, true))
                {
                    sw.WriteLine(line);
                }
            }
            else
            {
                var fileLines = File.ReadAllLines(alunosFileName).ToList();
                fileLines[indexSelecionado] = line;
                File.WriteAllLines(alunosFileName, fileLines);
            }
        }

        private bool ValidaFormulario()
        {
            var erro = "";
            if (string.IsNullOrEmpty(txtMatricula.Text))
            {
                erro += "Matricula deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtNome.Text))
            {
                erro += "Nome deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtDataNascimento.Text))
            {
                erro += "Data de Nascimento deve ser informada!\n";
            }
            if (!DateTime.TryParse(txtDataNascimento.Text, out _))
            {
                erro += "Data de Nascimento inválida!\n";
            }
            if (string.IsNullOrEmpty(txtEndereco.Text))
            {
                erro += "Endereço deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtBairro.Text))
            {
                erro += "Bairro deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtCidade.Text))
            {
                erro += "Cidade deve ser informada!\n";
            }
            if (string.IsNullOrEmpty(txtSenha.Text))
            {
                erro += "Senha deve ser informada!\n";
            }
            if (!string.IsNullOrEmpty(erro))
            {
                MessageBox.Show(erro, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            else
            {
                return true;
            }
        }

        private void CarregaListView()
        {
            Cursor.Current = Cursors.WaitCursor;
            listViewsConsulta.Columns.Clear();
            listViewsConsulta.Items.Clear();
            listViewsConsulta.Columns.Add("Maricula");
            listViewsConsulta.Columns.Add("Data Nasc.");
            listViewsConsulta.Columns.Add("Nome");
            listViewsConsulta.Columns.Add("Endereço");
            listViewsConsulta.Columns.Add("Bairro");
            listViewsConsulta.Columns.Add("Cidade");
            listViewsConsulta.Columns.Add("Estado");
            listViewsConsulta.Columns.Add("Senha");
            var fileLines = File.ReadAllLines(alunosFileName);


            foreach (var line in fileLines)
            {
                var campos = line.Split(";");
                listViewsConsulta.Items.Add(new ListViewItem(campos));

            }
            listViewsConsulta.AutoResizeColumns(ColumnHeaderAutoResizeStyle.HeaderSize);
            Cursor.Current = Cursors.Default;
        }

        private void Editar()
        {
            if (listViewsConsulta.SelectedIndices.Count > 0)
            {
                isEditMod = true;
                indexSelecionado = listViewsConsulta.SelectedItems[0].Index;
                var item = listViewsConsulta.SelectedItems[0];
                txtMatricula.Text = item.SubItems[0].Text;
                txtDataNascimento.Text = item.SubItems[1].Text;
                txtNome.Text = item.SubItems[2].Text;
                txtEndereco.Text = item.SubItems[3].Text;
                txtBairro.Text = item.SubItems[4].Text;
                txtCidade.Text = item.SubItems[5].Text;
                cboEstado.Text = item.SubItems[6].Text;
                txtSenha.Text = item.SubItems[7].Text;
                TabControlCadastro.SelectedIndex = 0;
                txtMatricula.Focus();
            }
            else
            {
                MessageBox.Show("Selecione algum refistro!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Deletar()
        {
            if(listViewsConsulta.SelectedItems.Count > 0)
            {
                if(MessageBox.Show("Deseja realmente deletar?", "Pergunta", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    indexSelecionado = listViewsConsulta.SelectedItems[0].Index;
                    var fileLines = File.ReadAllLines(alunosFileName).ToList();
                    fileLines.RemoveAt(indexSelecionado);
                    File.WriteAllLines(alunosFileName, fileLines);
                }
            }
            else
            {
                MessageBox.Show("Selecione algum refistro!", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
        }
        #endregion

        #region Eventos
        private void btnNovo_Click(object sender, EventArgs e)
        {
            LimpaCampos();
            TabControlCadastro.SelectedIndex = 0;
            txtMatricula.Focus();

        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Informações não salvas serão pedidas!\n" + "Deseja realmente cancelar?", "Atenção", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                LimpaCampos();
                TabControlCadastro.SelectedIndex = 1;
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (ValidaFormulario())
            {
                Salvar();
                TabControlCadastro.SelectedIndex = 1;
            }
        }

        private void tabPageConsulta_Enter(object sender, EventArgs e)
        {
            CarregaListView();
        }
        private void btnEditar_Click(object sender, EventArgs e)
        {
            Editar();
        }

        private void listViewsConsulta_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Editar();
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            Deletar();
            CarregaListView();
        }
        #endregion





    }
}
