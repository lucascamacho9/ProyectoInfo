// ###########################################################################
// ##                                                                       ##
// ##   INICI CODI CLAUDE  -  INTERFÍCIE MÉS BONICA                         ##
// ##   (tot aquest fitxer és nou, l'ha fet Claude)                         ##
// ##                                                                       ##
// ###########################################################################
//
// "Tema" visual de tota l'aplicació: colors, lletra i estil dels botons,
// caixes de text, taules i menús. Cada formulari crida Tema.Aplicar(this)
// just després d'InitializeComponent() i queda amb el mateix estil.
//
// NOMÉS canvia l'aspecte: no toca cap esdeveniment (Click, Load...) ni
// cap dada, així que tots els botons fan exactament el mateix que abans.

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Formulari
{
    public static class Tema
    {
        // ----------------------------- COLORS -------------------------------
        // Formularis normals (clars)
        public static readonly Color Fons = Color.FromArgb(238, 242, 247);
        public static readonly Color Superficie = Color.White;
        public static readonly Color Primari = Color.FromArgb(30, 78, 140);
        public static readonly Color PrimariHover = Color.FromArgb(42, 98, 170);
        public static readonly Color PrimariPremut = Color.FromArgb(22, 60, 110);
        public static readonly Color ColorText = Color.FromArgb(27, 36, 48);
        public static readonly Color TextSuau = Color.FromArgb(91, 104, 120);
        public static readonly Color Vora = Color.FromArgb(214, 221, 231);
        public static readonly Color Exit = Color.FromArgb(30, 142, 90);
        public static readonly Color ExitHover = Color.FromArgb(36, 163, 104);
        public static readonly Color ExitPremut = Color.FromArgb(24, 118, 75);
        public static readonly Color Neutre = Color.FromArgb(225, 230, 238);
        public static readonly Color NeutreHover = Color.FromArgb(210, 217, 228);
        public static readonly Color NeutrePremut = Color.FromArgb(196, 205, 218);
        public static readonly Color Ambre = Color.FromArgb(242, 169, 0);

        // Sala de control (simulador i portada, foscos)
        public static readonly Color BlauNit = Color.FromArgb(11, 23, 38);
        public static readonly Color BlauFosc = Color.FromArgb(15, 27, 45);
        public static readonly Color BlauLateral = Color.FromArgb(19, 35, 58);
        public static readonly Color BotoFosc = Color.FromArgb(31, 54, 86);
        public static readonly Color BotoFoscHover = Color.FromArgb(43, 74, 116);
        public static readonly Color BotoFoscPremut = Color.FromArgb(53, 88, 138);
        public static readonly Color TextClar = Color.FromArgb(159, 184, 214);
        public static readonly Color VerdClar = Color.FromArgb(46, 204, 113);
        public static readonly Color VermellClar = Color.FromArgb(255, 99, 88);

        public const string FONT = "Segoe UI";


        // =====================================================================
        // Aplica l'estil a un formulari i a tots els controls que té a dins
        // =====================================================================
        public static void Aplicar(Form formulari)
        {
            formulari.BackColor = Fons;
            formulari.ForeColor = ColorText;
            AplicarControls(formulari.Controls);
        }

        static void AplicarControls(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is Button) EstilBoto((Button)c);
                else if (c is TextBox) EstilCaixaText((TextBox)c);
                else if (c is Label) EstilEtiqueta((Label)c);
                else if (c is DataGridView) EstilTaula((DataGridView)c);
                else if (c is MenuStrip) EstilMenu((MenuStrip)c);

                // Si el control en té d'altres a dins (panells...), també
                if (c.HasChildren) AplicarControls(c.Controls);
            }
        }

        // Botons plans i moderns. El color depèn del nom del botó:
        // els de tancar són grisos, els d'acceptar/accedir/afegir són verds
        // i la resta blaus.
        static void EstilBoto(Button b)
        {
            string nom = b.Name.ToLower();
            Color fons = Primari;
            Color hover = PrimariHover;
            Color premut = PrimariPremut;
            Color text = Color.White;

            if (nom.Contains("close") || nom.Contains("tancar") || nom.Contains("cerrar") || nom.Contains("sortir"))
            {
                fons = Neutre;
                hover = NeutreHover;
                premut = NeutrePremut;
                text = ColorText;
            }
            else if (nom.Contains("acept") || nom.Contains("accedir") || nom.Contains("afegir"))
            {
                fons = Exit;
                hover = ExitHover;
                premut = ExitPremut;
            }

            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = hover;
            b.FlatAppearance.MouseDownBackColor = premut;
            b.BackColor = fons;
            b.ForeColor = text;
            b.UseVisualStyleBackColor = false;
            b.Cursor = Cursors.Hand;
            b.Font = new Font(FONT, Math.Max(b.Font.Size, 9f), FontStyle.Bold);
        }

        static void EstilCaixaText(TextBox t)
        {
            t.BorderStyle = BorderStyle.FixedSingle;
            t.BackColor = Superficie;
            t.ForeColor = ColorText;
            t.Font = new Font(FONT, t.Font.Size, t.Font.Style);
        }

        static void EstilEtiqueta(Label l)
        {
            l.BackColor = Color.Transparent;
            l.ForeColor = ColorText;
            l.Font = new Font(FONT, l.Font.Size, l.Font.Style);
        }

        // Taules (DataGridView): capçalera fosca, files alternes i sense
        // l'aspecte gris de Windows
        static void EstilTaula(DataGridView g)
        {
            g.BackgroundColor = Superficie;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Vora;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.EnableHeadersVisualStyles = false;

            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 34;
            g.ColumnHeadersDefaultCellStyle.BackColor = BlauFosc;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = BlauFosc;
            g.ColumnHeadersDefaultCellStyle.Font = new Font(FONT, 9f, FontStyle.Bold);

            g.DefaultCellStyle.BackColor = Superficie;
            g.DefaultCellStyle.ForeColor = ColorText;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(214, 228, 247);
            g.DefaultCellStyle.SelectionForeColor = ColorText;
            g.DefaultCellStyle.Font = new Font(FONT, 9f);
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 248, 251);

            g.RowHeadersDefaultCellStyle.BackColor = Fons;
            g.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.RowTemplate.Height = 28;
        }

        // Menú de dalt: fosc, amb els desplegables blancs
        static void EstilMenu(MenuStrip m)
        {
            m.Renderer = new ToolStripProfessionalRenderer(new ColorsMenu());
            m.BackColor = BlauFosc;
            m.Font = new Font(FONT, 10f);
            m.Padding = new Padding(8, 4, 0, 4);

            foreach (ToolStripItem item in m.Items)
            {
                item.ForeColor = Color.White;
                if (item is ToolStripMenuItem)
                {
                    foreach (ToolStripItem subItem in ((ToolStripMenuItem)item).DropDownItems)
                    {
                        subItem.ForeColor = ColorText;
                        subItem.Font = new Font(FONT, 10f);
                        subItem.Padding = new Padding(4, 6, 4, 6);
                    }
                }
            }
        }

        // Colors del menú (Windows Forms els demana amb aquesta classe)
        class ColorsMenu : ProfessionalColorTable
        {
            public override Color MenuStripGradientBegin { get { return BlauFosc; } }
            public override Color MenuStripGradientEnd { get { return BlauFosc; } }
            public override Color MenuItemSelectedGradientBegin { get { return BotoFosc; } }
            public override Color MenuItemSelectedGradientEnd { get { return BotoFosc; } }
            public override Color MenuItemPressedGradientBegin { get { return BotoFosc; } }
            public override Color MenuItemPressedGradientMiddle { get { return BotoFosc; } }
            public override Color MenuItemPressedGradientEnd { get { return BotoFosc; } }
            public override Color MenuItemSelected { get { return Color.FromArgb(214, 228, 247); } }
            public override Color MenuItemBorder { get { return Color.Transparent; } }
            public override Color MenuBorder { get { return Vora; } }
            public override Color ToolStripDropDownBackground { get { return Superficie; } }
            public override Color ImageMarginGradientBegin { get { return Superficie; } }
            public override Color ImageMarginGradientMiddle { get { return Superficie; } }
            public override Color ImageMarginGradientEnd { get { return Superficie; } }
        }


        // =====================================================================
        // PORTADA del formulari Principal (abans era un formulari buit)
        // És només un dibuix informatiu: el menú OPCIONS continua igual.
        // =====================================================================
        public static void CrearPortada(Form formulari)
        {
            formulari.Text = "Centre de Control Aeri";
            formulari.StartPosition = FormStartPosition.CenterScreen;
            if (formulari.ClientSize.Width < 1000 || formulari.ClientSize.Height < 600)
            {
                formulari.ClientSize = new Size(1000, 600);
            }

            PanellDoble portada = new PanellDoble();
            portada.Dock = DockStyle.Fill;
            portada.BackColor = BlauNit;
            portada.Paint += DibuixarPortada;
            formulari.Controls.Add(portada);
            // Al davant de tot perquè el menú quedi a dalt i la portada a sota
            portada.BringToFront();
        }

        static void DibuixarPortada(object sender, PaintEventArgs e)
        {
            Control panell = (Control)sender;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            int w = panell.ClientSize.Width;
            int h = panell.ClientSize.Height;
            if (w <= 0 || h <= 0) return;

            // Fons amb degradat
            using (LinearGradientBrush degradat = new LinearGradientBrush(new Rectangle(0, 0, w, h), BlauFosc, BlauNit, LinearGradientMode.Vertical))
            {
                g.FillRectangle(degradat, 0, 0, w, h);
            }

            // Decoració: un radar a la dreta
            float cx = w * 0.78f;
            float cy = h * 0.5f;
            using (Pen anell = new Pen(Color.FromArgb(28, 56, 90), 1))
            {
                for (int r = 60; r <= 300; r = r + 60)
                {
                    g.DrawEllipse(anell, cx - r, cy - r, 2 * r, 2 * r);
                }
                g.DrawLine(anell, cx - 300, cy, cx + 300, cy);
                g.DrawLine(anell, cx, cy - 300, cx, cy + 300);
            }
            using (SolidBrush escombrat = new SolidBrush(Color.FromArgb(40, 46, 204, 113)))
            {
                g.FillPie(escombrat, cx - 300, cy - 300, 600, 600, -60, 40);
            }
            using (SolidBrush punt = new SolidBrush(Ambre))
            {
                g.FillEllipse(punt, cx + 90, cy - 130, 7, 7);
                g.FillEllipse(punt, cx - 170, cy + 60, 7, 7);
                g.FillEllipse(punt, cx + 40, cy + 170, 7, 7);
            }

            // Títols
            float x = 60;
            using (Font fontPetita = new Font(FONT, 10f, FontStyle.Bold))
            using (Font fontTitol = new Font(FONT, 26f, FontStyle.Bold))
            using (Font fontSubtitol = new Font(FONT, 12f))
            using (SolidBrush ambre = new SolidBrush(Ambre))
            using (SolidBrush blanc = new SolidBrush(Color.White))
            using (SolidBrush clar = new SolidBrush(TextClar))
            {
                g.DrawString("CENTRE DE CONTROL AERI", fontPetita, ambre, x, 50);
                g.DrawString("Simulador de trànsit aeri", fontTitol, blanc, x - 3, 72);
                g.DrawString("Gestiona vols, companyies i conflictes des d'un sol lloc.", fontSubtitol, clar, x, 124);
            }

            // Passos a seguir (targetes informatives)
            string[] titols = { "Carrega els vols", "Afegeix les companyies", "Defineix els paràmetres", "Comença la simulació" };
            string[] textos = {
                "Menú OPCIONS  ›  Introduir LLISTA  o  NOU FLIGHT PLAN",
                "Menú OPCIONS  ›  Introduir COMPANYIA",
                "Menú OPCIONS  ›  D_Seguretat / T_Cicle",
                "Menú OPCIONS  ›  Simular" };

            float y = 180;
            using (Font fontNumero = new Font(FONT, 12f, FontStyle.Bold))
            using (Font fontPas = new Font(FONT, 11f, FontStyle.Bold))
            using (Font fontText = new Font(FONT, 9.5f))
            using (SolidBrush fonsTargeta = new SolidBrush(Color.FromArgb(31, 54, 86)))
            using (SolidBrush ambre = new SolidBrush(Ambre))
            using (SolidBrush blauFosc = new SolidBrush(BlauFosc))
            using (SolidBrush blanc = new SolidBrush(Color.White))
            using (SolidBrush clar = new SolidBrush(TextClar))
            {
                for (int i = 0; i < titols.Length; i++)
                {
                    using (GraphicsPath forma = RectangleArrodonit(x, y, 440, 62, 10))
                    {
                        g.FillPath(fonsTargeta, forma);
                    }
                    g.FillEllipse(ambre, x + 16, y + 15, 32, 32);
                    string numero = (i + 1).ToString();
                    SizeF midaNumero = g.MeasureString(numero, fontNumero);
                    g.DrawString(numero, fontNumero, blauFosc, x + 32 - midaNumero.Width / 2, y + 31 - midaNumero.Height / 2);
                    g.DrawString(titols[i], fontPas, blanc, x + 62, y + 10);
                    g.DrawString(textos[i], fontText, clar, x + 62, y + 34);
                    y = y + 74;
                }
            }
        }

        // Camí amb forma de rectangle amb les cantonades arrodonides
        public static GraphicsPath RectangleArrodonit(float x, float y, float ample, float alt, float radi)
        {
            float d = radi * 2;
            GraphicsPath cami = new GraphicsPath();
            cami.AddArc(x, y, d, d, 180, 90);
            cami.AddArc(x + ample - d, y, d, d, 270, 90);
            cami.AddArc(x + ample - d, y + alt - d, d, d, 0, 90);
            cami.AddArc(x, y + alt - d, d, d, 90, 90);
            cami.CloseFigure();
            return cami;
        }

        // Panell que es dibuixa sense parpellejar (doble memòria)
        public class PanellDoble : Panel
        {
            public PanellDoble()
            {
                DoubleBuffered = true;
                ResizeRedraw = true;
            }
        }
    }
}

// ###########################################################################
// ##   FINAL CODI CLAUDE  -  INTERFÍCIE MÉS BONICA                         ##
// ###########################################################################
