using FlightLib;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formulari
{
    public partial class INFOCompanyies : Form
    {
        GestorBBDD miGestor = new GestorBBDD();
        public INFOCompanyies()
        {
            InitializeComponent();
            Tema.Aplicar(this);   // CLAUDE (interfície): estil nou, veure Tema.cs
            miGestor.Iniciar();
        }

        private void INFOCompanyies_Load(object sender, EventArgs e)
        {
            DataTable dt = miGestor.GetCompanyies();
            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No hi ha conflictes per resoldre");
            }
            else
            {
                // Definimos filas y las 3 columnas de texto
                CompanyiesGridView.ColumnCount = 3;
                CompanyiesGridView.Columns[0].HeaderText = "Companyia";
                CompanyiesGridView.Columns[1].HeaderText = "Telèfon";
                CompanyiesGridView.Columns[2].HeaderText = "Correu";

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    CompanyiesGridView.Rows.Add(dt.Rows[i]["nom"].ToString(),dt.Rows[i]["telefon"].ToString(),dt.Rows[i]["correu"].ToString());
                }
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
            miGestor.Cerrar();
        }
    }
}
