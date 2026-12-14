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
        SQLiteConnection cnxClientes;
        SQLiteConnection cnxCompanyies;
        public void Iniciar()///inicia la connexió amb les bases de dades
        {
            string dataSource1 = "Data Source=miBD.db";
            this.cnxClientes = new SQLiteConnection(dataSource1);
            this.cnxClientes.Open();
            string dataSource2 = "Data Source=aerolinies.db";
            this.cnxCompanyies = new SQLiteConnection(dataSource2);
            this.cnxCompanyies.Open();
        }

        public void Cerrar()///tanca la connexió amb les bases de dades
        {
            this.cnxClientes.Close();
            this.cnxCompanyies.Close();
        }

        public DataTable GetClientes()///obté la llista de clients
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM entrada";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnxClientes);
            adp.Fill(dt);
            return dt;
        }

        public int InsertarCliente(string nom, int edat, string contrassenya)///afegeix un client a la base de dades
        {
            string sql = "INSERT INTO entrada (CONTRASSENYA, nom, edat) VALUES (@contrassenya, @nom, @edat)";
            SQLiteCommand cmd = new SQLiteCommand(sql, this.cnxClientes);
            cmd.Parameters.AddWithValue("@nom", nom);
            cmd.Parameters.AddWithValue("@edat", edat);
            cmd.Parameters.AddWithValue("@contrassenya", contrassenya);
            int filesAfectades = cmd.ExecuteNonQuery();
            return filesAfectades;
        }

        public bool ClienteRegistrado(string nom, int edat, string contrassenya)///comprova si un client ja està registrat a la base de dades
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

        /// Companyies de vol
        
        public DataTable GetCompanyies()///obté la llista de companyies
        {
            DataTable dt = new DataTable();
            string sql = "SELECT * FROM misaerolinies";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnxCompanyies);
            adp.Fill(dt);
            return dt;
        }

        public bool ExisteCompanyia(string companyia)///comprova si una companyia ja està registrada a la base de dades
        {
            DataTable dt = new DataTable();
            string sql = "SELECT nom FROM misaerolinies WHERE nom = @companyia COLLATE NOCASE";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnxCompanyies);
            bool encontrado = false;
            adp.SelectCommand.Parameters.AddWithValue("@companyia", companyia);
            adp.Fill(dt);
            return dt.Rows.Count > 0;
        }

        public string GetTelefon(string companyia)///dona el telèfon d'una companyia
        {
            DataTable dt = new DataTable();
            string sql = "SELECT telefon FROM misaerolinies WHERE nom = @companyia COLLATE NOCASE";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnxCompanyies);
            adp.SelectCommand.Parameters.AddWithValue("@companyia", companyia);
            adp.Fill(dt);

            if (dt.Rows.Count > 0)
                return Convert.ToString(dt.Rows[0]["telefon"]);
            else
                return null;
        }

        public string GetCorreu(string companyia)///dona el correu d'una companyia
        {
            DataTable dt = new DataTable();
            string sql = "SELECT correu FROM misaerolinies WHERE nom = @companyia COLLATE NOCASE";
            SQLiteDataAdapter adp = new SQLiteDataAdapter(sql, this.cnxCompanyies);
            adp.SelectCommand.Parameters.AddWithValue("@companyia", companyia);
            adp.Fill(dt);

            if (dt.Rows.Count > 0)
                return Convert.ToString(dt.Rows[0]["correu"]);
            else
                return null;
        }

        public int InsertarCompanyia(string nom, string telefon, string correu)///inseriex una companyia a la base de dades
        {
            string sql = "INSERT INTO misaerolinies (nom, telefon, correu) VALUES (@companyia, @telefon, @correu)";
            SQLiteCommand cmd = new SQLiteCommand(sql, this.cnxCompanyies);
            cmd.Parameters.AddWithValue("@companyia", nom);
            cmd.Parameters.AddWithValue("@telefon", telefon);
            cmd.Parameters.AddWithValue("@correu", correu);
            int filesAfectades = cmd.ExecuteNonQuery();
            return filesAfectades;
        }   

        public int RemoveCompanyia(string nom)///elimina una companyia de la base de dades
        {
            string sql = "DELETE FROM misaerolinies WHERE nom = @companyia COLLATE NOCASE";
            SQLiteCommand cmd = new SQLiteCommand(sql, this.cnxCompanyies);
            cmd.Parameters.AddWithValue("@companyia", nom);
            int filesAfectades = cmd.ExecuteNonQuery();
            return filesAfectades;
        }


    }
}
