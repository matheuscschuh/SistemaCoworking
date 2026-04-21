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
            try
            {
                Conexao conexao = new Conexao();
                var conn = conexao.Conectar();

                string sql = "INSERT INTO sala (nome, capacidade) VALUES (@nome, @capacidade)";

                NpgsqlCommand cmd = new NpgsqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@nome", txtNome.Text);
                cmd.Parameters.AddWithValue("@capacidade", int.Parse(txtCapacidade.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Sala cadastrada com sucesso!");

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void btnAbrirAgendamento_Click(object sender, EventArgs e)
        {
            FormAgendamento form = new FormAgendamento();
            form.Show();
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

   

       

        private void agendamentoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAgendamento tela = new FormAgendamento();
            tela.ShowDialog();
        }
    }



}
