namespace Estoque
{
    public partial class Form1 : Form
    {
        string[,] matriz = new string[100, 4];
        int linhas = 0;
        int linhaSelecionada = -1;

        string[,] alunos = new string[2, 2];

        public Form1()
        {
            InitializeComponent();

            alunos[0, 0] = "Gabrieli Vitória de paula da Silva";
            alunos[0, 1] = "12";
            alunos[1, 0] = "Lucca Rizzo dos Santos";
            alunos[1, 1] = "20";

        }


        private void dgvEstoque_CellClick(object sender, DataGridViewCellEventArgs e)

        {
            if (e.RowIndex >= 0)
            {
                linhaSelecionada = e.RowIndex;

                txtNome.Text = dgvEstoque.Rows[linhaSelecionada].Cells[1].Value?.ToString();
                txtSetor.Text = dgvEstoque.Rows[linhaSelecionada].Cells[3].Value?.ToString();

                if (dgvEstoque.Rows[linhaSelecionada].Cells[2].Value != null)
                    numQuantidade.Value = Convert.ToDecimal(dgvEstoque.Rows[linhaSelecionada].Cells[2].Value);
            }
        }

        private void btExcluir_Click(object sender, EventArgs e)
        {
            if (linhaSelecionada >= 0)
            {
                dgvEstoque.Rows.RemoveAt(linhaSelecionada);

                for (int i = linhaSelecionada; i < linhas - 1; i++)
                {
                    for (int j = 0; j < 4; j++)
                    {
                        matriz[i, j] = matriz[i + 1, j];
                    }
                }

                linhas--;
                linhaSelecionada = -1;
            }
        }


        void LimparCampos()
        {
            txtNome.Clear();
            txtSetor.Clear();
            numQuantidade.Value = 0;
        }


        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            MessageBox.Show(
                $"Trabalho de {alunos[0, 0]}, nº {alunos[0, 1]} e {alunos[1, 0]}, nº {alunos[1, 1]}"
            );
        }

        private void btSalvar_Click(object sender, EventArgs e)
        {
            matriz[linhas, 0] = (linhas + 1).ToString();
            matriz[linhas, 1] = txtNome.Text;
            matriz[linhas, 2] = numQuantidade.Value.ToString();
            matriz[linhas, 3] = txtSetor.Text;

            dgvEstoque.Rows.Add(
                matriz[linhas, 0],
                matriz[linhas, 1],
                matriz[linhas, 2],
                matriz[linhas, 3]
            );

            linhas++;

            LimparCampos();
        }



        private void btLimpar_Click(object sender, EventArgs e)
        {
            dgvEstoque.Rows.Clear();

            for (int i = 0; i < linhas; i++)
            {
                for (int j = 0; j < 4; j++)
                {
                    matriz[i, j] = null;
                }
            }
        }
    }
}
