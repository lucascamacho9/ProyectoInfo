using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;
using System.Diagnostics.Eventing.Reader;

namespace FlightLib
{
    public class GestorBBDD
    {
        SQLiteConnection cnx;
        public void Iniciar()
        {
            string dataSource = "Data Source=miBD.db";
            this.cnx = new SQLiteConnection(dataSource);
            cnx.Open();
        }

        public void Cerrar()
        {
            this.cnx.Close();
        }

        public DataTable GetClientes()
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM entrada";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnx);
            adp.Fill(dt);
            return dt;
        }

        public int InsertarCliente(string nom, int edat, string contrassenya)
        {
            string sql = "INSERT INTO entrada (CONTRASSENYA, nom, edat) VALUES (@contrassenya, @nom, @edat)";
            SQLiteCommand cmd = new SQLiteCommand(sql, this.cnx);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@edat", edat);
            cmd.Parameters.AddWithValue("@contrassenya", contrassenya);
            int filesAfectades = cmd.ExecuteNonQuery();
            return filesAfectades;
        }

        public bool ClienteRegistrado(string nom, int edat, string contrassenya)
        {
            DataTable dt = GetClientes();
            int i = 0;
            bool encontrado = false;
            while (i < dt.Rows.Count && !encontrado)
            {
                if (dt.Rows[i]["nom"].ToString() == nom && Convert.ToInt32(dt.Rows[i]["edat"]) == edat && dt.Rows[i]["contrassenya"].ToString() == contrassenya)
                {
                    encontrado = true;
                }
                i++;
            }
            return encontrado;
        }

        public DataTable GetCompanyies()
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM aerolinies";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnx);
            adp.Fill(dt);
            return dt;
        }

        public bool ExisteCompanyia(string companyia)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT companyia FROM aerolinies WHERE companyia = @companyia";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnx);
            adp.SelectCommand.Parameters.AddWithValue("@companyia", companyia);
            adp.Fill(dt);
            return dt.Rows.Count > 0;
        }

        public string GetTelefon(string companyia)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT telefon FROM aerolinies WHERE companyia = @companyia";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnx);
            adp.SelectCommand.Parameters.AddWithValue("@companyia", companyia);
            adp.Fill(dt);
            bool encontrado = false;
            for (int i = 0; i < dt.Rows.Count && !encontrado; i++)
            {
                if (dt.Rows[i]["companyia"].ToString() == companyia)
                {
                    encontrado = true;
                }
            }
            
            if (encontrado)
            {
                string telefon = Convert.ToString(dt.Rows[0]["telefon"]);
                return telefon;
            }
            else 
            { 
                return null; 
            }
            
        }
            
        public string GetCorreu(string companyia)
        {
            DataTable dt = new DataTable();
            string sql = "SELECT correu FROM aerolinies WHERE companyia = @companyia";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnx);
            adp.SelectCommand.Parameters.AddWithValue("@companyia", companyia);
            adp.Fill(dt);

            bool encontrado = false;
            for (int i = 0; i < dt.Rows.Count && !encontrado; i++)
            {
                if (dt.Rows[i]["companyia"].ToString() == companyia)
                {
                    encontrado = true;
                }
            }

            if (encontrado)
            {
                string correu = Convert.ToString(dt.Rows[0]["correu"]);
                return correu   ;
            }
            else
            {
                return null;
            }
            
        }

        public int InsertarCompanyia(string nom, string telefon, string correu)
        {
            string sql = "INSERT INTO aerolinies (companyia, telefon, correu) VALUES (@companyia, @telefon, @correu)";
            SQLiteCommand cmd = new SQLiteCommand(sql, this.cnx);
            cmd.Parameters.AddWithValue("@companyia", nom);
            cmd.Parameters.AddWithValue("@telefon", telefon);
            cmd.Parameters.AddWithValue("@correu", correu);
            int filesAfectades = cmd.ExecuteNonQuery();
            return filesAfectades;
        }   
        

    }
}
