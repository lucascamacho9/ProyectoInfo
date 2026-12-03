using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Formulari
{
    public partial class InfoAvio : Form
    {
        FlightPlan myFlight;
        double novaVelocitat;
        GestorBBDD miGestor = new GestorBBDD();
        public InfoAvio()
        {
            InitializeComponent();
            miGestor.Iniciar();
        }

        public void setFlightPlan(FlightPlan f)
        {
            this.myFlight = f;
        }

        private void InfoAvio_Load(object sender, EventArgs e)
        {

            XBox.Text = myFlight.GetCurrentPosition().GetX().ToString("F2");
            YBox.Text = myFlight.GetCurrentPosition().GetY().ToString("F2");
            speedBox.Text = myFlight.GetVelocidad().ToString("F2");
            companyiaBox.Text = myFlight.GetCompany();
            string companyia = myFlight.GetCompany();
            telefonBox.Text = miGestor.GetTelefon(companyia);
            correuBox.Text = miGestor.GetCorreu(companyia);

            /// XBox.Text = Convert.ToString(myFlight.GetCurrentPosition().GetX());
            /// YBox.Text = Convert.ToString(myFlight.GetCurrentPosition().GetY());
            /// speedBox.Text = Convert.ToString(myFlight.GetVelocidad());
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
            miGestor.Cerrar();
        }

        private void canviVelocitat_Click(object sender, EventArgs e)
        {
            double novaVelocitat = Convert.ToDouble(canviVelocitatBox.Text);
            myFlight.SetVelocidad(novaVelocitat);
            speedBox.Text = myFlight.GetVelocidad().ToString("F2");
            canviVelocitatBox.Clear();
        }

    }
}
