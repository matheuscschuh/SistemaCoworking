using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaCoworking
{
    public partial class FormAgendamento : Form
    {
        public FormAgendamento()
        {
            InitializeComponent();
        }

        private void FormAgendamento_Load(object sender, EventArgs e)
        {
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;
            
            Conexao conexao = new Conexao();
            using (var conn = conexao.Conectar())
            {
               

                string sql = "SELECT id, nome FROM sala";

                using (var cmd = new NpgsqlCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    DataTable dt = new DataTable();
                    dt.Load(reader);

                    cbSala.DataSource = dt;
                    cbSala.DisplayMember = "nome";
                    cbSala.ValueMember = "id";
                }
            }
        }

        private void btnAgendar_Click(object sender, EventArgs e)
        {
            Conexao conexao = new Conexao();
            using (var conn = conexao.Conectar())
            {
                string sql = "INSERT INTO agendamento (sala_id, data_inicio, data_fim) VALUES (@sala, @inicio, @fim)";

                using (var cmd = new NpgsqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@sala", cbSala.SelectedValue);
                    cmd.Parameters.AddWithValue("@inicio", dtInicio.Value);
                    cmd.Parameters.AddWithValue("@fim", dtFim.Value);

                    cmd.ExecuteNonQuery();
                }
            }

            MessageBox.Show("Agendamento realizado!");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
