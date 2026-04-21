using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Npgsql;

namespace SistemaCoworking
{
    internal class Conexao
    {
        private string connectionString =
            "Host=localhost;Port=5432;Username=postgres;Password=150406;Database=coworking";

        public NpgsqlConnection Conectar()
        {
            NpgsqlConnection conn = new NpgsqlConnection(connectionString);
            conn.Open();
            return conn;
        }
    }
}
