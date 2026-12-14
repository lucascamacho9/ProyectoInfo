using FlightLib;
using System;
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
    public partial class Companyia : Form
    {
        GestorBBDD miGestor = new GestorBBDD();
        public Companyia()
        {
            InitializeComponent();
            Tema.Aplicar(this);   // CLAUDE (interfície): estil nou, veure Tema.cs
            miGestor.Iniciar();
        }

        private void buttonCompanyia_Click(object sender, EventArgs e)
        {
            string companyia = companyia1Box.Text;
            if (companyia1Box.Text == null)
            {
                MessageBox.Show("Has d'omplir el camp de la companyia abans de buscar-la.");
                return;
            }
            if (miGestor.ExisteCompanyia(companyia))
            {
                MessageBox.Show("La companyia està registrada.");
                telefon1Box.Text = miGestor.GetTelefon(companyia);
                correu1Box.Text = miGestor.GetCorreu(companyia);

            }
            
            else
                {
                if (telefon1Box.Text == null || correu1Box.Text == null )
                {
                    MessageBox.Show("Has d'omplir els camps de telefon i correu abans de registrar la companyia.");
                    return;
                }
                string telefon2 = telefon1Box.Text;
                string correu2 = correu1Box.Text;
                DialogResult resposta = MessageBox.Show("vols afegir la companyia " + companyia + " amb telefon " + telefon2 + " i correu " + correu2 + " ?" , "Afegir Companyia", MessageBoxButtons.YesNo);
                if (resposta == DialogResult.Yes)
                {
                    try
                    {
                        int resultat2 = miGestor.InsertarCompanyia(companyia, telefon2, correu2);
                        if (resultat2 != 0)
                        {
                            MessageBox.Show("Companyia registrada correctament.");
                        }
                        else
                        {
                            MessageBox.Show("Error al registrar la companyia.");
                        }
                    }
                    catch
                    {
                        MessageBox.Show("Error al registrar la companyia.");
                    }
                    
                }
                        
            }
        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
            miGestor.Cerrar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            INFOCompanyies f2 = new INFOCompanyies();
            f2.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string companyia = companyia1Box.Text.Trim();
            if (companyia==null)
            {
                MessageBox.Show("Has d'omplir el camp de la companyia abans d'eliminar-la.");
                return;
            }

            if (!miGestor.ExisteCompanyia(companyia))
            {
                MessageBox.Show("La companyia " + companyia + " no està registrada.");
                return;
            }

            DialogResult resposta = MessageBox.Show("Vols eliminar la companyia " + companyia + "?", "Eliminar Companyia", MessageBoxButtons.YesNo);
            if (resposta == DialogResult.Yes)
            {
                try
                {
                    int resultat = miGestor.RemoveCompanyia(companyia);
                    if (resultat != 0)
                    {
                        MessageBox.Show("Companyia eliminada correctament.");
                        companyia1Box.Clear();
                        telefon1Box.Clear();
                        correu1Box.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Error al eliminar la companyia.");
                    }
                }
                catch
                {
                    MessageBox.Show("Error al eliminar la companyia.");
                }
            }
        }
    }
}
