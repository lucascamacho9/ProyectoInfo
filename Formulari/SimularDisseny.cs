// ###########################################################################
// ##                                                                       ##
// ##   INICI CODI CLAUDE  -  INTERFÍCIE MÉS BONICA (SIMULADOR)             ##
// ##   (tot aquest fitxer és nou, l'ha fet Claude)                         ##
// ##                                                                       ##
// ###########################################################################
//
// Aquest fitxer és una altra part ("partial") de la classe Simular.
// Només s'encarrega de l'ASPECTE del simulador:
//   - capçalera a dalt amb el títol, les dades de la simulació i l'estat
//   - barra lateral a l'esquerra amb els botons agrupats per seccions
//   - radar gran al centre (el panelSimular), que s'adapta a la finestra
//   - barra d'estat a baix amb l'avís de conflictes i la llegenda
//   - avions dibuixats com a icones que miren cap on volen
//
// Els botons són els MATEIXOS de sempre (amb els mateixos Click): només
// es canvien de lloc i de colors. La lògica de la simulació no es toca.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Reflection;
using System.Windows.Forms;
using FlightLib;

namespace Formulari
{
    public partial class Simular
    {
        // Marge (en píxels) entre la vora del panell i la zona de vol 0..100
        int margeRadar = 22;

        // Mida de la icona de cada avió (en píxels)
        const int MIDA_AVIO = 26;

        // Panells nous de la interfície
        Panel panellCapcalera;
        FlowLayoutPanel panellLateral;
        Panel panellCentral;
        Panel panellInferior;
        FlowLayoutPanel panellLlegenda;
        Label labelInfo;
        Label labelEstat;
        Timer timerEstat;
        bool llegendaCreada = false;
        int ampleBoto;

        // Color de cada companyia i angle (direcció) de cada avió
        Dictionary<string, Color> colorsCompanyies = new Dictionary<string, Color>();
        Dictionary<int, float> anglesAvions = new Dictionary<int, float>();

        static readonly Color[] PALETA_COMPANYIES = {
            Color.FromArgb(242, 169, 0),     // ambre
            Color.FromArgb(93, 173, 255),    // blau cel
            Color.FromArgb(46, 204, 113),    // verd menta
            Color.FromArgb(165, 105, 255),   // lila
            Color.FromArgb(255, 121, 198),   // rosa
            Color.FromArgb(0, 206, 209),     // turquesa
            Color.FromArgb(255, 140, 66),    // taronja
            Color.FromArgb(190, 230, 70)     // llima
        };


        // =====================================================================
        // Es crida una sola vegada, al final del constructor de Simular
        // =====================================================================
        private void AplicarDissenySimulador()
        {
            this.Text = "Centre de Control Aeri  ·  Simulador";
            this.BackColor = Tema.BlauNit;
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(900, 600);

            // ---------- Capçalera (a dalt) ----------
            panellCapcalera = new Panel();
            panellCapcalera.Dock = DockStyle.Top;
            panellCapcalera.Height = 64;
            panellCapcalera.BackColor = Tema.BlauFosc;
            panellCapcalera.Padding = new Padding(0, 0, 0, 3);   // espai per a la línia ambre
            panellCapcalera.Paint += panellCapcalera_Paint;

            Panel panellTitols = new Panel();
            panellTitols.Dock = DockStyle.Fill;
            panellTitols.BackColor = Color.Transparent;

            Label labelSobretitol = new Label();
            labelSobretitol.Text = "CENTRE DE CONTROL AERI";
            labelSobretitol.ForeColor = Tema.Ambre;
            labelSobretitol.Font = new Font(Tema.FONT, 8.5f, FontStyle.Bold);
            labelSobretitol.AutoSize = true;
            labelSobretitol.Location = new Point(20, 10);

            Label labelTitol = new Label();
            labelTitol.Text = "Simulador de trànsit aeri";
            labelTitol.ForeColor = Color.White;
            labelTitol.Font = new Font(Tema.FONT, 15f, FontStyle.Bold);
            labelTitol.AutoSize = true;
            labelTitol.Location = new Point(17, 26);

            panellTitols.Controls.Add(labelSobretitol);
            panellTitols.Controls.Add(labelTitol);

            labelInfo = new Label();
            labelInfo.Dock = DockStyle.Right;
            labelInfo.AutoSize = false;
            labelInfo.Width = 560;
            labelInfo.TextAlign = ContentAlignment.MiddleRight;
            labelInfo.ForeColor = Tema.TextClar;
            labelInfo.Font = new Font(Tema.FONT, 9.5f);
            labelInfo.BackColor = Color.Transparent;

            labelEstat = new Label();
            labelEstat.Dock = DockStyle.Right;
            labelEstat.AutoSize = false;
            labelEstat.Width = 170;
            labelEstat.TextAlign = ContentAlignment.MiddleCenter;
            labelEstat.Font = new Font(Tema.FONT, 10f, FontStyle.Bold);
            labelEstat.BackColor = Color.Transparent;

            // L'ordre importa: el que s'afegeix l'últim s'enganxa primer a la vora
            panellCapcalera.Controls.Add(labelInfo);
            panellCapcalera.Controls.Add(labelEstat);
            panellCapcalera.Controls.Add(panellTitols);
            panellTitols.BringToFront();

            // ---------- Barra lateral (a l'esquerra) amb els botons ----------
            panellLateral = new FlowLayoutPanel();
            panellLateral.Dock = DockStyle.Left;
            panellLateral.Width = 250;
            panellLateral.FlowDirection = FlowDirection.TopDown;
            panellLateral.WrapContents = false;
            panellLateral.AutoScroll = true;
            panellLateral.BackColor = Tema.BlauLateral;
            panellLateral.Padding = new Padding(14, 6, 14, 10);
            ampleBoto = panellLateral.Width - 28 - SystemInformation.VerticalScrollBarWidth;

            AfegirSeccio("SIMULACIÓ");
            AfegirBoto(buttonMoure);
            AfegirBoto(buttonAutomatic);
            AfegirBoto(buttonRetroceder);
            AfegirBoto(Restart);

            AfegirSeccio("CONFLICTES I RUTES");
            AfegirBoto(PredecirButton);
            AfegirBoto(buttonDesviar);
            AfegirBoto(buttonBorrarDesvio);

            AfegirSeccio("DADES I INFORMES");
            AfegirBoto(buttonDades);
            AfegirBoto(button1);
            // El botó dels canvis de velocitat ara fa el PDF: el destaquem
            button1.Text = "Informe PDF de canvis";
            button1.BackColor = Tema.Ambre;
            button1.ForeColor = Tema.BlauFosc;
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 190, 40);
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(214, 150, 0);

            AfegirSeccio("GUARDAR VOLS EN UN FITXER");
            label1.AutoSize = false;
            label1.Size = new Size(ampleBoto, 20);
            label1.ForeColor = Tema.TextClar;
            label1.BackColor = Color.Transparent;
            label1.Margin = new Padding(0, 0, 0, 2);
            panellLateral.Controls.Add(label1);

            nomfitxerBOX.Width = ampleBoto;
            nomfitxerBOX.BackColor = Tema.BotoFosc;
            nomfitxerBOX.ForeColor = Color.White;
            nomfitxerBOX.BorderStyle = BorderStyle.FixedSingle;
            nomfitxerBOX.Font = new Font(Tema.FONT, 10f);
            nomfitxerBOX.Margin = new Padding(0, 0, 0, 6);
            panellLateral.Controls.Add(nomfitxerBOX);
            AfegirBoto(buttonGuardarFlights);

            // ---------- Zona central: el radar ----------
            panellCentral = new Panel();
            panellCentral.Dock = DockStyle.Fill;
            panellCentral.BackColor = Tema.BlauNit;
            panellCentral.Controls.Add(panelSimular);
            panellCentral.Resize += panellCentral_Resize;

            panelSimular.BackColor = Tema.BlauNit;
            // Doble memòria al panell perquè no parpellegi quan es mouen els avions
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.NonPublic | BindingFlags.Instance)
                .SetValue(panelSimular, true, null);

            // ---------- Barra d'estat (a baix) ----------
            panellInferior = new Panel();
            panellInferior.Dock = DockStyle.Bottom;
            panellInferior.Height = 36;
            panellInferior.BackColor = Tema.BlauFosc;

            panellLlegenda = new FlowLayoutPanel();
            panellLlegenda.Dock = DockStyle.Fill;
            panellLlegenda.WrapContents = false;
            panellLlegenda.BackColor = Color.Transparent;
            panellLlegenda.Padding = new Padding(0, 9, 12, 0);

            lblAlerta.AutoSize = false;
            lblAlerta.Dock = DockStyle.Left;
            lblAlerta.Width = 380;
            lblAlerta.TextAlign = ContentAlignment.MiddleLeft;
            lblAlerta.Padding = new Padding(16, 0, 0, 0);
            lblAlerta.Font = new Font(Tema.FONT, 10f, FontStyle.Bold);
            lblAlerta.BackColor = Color.Transparent;
            lblAlerta.Text = "Simulació preparada.";
            lblAlerta.ForeColor = Tema.TextClar;
            lblAlerta.ForeColorChanged += lblAlerta_ForeColorChanged;

            panellInferior.Controls.Add(panellLlegenda);
            panellInferior.Controls.Add(lblAlerta);

            // ---------- Altres controls ----------
            // Si algun dia s'afegeix un botó nou al dissenyador, no es perd:
            // va a parar a la barra lateral, a la secció "ALTRES"
            List<Control> queden = new List<Control>();
            foreach (Control c in this.Controls) queden.Add(c);
            if (queden.Count > 0)
            {
                AfegirSeccio("ALTRES");
                foreach (Control c in queden)
                {
                    if (c is Button) AfegirBoto((Button)c);
                    else panellLateral.Controls.Add(c);
                }
            }

            // ---------- Posar-ho tot al formulari ----------
            // (l'últim que s'afegeix és el primer que s'enganxa a la vora)
            this.Controls.Add(panellCentral);
            this.Controls.Add(panellLateral);
            this.Controls.Add(panellInferior);
            this.Controls.Add(panellCapcalera);

            // Rellotge que actualitza la capçalera i l'estat dels botons
            timerEstat = new Timer();
            timerEstat.Interval = 300;
            timerEstat.Tick += timerEstat_Tick;
            timerEstat.Start();

            this.Shown += Simular_Shown;
            this.FormClosed += Simular_FormClosed;
        }

        void AfegirSeccio(string titol)
        {
            Label l = new Label();
            l.Text = titol;
            l.AutoSize = false;
            l.Size = new Size(ampleBoto, 28);
            l.TextAlign = ContentAlignment.BottomLeft;
            l.ForeColor = Tema.Ambre;
            l.BackColor = Color.Transparent;
            l.Font = new Font(Tema.FONT, 8.5f, FontStyle.Bold);
            l.Margin = new Padding(0, 8, 0, 4);
            panellLateral.Controls.Add(l);
        }

        void AfegirBoto(Button b)
        {
            b.Size = new Size(ampleBoto, 38);
            b.Margin = new Padding(0, 0, 0, 6);
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Tema.BotoFoscHover;
            b.FlatAppearance.MouseDownBackColor = Tema.BotoFoscPremut;
            b.BackColor = Tema.BotoFosc;
            b.ForeColor = Color.White;
            b.UseVisualStyleBackColor = false;
            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Padding = new Padding(10, 0, 0, 0);
            b.Font = new Font(Tema.FONT, 9.5f, FontStyle.Bold);
            b.Cursor = Cursors.Hand;
            // Afegir-lo a la barra lateral el treu automàticament d'on era
            panellLateral.Controls.Add(b);
        }


        // ---------------------------- ESDEVENIMENTS -------------------------

        private void Simular_Shown(object sender, EventArgs e)
        {
            // Els avions es creen al Load com a quadrats vermells de 10x10:
            // aquí els convertim en icones d'avió
            if (vuelos != null)
            {
                for (int i = 0; i < vuelos.Length; i++)
                {
                    vuelos[i].Size = new Size(MIDA_AVIO, MIDA_AVIO);
                    vuelos[i].BackColor = Color.Transparent;
                    vuelos[i].SizeMode = PictureBoxSizeMode.CenterImage;
                    vuelos[i].Cursor = Cursors.Hand;
                }
            }
            AjustarRadar();
        }

        private void Simular_FormClosed(object sender, FormClosedEventArgs e)
        {
            timerEstat.Stop();
            timerEstat.Dispose();
        }

        private void panellCentral_Resize(object sender, EventArgs e)
        {
            AjustarRadar();
        }

        // El codi original posa el text de l'alerta en verd o vermell normals,
        // que es veuen poc sobre el fons fosc: els canviem per uns de més vius
        private void lblAlerta_ForeColorChanged(object sender, EventArgs e)
        {
            int color = lblAlerta.ForeColor.ToArgb();
            if (color == Color.Green.ToArgb()) lblAlerta.ForeColor = Tema.VerdClar;
            else if (color == Color.Red.ToArgb()) lblAlerta.ForeColor = Tema.VermellClar;
        }

        private void timerEstat_Tick(object sender, EventArgs e)
        {
            if (miLista == null) return;

            labelInfo.Text = miLista.GetNumber() + " vols   ·   Distància de seguretat: " + distancia_seguretat
                + "   ·   Temps de cicle: " + temps_cicle + "   ";

            if (MoureAutomatic)
            {
                labelEstat.Text = "●  EN DIRECTE";
                labelEstat.ForeColor = Tema.VerdClar;
            }
            else
            {
                labelEstat.Text = "●  EN PAUSA";
                labelEstat.ForeColor = Tema.Ambre;
            }

            // El botó automàtic es pinta de verd mentre està en marxa
            Color colorAutomatic = MoureAutomatic ? Tema.Exit : Tema.BotoFosc;
            if (buttonAutomatic.BackColor != colorAutomatic) buttonAutomatic.BackColor = colorAutomatic;

            // El botó de desviar es pinta d'ambre mentre estem en mode desviament
            Color colorDesviar = modoDesvio ? Tema.Ambre : Tema.BotoFosc;
            Color textDesviar = modoDesvio ? Tema.BlauFosc : Color.White;
            if (buttonDesviar.BackColor != colorDesviar) buttonDesviar.BackColor = colorDesviar;
            if (buttonDesviar.ForeColor != textDesviar) buttonDesviar.ForeColor = textDesviar;

            if (!llegendaCreada) CrearLlegenda();
        }

        // Línia ambre a sota de la capçalera
        private void panellCapcalera_Paint(object sender, PaintEventArgs e)
        {
            using (SolidBrush ambre = new SolidBrush(Tema.Ambre))
            {
                e.Graphics.FillRectangle(ambre, 0, panellCapcalera.Height - 3, panellCapcalera.Width, 3);
            }
        }


        // ------------------------------ RADAR -------------------------------

        // Fa el radar tan gran com es pugui (quadrat i centrat) i recalcula
        // l'escala perquè la zona 0..100 ocupi tot el panell
        private void AjustarRadar()
        {
            if (panellCentral == null) return;

            int marge = 16;
            int costat = Math.Min(panellCentral.ClientSize.Width, panellCentral.ClientSize.Height) - 2 * marge;
            if (costat < 300) costat = 300;

            panelSimular.Size = new Size(costat, costat);
            panelSimular.Location = new Point(Math.Max(0, (panellCentral.ClientSize.Width - costat) / 2),
                                              Math.Max(0, (panellCentral.ClientSize.Height - costat) / 2));
            escala = (costat - 2.0 * margeRadar) / 100.0;

            // Tornem a col·locar els avions amb la nova escala
            if (vuelos != null && miLista != null)
            {
                for (int i = 0; i < vuelos.Length && i < miLista.GetNumber(); i++)
                {
                    ColocarAvio(vuelos[i], miLista.GetFlightPlan(i).GetCurrentPosition());
                }
            }
            panelSimular.Invalidate();
        }

        // Dibuixa el fons del radar: quadrícula, cercles, números i destinacions.
        // Es crida al principi de panelSimular_Paint, abans de dibuixar les rutes.
        private void DibuixarFonsRadar(Graphics g)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            float mida = (float)(100 * escala);

            // Números de les coordenades (0, 20, 40...) al marge de dalt i de l'esquerra
            using (Font font = new Font(Tema.FONT, 7f))
            using (SolidBrush pinzell = new SolidBrush(Color.FromArgb(95, 127, 163)))
            {
                for (int v = 0; v <= 100; v = v + 20)
                {
                    float p = margeRadar + (float)(v * escala);
                    string text = v.ToString();
                    SizeF midaText = g.MeasureString(text, font);
                    g.DrawString(text, font, pinzell, p - midaText.Width / 2, (margeRadar - midaText.Height) / 2);
                    g.DrawString(text, font, pinzell, (margeRadar - midaText.Width) / 2, p - midaText.Height / 2);
                }
            }

            // A partir d'aquí, el (0,0) és la cantonada de la zona de vol
            g.TranslateTransform(margeRadar, margeRadar);

            using (SolidBrush fons = new SolidBrush(Color.FromArgb(14, 30, 50)))
            {
                g.FillRectangle(fons, 0, 0, mida, mida);
            }

            // Quadrícula cada 10 unitats (més marcada a la meitat)
            using (Pen fina = new Pen(Color.FromArgb(24, 46, 74), 1))
            using (Pen gruixuda = new Pen(Color.FromArgb(36, 66, 104), 1))
            {
                for (int v = 10; v < 100; v = v + 10)
                {
                    Pen llapis = fina;
                    if (v == 50) llapis = gruixuda;
                    float p = (float)(v * escala);
                    g.DrawLine(llapis, p, 0, p, mida);
                    g.DrawLine(llapis, 0, p, mida, p);
                }
            }

            // Cercles de distància, com un radar de veritat
            using (Pen anell = new Pen(Color.FromArgb(30, 60, 96), 1))
            {
                anell.DashStyle = DashStyle.Dash;
                float centre = mida / 2;
                for (int r = 1; r <= 3; r++)
                {
                    float radi = centre * r / 3f;
                    g.DrawEllipse(anell, centre - radi, centre - radi, 2 * radi, 2 * radi);
                }
            }

            using (Pen vora = new Pen(Color.FromArgb(44, 82, 128), 1.5f))
            {
                g.DrawRectangle(vora, 0, 0, mida, mida);
            }

            // Destinació de cada vol: un quadradet del color de la companyia
            if (miLista != null)
            {
                for (int i = 0; i < miLista.GetNumber(); i++)
                {
                    FlightPlan f = miLista.GetFlightPlan(i);
                    float x = ToPixels(f.GetFinalPosition().GetX());
                    float y = ToPixels(f.GetFinalPosition().GetY());
                    using (Pen llapis = new Pen(ColorCompanyia(f.GetCompany()), 1.5f))
                    {
                        g.DrawRectangle(llapis, x - 4, y - 4, 8, 8);
                    }
                }
            }
        }


        // ------------------------------ AVIONS ------------------------------

        // Cada companyia té el seu color (el primer lliure de la paleta)
        private Color ColorCompanyia(string companyia)
        {
            if (companyia == null) companyia = "";
            if (!colorsCompanyies.ContainsKey(companyia))
            {
                int index = colorsCompanyies.Count % PALETA_COMPANYIES.Length;
                colorsCompanyies.Add(companyia, PALETA_COMPANYIES[index]);
            }
            return colorsCompanyies[companyia];
        }

        // Posa a la PictureBox la icona de l'avió, girada cap on va el vol.
        // Es crida des de ColocarAvio, cada vegada que l'avió es mou.
        private void ActualitzarIconaAvio(PictureBox p)
        {
            if (p == null || p.Tag == null || miLista == null) return;
            if (p.Width != MIDA_AVIO) return;   // encara no l'hem convertit en icona
            int i = (int)p.Tag;
            if (i < 0 || i >= miLista.GetNumber()) return;

            FlightPlan f = miLista.GetFlightPlan(i);

            // Direcció: de la posició actual cap al següent punt de la ruta
            float angle = 0;
            if (anglesAvions.ContainsKey(i)) angle = anglesAvions[i];
            List<Position> tray = f.GetTrayectoria();
            if (tray.Count >= 2)
            {
                double dx = tray[1].GetX() - tray[0].GetX();
                double dy = tray[1].GetY() - tray[0].GetY();
                if (Math.Abs(dx) + Math.Abs(dy) > 0.0001)
                {
                    angle = (float)(Math.Atan2(dx, -dy) * 180 / Math.PI);
                }
            }
            anglesAvions[i] = angle;

            Image anterior = p.Image;
            p.Image = CrearIconaAvio(ColorCompanyia(f.GetCompany()), angle);
            if (anterior != null) anterior.Dispose();
        }

        // Dibuixa un avió vist des de dalt, mirant cap amunt, i el gira "angle" graus
        private Bitmap CrearIconaAvio(Color color, float angle)
        {
            Bitmap imatge = new Bitmap(MIDA_AVIO, MIDA_AVIO);
            using (Graphics g = Graphics.FromImage(imatge))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TranslateTransform(MIDA_AVIO / 2f, MIDA_AVIO / 2f);
                g.RotateTransform(angle);

                PointF[] punts = {
                    new PointF(0, -11), new PointF(1.6f, -8), new PointF(1.6f, -3),
                    new PointF(10, 2), new PointF(10, 4), new PointF(1.6f, 1.5f),
                    new PointF(1.2f, 7), new PointF(4, 9.5f), new PointF(4, 11),
                    new PointF(0, 9.8f), new PointF(-4, 11), new PointF(-4, 9.5f),
                    new PointF(-1.2f, 7), new PointF(-1.6f, 1.5f), new PointF(-10, 4),
                    new PointF(-10, 2), new PointF(-1.6f, -3), new PointF(-1.6f, -8)
                };
                using (SolidBrush pinzell = new SolidBrush(color))
                {
                    g.FillPolygon(pinzell, punts);
                }
                using (Pen vora = new Pen(Tema.BlauNit, 1.2f))
                {
                    g.DrawPolygon(vora, punts);
                }
            }
            return imatge;
        }

        // Llegenda de la barra d'estat: un quadradet de color per companyia
        private void CrearLlegenda()
        {
            if (miLista == null || miLista.GetNumber() == 0) return;
            llegendaCreada = true;

            AfegirLlegenda("Companyies:", Tema.TextClar);
            List<string> vistes = new List<string>();
            for (int i = 0; i < miLista.GetNumber(); i++)
            {
                string companyia = miLista.GetFlightPlan(i).GetCompany();
                if (!vistes.Contains(companyia))
                {
                    vistes.Add(companyia);
                    AfegirLlegenda("■ " + companyia, ColorCompanyia(companyia));
                }
            }
            AfegirLlegenda("   □ = destinació", Tema.TextClar);
        }

        private void AfegirLlegenda(string text, Color color)
        {
            Label l = new Label();
            l.Text = text;
            l.AutoSize = true;
            l.ForeColor = color;
            l.BackColor = Color.Transparent;
            l.Font = new Font(Tema.FONT, 9f, FontStyle.Bold);
            l.Margin = new Padding(0, 0, 10, 0);
            panellLlegenda.Controls.Add(l);
        }
    }
}

// ###########################################################################
// ##   FINAL CODI CLAUDE  -  INTERFÍCIE MÉS BONICA (SIMULADOR)             ##
// ###########################################################################
