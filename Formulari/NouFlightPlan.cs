using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formulari
{
    public partial class NouFlightPlan : Form
    {
        
        private FlightPlanList listaprincipal;
        GestorBBDD miGestor = new GestorBBDD();
        public NouFlightPlan(FlightPlanList listaqueentra)
        {
            InitializeComponent();
            Tema.Aplicar(this);   // CLAUDE (interfície): estil nou, veure Tema.cs
            miGestor.Iniciar();
            this.listaprincipal = listaqueentra;
        }
        private int countFP = 0;
        private void afegirButton_Click(object sender, EventArgs e)
        {

            if (IDBox.Text== null || pXiBox.Text == null || pYiBox.Text == null || pXfBox.Text==null || string.IsNullOrWhiteSpace(pYfBox.Text) || string.IsNullOrWhiteSpace(velocityBox.Text))
            {
                MessageBox.Show("Has d'omplir tots els camps abans d'afegir.");
                return;
            }

            for (int i = 0; i < listaprincipal.GetNumber(); i++)
            {
                if (listaprincipal.GetFlightPlan(i).GetID() == IDBox.Text)
                {
                    MessageBox.Show("Ja existeix un flight plan amb aquest ID");
                    return;
                }
            }

            try
            {
                if ((Convert.ToDouble(pXiBox.Text) != 0 && Convert.ToDouble(pXiBox.Text) != 100 && Convert.ToDouble(pYiBox.Text) != 0 && Convert.ToDouble(pYiBox.Text) != 100) || (Convert.ToDouble(pXfBox.Text) != 0 && Convert.ToDouble(pXfBox.Text) != 100 && Convert.ToDouble(pYfBox.Text) != 0 && Convert.ToDouble(pYfBox.Text) != 100))
                {
                    MessageBox.Show("Els vols han de tenir una entrada i sortida en el perímetre");
                    return;
                }
                else
                {
                    FlightPlan p = new FlightPlan(IDBox.Text, textBoxCompany.Text, Convert.ToDouble(pXiBox.Text), Convert.ToDouble(pYiBox.Text), Convert.ToDouble(pXfBox.Text), Convert.ToDouble(pYfBox.Text), Convert.ToDouble(velocityBox.Text));
                    listaprincipal.AddFlightPlan(p);
                    string companyia = textBoxCompany.Text;
                    MessageBox.Show("s'ha afegit correctament");
                    bool res = miGestor.ExisteCompanyia(companyia);
                    if (res == false)
                    {
                        MessageBox.Show("La companyia no està registrada, es recomana registrar-la al formulari de Companyia");
                    }
                    

                    this.countFP++;

                    IDBox.Clear();
                    textBoxCompany.Clear();
                    pXiBox.Clear();
                    pYiBox.Clear();
                    pXfBox.Clear();
                    pYfBox.Clear();
                    velocityBox.Clear();
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("escriu bé");
            }
        }

        private void buttonTancar_Click(object sender, EventArgs e)
        {
            miGestor.Cerrar();
            Close();
        }

        private void buttonFP1_Click(object sender, EventArgs e)
        {
            IDBox.Text = "FP1";
            textBoxCompany.Text = "Vueling";
            pXiBox.Text = "0";
            pYiBox.Text = "0";
            pXfBox.Text = "100";
            pYfBox.Text = "100";
            velocityBox.Text = "50";
        }

        private void buttonFP2_Click(object sender, EventArgs e)
        {
            IDBox.Text = "FP2";
            textBoxCompany.Text = "Iberia";
            pXiBox.Text = "0";
            pYiBox.Text = "100";
            pXfBox.Text = "100";
            pYfBox.Text = "0";
            velocityBox.Text = "50";
        }
    }
}