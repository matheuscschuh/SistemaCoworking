using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCoworking
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
          
        }
        private void btnCadastrar_Click(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            if (string.IsNullOrWhiteSpace(txtNome.Text))
            {
                MessageBox.Show("Informe o nome da sala.");
                return;
            }

            if (!int.TryParse(txtCapacidade.Text, out int capacidade) || capacidade <= 0)
            {
                MessageBox.Show("Informe uma capacidade válida.");
                return;
            }

            try
            {
                Conexao conexao = new Conexao();

                using (var conn = conexao.Conectar())
                {
                    string sql = "INSERT INTO sala (nome, capacidade) VALUES (@nome, @capacidade)";

                    using (var cmd = new NpgsqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@nome", txtNome.Text.Trim());
                        cmd.Parameters.AddWithValue("@capacidade", capacidade);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sala cadastrada com sucesso!");

                txtNome.Clear();
                txtCapacidade.Clear();
                txtNome.Focus();
            }
            catch (PostgresException ex)
            {
                MessageBox.Show("Erro no banco: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro inesperado: " + ex.Message);
            }
        }

        private void btnAbrirAgendamento_Click(object sender, EventArgs e)
        {
            FormAgendamento form = new FormAgendamento();
            form.Show();
        }

        private void agendamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (FormAgendamento tela = new FormAgendamento())
            {
                tela.ShowDialog();
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {
            
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void toolStripComboBox1_Click(object sender, EventArgs e)
        {

        }
    }



}
