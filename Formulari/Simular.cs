using FlightLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Formulari
{
    public partial class Simular : Form
    {
        FlightPlanList miLista;
        FlightPlanList listaOriginal;
        int temps_cicle;
        double distancia_seguretat;

        // Picture boxes per representar els avions
        PictureBox[] vuelos;
        bool MoureAutomatic = false;
        Timer timerAutomatic;
        List<CanviVelocitat> canvis = new List<CanviVelocitat>();
        bool modoDesvio = false;
        FlightPlan vueloEnEdicion = null;
        
        public Simular()
        {
            InitializeComponent();
            panelSimular.ClientSize = new Size(600, 600);
            timerAutomatic = new Timer();
            timerAutomatic.Interval = 250; // 250 ms entre movimientos 
            timerAutomatic.Tick += timerAutomatic_Tick;
            panelSimular.MouseClick += panelSimular_MouseClick;

            // ===== INICI CODI CLAUDE: INTERFÍCIE MÉS BONICA =====
            Tema.Aplicar(this);
            AplicarDissenySimulador();   // està al fitxer SimularDisseny.cs
            // ===== FINAL CODI CLAUDE: INTERFÍCIE MÉS BONICA =====
        }

        private void MoureAvions()
        {      
            miLista.Mover(temps_cicle);
            int i = 0;
            while (i < miLista.GetNumber())
            {
                FlightPlan f = miLista.GetFlightPlan(i);
                Position pos = f.GetCurrentPosition();
                ColocarAvio(vuelos[i], pos);
                i = i + 1;
            }

            VerificarConflictosActuales();

            panelSimular.Invalidate();
        }

        private void VerificarConflictosActuales()
        {
            bool alerta = false;

            //Comprobamos distancias entre todos los aviones
            for (int i = 0; i < miLista.GetNumber(); i++)
            {
                for (int j = i + 1; j < miLista.GetNumber(); j++)
                {
                    Position posA = miLista.GetFlightPlan(i).GetCurrentPosition();
                    Position posB = miLista.GetFlightPlan(j).GetCurrentPosition();

                    // Distancia
                    double difX = posA.GetX() - posB.GetX();
                    double difY = posA.GetY() - posB.GetY();
                    double distancia = Math.Sqrt((difX * difX) + (difY * difY));

                    if (distancia < 2*distancia_seguretat)
                    {
                        alerta = true;
                    }
                }
            }

            // Acción visual
            if (alerta)
            {
                lblAlerta.Text = "¡Peligro! Distancia de seguridad infringida.";
                lblAlerta.ForeColor = Color.Red;
            }

            else
            {
                lblAlerta.Text = "Separación segura.";
                lblAlerta.ForeColor = Color.Green;
            }


        }
        private void timerAutomatic_Tick(object sender, EventArgs e)
        {
            MoureAvions();
        }
        public void SetData(FlightPlanList f, int c, double d)
        {
            listaOriginal = f;
            miLista = CrearCopia(listaOriginal);
            temps_cicle = c;
            distancia_seguretat = d;
        }

        /// Treballarem amb una còpia del Flight Plan original així podem reinicial la simulació amb les dades originals
        private FlightPlanList CrearCopia(FlightPlanList original)
        {
            FlightPlanList copia = new FlightPlanList();
            for (int i = 0; i < original.GetNumber(); i++)
            {
                FlightPlan f = original.GetFlightPlan(i);
                FlightPlan nuevo = new FlightPlan(f.GetID(), f.GetCompany(), f.GetCurrentPosition().GetX(), f.GetCurrentPosition().GetY(), f.GetFinalPosition().GetX(), f.GetFinalPosition().GetY(), f.GetVelocidad());
                copia.AddFlightPlan(nuevo);
            }
            return copia;
        }
        double escala = 6;
        private float ToPixels(double coord)
        {
            return (float)(coord * escala);
        }

        private void ColocarAvio(PictureBox p, Position pos)
        {
            // ===== INICI CODI CLAUDE: INTERFÍCIE MÉS BONICA =====
            // S'hi suma margeRadar perquè ara el radar té un marge al voltant
            // (abans: sense el "+ margeRadar")
            p.Location = new Point((int)Math.Round(ToPixels(pos.GetX())) - p.Width / 2 + margeRadar,
                          (int)Math.Round(ToPixels(pos.GetY())) - p.Height / 2 + margeRadar);
            // Gira la icona de l'avió cap on va
            ActualitzarIconaAvio(p);
            // ===== FINAL CODI CLAUDE: INTERFÍCIE MÉS BONICA =====
        }

        private void ComprovarConflicteInicial()
        {
            int n = miLista.GetNumber();
            int numConflictes = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = i + 1; j < n; j++)
                {
                    FlightPlan a = miLista.GetFlightPlan(i);
                    FlightPlan b = miLista.GetFlightPlan(j);
                    if (a.PreverConflictos(b, distancia_seguretat))
                    {
                        numConflictes++;
                    }
                }
            }

            if (numConflictes > 0)
            {
                DialogResult resposta = MessageBox.Show("es preveuen " + numConflictes + " conflictes" + "\n" +
                    "Vols veure el canvi de velocitat/s proposat/s?", "Conflictes", MessageBoxButtons.YesNo);
                if (resposta == DialogResult.Yes)
                {
                    double[] velocidadesOriginales = new double[n];
                    for (int k = 0; k < n; k++)
                    {
                        velocidadesOriginales[k] = miLista.GetFlightPlan(k).GetVelocidad();
                    }

                    // 2. Intentamos resolver los conflictos en cascada con un límite de iteraciones
                    bool cambioRealizado = true;
                    int iteraciones = 0;
                    int maxIteraciones = 15;

                    while (cambioRealizado && iteraciones < maxIteraciones)
                    {
                        cambioRealizado = false;

                        for (int i = 0; i < n; i++)
                        {
                            for (int j = i + 1; j < n; j++)
                            {
                                FlightPlan a = miLista.GetFlightPlan(i);
                                FlightPlan b = miLista.GetFlightPlan(j);

                                if (a.PreverConflictos(b, distancia_seguretat))
                                {
                                    double velAntesA = a.GetVelocidad();
                                    double velAntesB = b.GetVelocidad();

                                    a.ResoldreConflicte(b, distancia_seguretat);

                                    // Evitamos que la velocidad se degrade hacia 0 tras varias pasadas
                                    if (a.GetVelocidad() < 5.0) a.SetVelocidad(velAntesA);
                                    if (b.GetVelocidad() < 5.0) b.SetVelocidad(velAntesB);

                                    if (a.GetVelocidad() != velAntesA || b.GetVelocidad() != velAntesB)
                                    {
                                        cambioRealizado = true;
                                    }
                                }
                            }
                        }
                        iteraciones++;
                    }

                    // 3. Comprobamos fríamente si siguen quedando conflictos irresolubles
                    int conflictosRestantes = 0;
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = i + 1; j < n; j++)
                        {
                            if (miLista.GetFlightPlan(i).PreverConflictos(miLista.GetFlightPlan(j), distancia_seguretat))
                            {
                                conflictosRestantes++;
                            }
                        }
                    }

                    if (conflictosRestantes > 0)
                    {
                        MessageBox.Show(
                            "Atenció: No s'han pogut resoldre tots els conflictes canviant la velocitat.\n" +
                            "Encara queden " + conflictosRestantes + " conflicte/s sense solució possible.",
                            "Conflictes irresolubles",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }

                    // 4. Recogemos los vuelos que sí tienen una propuesta de cambio válida
                    FlightPlanList llistaconflictes = new FlightPlanList();
                    List<double> velocitatsinicials = new List<double>();

                    for (int k = 0; k < n; k++)
                    {
                        FlightPlan vuelo = miLista.GetFlightPlan(k);
                        if (vuelo.GetVelocidad() != velocidadesOriginales[k])
                        {
                            llistaconflictes.AddFlightPlan(vuelo);
                            velocitatsinicials.Add(velocidadesOriginales[k]);
                        }
                    }

                    // 5. Solo abrimos el DataGridView si hay alguna propuesta que mostrar
                    if (llistaconflictes.GetNumber() > 0)
                    {
                        datagrid form = new datagrid();
                        form.TomaInfo(llistaconflictes, velocitatsinicials);
                        form.ShowDialog();
                    }
                }
            }
        }

        private void Simular_Load(object sender, EventArgs e)
        {
            panelSimular.Size = new Size(600, 600);

            ComprovarConflicteInicial();

            //final primera part fase 11

            vuelos = new PictureBox[miLista.GetNumber()];
            int i = 0;
            while (i < miLista.GetNumber())
            {
                // Per represetnar el vol a la posició i
                PictureBox p = new PictureBox();
                FlightPlan f = miLista.GetFlightPlan(i);

                // Configurar el picture box
                p.Width = 10;
                p.Height = 10;
                ///p.ClientSize = new Size(10, 10);

                // Ubicació
                Position pos = f.GetCurrentPosition();

                // Ubicar el PictureBox  (es resta 10 (que es el tamany) i dividit entre 2 perquè quedi centrat)
                ColocarAvio(p, pos);

                // Ajustar el tamany de la imatge a 10x10
                /// p.SizeMode = PictureBoxSizeMode.StretchImage;

                p.Size = new Size(10, 10);
                p.BackColor = Color.Red;

                // Afegir la imatge de l'avió HA DE ESTAR A LA CARPETA DE LA SOLUCIÓ
                ///Bitmap imatge = new Bitmap("avio2.png");
                ///p.Image = (Image)imatge;

                p.Tag = i;
                p.Click += new System.EventHandler(this.ShowFlightInfo);

                panelSimular.Controls.Add(p);
                vuelos[i] = p;

                i = i + 1;
            }
        }


        //final segona part fase 11
        private void ShowFlightInfo(object sender, EventArgs e)
        {
            PictureBox p = (PictureBox)sender;
            int i = (int)p.Tag;
            InfoAvio f = new InfoAvio();
            f.setFlightPlan(miLista.GetFlightPlan(i));
            f.setCanvis(canvis);
            f.ShowDialog();
        }

        private void buttonMoure_Click(object sender, EventArgs e)
        {
            MoureAvions();
        }
        private void buttonAutomatic_Click(object sender, EventArgs e)
        {
            MoureAutomatic = !MoureAutomatic;
            timerAutomatic.Enabled = MoureAutomatic;
        }


        private void panelSimular_Paint(object sender, PaintEventArgs e)
        {
            if (miLista == null) return;

            // ===== INICI CODI CLAUDE: INTERFÍCIE MÉS BONICA =====
            // Fons del radar (quadrícula, cercles, destinacions...)
            DibuixarFonsRadar(e.Graphics);
            // ===== FINAL CODI CLAUDE: INTERFÍCIE MÉS BONICA =====

            // Calculamos los conflictos
            int numAviones = miLista.GetNumber();
            bool[] dibujadoEnConflicto = new bool[numAviones];

            for (int i = 0; i < numAviones; i++)
            {
                for (int j = i + 1; j < numAviones; j++)
                {
                    Position posA = miLista.GetFlightPlan(i).GetCurrentPosition();
                    Position posB = miLista.GetFlightPlan(j).GetCurrentPosition();

                    double difX = posA.GetX() - posB.GetX();
                    double difY = posA.GetY() - posB.GetY();
                    double distancia = Math.Sqrt((difX * difX) + (difY * difY));

                    if (distancia < 2 * distancia_seguretat)
                    {
                        dibujadoEnConflicto[i] = true;
                        dibujadoEnConflicto[j] = true;
                    }
                }
            }

            // Dibujamos las trayectorias y las elipses
            // ===== INICI CODI CLAUDE: INTERFÍCIE MÉS BONICA =====
            // Només s'han canviat els COLORS perquè es vegin bé sobre el radar fosc.
            // Abans: ruta Red, elipse Blue, conflicte Red / (100,255,0,0),
            //        lletra Arial negra, punts Green i Blue
            using (Pen penLinia = new Pen(Color.FromArgb(170, 0, 190, 255), 2))
            using (Pen penElipseNormal = new Pen(Color.FromArgb(120, 120, 190, 255), 1))
            using (Pen penElipseConflicto = new Pen(Color.FromArgb(255, 80, 80), 2)) // Borde rojo grueso
            using (Brush brushConflicto = new SolidBrush(Color.FromArgb(70, 255, 60, 60))) // Rojo semitransparente
            using (Font fontID = new Font(Tema.FONT, 8, FontStyle.Bold))
            using (Brush brushID = new SolidBrush(Color.FromArgb(230, 238, 247)))
            // Per dibuixar els punts per canviar la trajectòria, si estem en mode desviament
            using (Brush brushVerde = new SolidBrush(Color.FromArgb(46, 204, 113)))
            using (Brush brushAzul = new SolidBrush(Color.FromArgb(52, 152, 255)))
            // ===== FINAL CODI CLAUDE: INTERFÍCIE MÉS BONICA =====
            {
                float r = ToPixels(distancia_seguretat);

                for (int i = 0; i < numAviones; i++)
                {
                    FlightPlan f = miLista.GetFlightPlan(i);
                    Position pos = f.GetCurrentPosition();
                    float px = ToPixels(pos.GetX());
                    float py = ToPixels(pos.GetY());

                    // Trayectoria: posición actual -> puntos pendientes -> destino
                    List<Position> tray = f.GetTrayectoria();
                    for (int k = 0; k < tray.Count - 1; k++)
                    {
                        e.Graphics.DrawLine(penLinia,
                            ToPixels(tray[k].GetX()), ToPixels(tray[k].GetY()),
                            ToPixels(tray[k + 1].GetX()), ToPixels(tray[k + 1].GetY()));
                    }

                    // Puntos del desvío: verde el primero de cada desvío, azul el resto
                    List<Position> ruta = f.GetRuta();
                    List<bool> verde = f.GetRutaVerde();
                    for (int k = f.GetIndiceRuta(); k < ruta.Count; k++)
                    {
                        Brush brushPunto = verde[k] ? brushVerde : brushAzul;
                        e.Graphics.FillEllipse(brushPunto, ToPixels(ruta[k].GetX()) - 5, ToPixels(ruta[k].GetY()) - 5, 10, 10);
                    }

                    // Elipse de seguridad
                    if (dibujadoEnConflicto[i])
                    {
                        e.Graphics.FillEllipse(brushConflicto, px - r, py - r, 2 * r, 2 * r);
                        e.Graphics.DrawEllipse(penElipseConflicto, px - r, py - r, 2 * r, 2 * r);
                    }
                    else
                    {
                        e.Graphics.DrawEllipse(penElipseNormal, px - r, py - r, 2 * r, 2 * r);
                    }

                    // ID del vuelo
                    // CLAUDE (interfície): text una mica més separat perquè l'avió és més gran (abans: px + 8, py - 18)
                    e.Graphics.DrawString(f.GetID(), fontID, brushID, px + 12, py - 22);
                }
            }
        }

        private void buttonDades_Click(object sender, EventArgs e)
        {
            Dades form = new Dades();
            form.TomaLista(miLista);
            form.ShowDialog();
        }

        private void PredecirButton_Click(object sender, EventArgs e)
        {
            int numAviones = miLista.GetNumber();
            if (numAviones < 2) return;

            // Creamos una simulacion "fantasma" de todos los aviones para predecir conflictos futuros
            FlightPlan[] copia = new FlightPlan[numAviones];
            for (int i = 0; i < numAviones; i++)
            {
                FlightPlan original = miLista.GetFlightPlan(i);

                // Creamos un clon en su posición actual
                copia[i] = new FlightPlan(
                    original.GetID(),
                    original.GetCompany(),
                    original.GetCurrentPosition().GetX(),
                    original.GetCurrentPosition().GetY(),
                    original.GetFinalPosition().GetX(),
                    original.GetFinalPosition().GetY(),
                    original.GetVelocidad()
                );
            }

            bool conflictoEncontrado = false;
            int maxIteraciones = 5000;
            int iteracion = 0;

            // Iniciamos la simulacion fantasma
            while (AlgunAvionEnRuta(copia) && !conflictoEncontrado && iteracion < maxIteraciones)
            {
                for (int i = 0; i < numAviones; i++)
                {
                    if (!copia[i].HasArrived())
                    {
                        copia[i].Mover(temps_cicle);
                    }
                }

                // Comprobamos conflictos solo entre aviones que siguen volando
                for (int i = 0; i < numAviones; i++)
                {
                    if (copia[i].HasArrived()) continue;

                    for (int j = i + 1; j < numAviones; j++)
                    {
                        if (copia[j].HasArrived()) continue;

                        if (copia[i].Conflicto(copia[j], distancia_seguretat))
                        {
                            conflictoEncontrado = true;
                        }
                    }
                }
                iteracion++;
            }

            if (conflictoEncontrado)
            {
                MessageBox.Show("¡ALERTA! Se prevé un conflicto en las trayectorias", "Predicción", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show("Rutas limpias. No se predicen conflictos.", "Predicción", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private bool AlgunAvionEnRuta(FlightPlan[] copia)
        {
            foreach (FlightPlan f in copia)
            {
                if (!f.HasArrived()) return true; // Si al menos uno no ha llegado, seguimos
            }
            return false; // Todos han llegado
        }

        private void Restart_Click(object sender, EventArgs e)
        {
            ///para el mode automàtic si estava iniciat
            MoureAutomatic = false;
            timerAutomatic.Enabled = false;

            ///recol·locar els picturebox a la posició inicial
            for (int i = 0; i < miLista.GetNumber(); i++)
            {
                FlightPlan f = miLista.GetFlightPlan(i);
                f.Reestart();
                Position pos = f.GetCurrentPosition();
                ColocarAvio(vuelos[i], pos);
            }
            VerificarConflictosActuales();
            panelSimular.Invalidate();
        }

        private void buttonGuardarFlights_Click(object sender, EventArgs e)
        {
            string nombreArchivo = nomfitxerBOX.Text;
            int resultado = miLista.escrivirListaFichero(nombreArchivo);
            if (resultado == 0)
            {
                MessageBox.Show("Datos guardados correctamente.");
            }
            else if (resultado == -1)
            {
                MessageBox.Show("Error: No se encontró el archivo.");
            }
            else if (resultado == -2)
            {
                MessageBox.Show("Error: Formato incorrecto en el archivo.");
            }
        }

        private void buttonRetroceder_Click(object sender, EventArgs e)
        {
            // Pausamos el modo automático si estaba activo
            if (MoureAutomatic)
            {
                MoureAutomatic = false;
                timerAutomatic.Enabled = false;
            }

            bool seHaRetrocedido = false;

            for (int i = 0; i < miLista.GetNumber(); i++)
            {
                FlightPlan f = miLista.GetFlightPlan(i);
                if (f.Retroceder())
                {
                    seHaRetrocedido = true;
                    Position pos = f.GetCurrentPosition();
                    ColocarAvio(vuelos[i], pos);
                }
            }

            if (seHaRetrocedido)
            {
                VerificarConflictosActuales();
                panelSimular.Invalidate();
            }
            else
            {
                MessageBox.Show("No hay pasos anteriores para deshacer.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        
        /// BUTTON PER ESCRIURE ELS CANVIS
        private void button1_Click(object sender, EventArgs e)
        {
            // ###################################################################
            // ##  INICI CODI CLAUDE: PROCÉS PDF                                ##
            // ###################################################################
            // Abans aquest botó escrivia "canvi_velocitat.txt". Ara crea un
            // informe PDF (el codi que el dibuixa és al fitxer InformePDF.cs).

            if (canvis.Count == 0)
            {
                MessageBox.Show("Encara no hi ha cap canvi de velocitat registrat.\n" +
                    "Clica sobre un avió, canvia-li la velocitat i torna-ho a provar.",
                    "Informe PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Finestra per triar on es desa (per defecte, a Baixades)
            SaveFileDialog dialeg = new SaveFileDialog();
            dialeg.Title = "Desar l'informe de canvis de velocitat";
            dialeg.Filter = "Document PDF (*.pdf)|*.pdf";
            dialeg.FileName = "canvis_velocitat_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";
            string baixades = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            if (Directory.Exists(baixades))
                dialeg.InitialDirectory = baixades;
            else
                dialeg.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            if (dialeg.ShowDialog() != DialogResult.OK) return;

            try
            {
                InformePDF.Generar(dialeg.FileName, canvis);
            }
            catch (IOException)
            {
                MessageBox.Show("No s'ha pogut desar el PDF. Potser el tens obert en un altre programa.",
                    "Informe PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("No tens permís per desar el PDF en aquesta carpeta.",
                    "Informe PDF", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult resposta = MessageBox.Show("Informe PDF creat correctament:\n" + dialeg.FileName +
                "\n\nVols obrir-lo ara?", "Informe PDF", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (resposta == DialogResult.Yes)
            {
                try
                {
                    System.Diagnostics.Process.Start(dialeg.FileName);
                }
                catch (Exception)
                {
                    MessageBox.Show("No s'ha pogut obrir el PDF automàticament. El trobaràs a:\n" + dialeg.FileName);
                }
            }

            // ---- Codi original (fitxer .txt), substituït pel PDF ----
            // StreamWriter w = null;
            // try
            // {
            //     w = new StreamWriter("canvi_velocitat.txt");
            //     w.WriteLine("Canvis de velocitat");
            //     for (int i=0; i<canvis.Count; i++)
            //     {
            //         CanviVelocitat c = canvis[i];
            //         string id = Convert.ToString(c.GetId());
            //         string velocitatAnterior = Convert.ToString(c.GetVelocitatAnterior());
            //         string velocitatNova = Convert.ToString(c.GetVelocitatNova());
            //         string companyia = Convert.ToString(c.GetCompanyia());
            //         string email = Convert.ToString(c.GetEmail());
            //         string telefon = Convert.ToString(c.GetTelefon());
            //         w.WriteLine("id: {0}, velocitat anterior: {1}, velocitat nova: {2}, companyia: {3}, email: {4}, telefon: {5}", id,velocitatAnterior ,velocitatNova, companyia, email, telefon);
            //     }
            //     w.Close();
            //     MessageBox.Show("fitxer creat correctament");
            // }
            // catch (FileNotFoundException)
            // {
            //     MessageBox.Show("No s'ha trobat un arxiu amb aquest nom");
            // }
            // catch (FormatException)
            // {
            //     MessageBox.Show("Error de format");
            // }
            // ###################################################################
            // ##  FINAL CODI CLAUDE: PROCÉS PDF                                ##
            // ###################################################################
        }

        ///MILLORA V3 AMB AJUDA

        private double FromPixels(int px)
        {
            // CLAUDE (interfície): es resta el marge del radar (abans: return px / escala;)
            return (px - margeRadar) / escala;
        }

        // Distancia de un punto (px,py) a un segmento a-b, y el punto del segmento más cercano
        private double DistanciaASegmento(double px, double py, Position a, Position b, out Position proyeccion)
        {
            double dx = b.GetX() - a.GetX();
            double dy = b.GetY() - a.GetY();
            double largo2 = dx * dx + dy * dy;
            double t = 0;
            if (largo2 > 0)
            {
                t = ((px - a.GetX()) * dx + (py - a.GetY()) * dy) / largo2;
                if (t < 0) t = 0;
                if (t > 1) t = 1;
            }
            double qx = a.GetX() + t * dx;
            double qy = a.GetY() + t * dy;
            proyeccion = new Position(qx, qy);
            return Math.Sqrt((px - qx) * (px - qx) + (py - qy) * (py - qy));
        }

        // Busca si (mx,my) cae sobre la trayectoria de algún vuelo (tolerancia 6 píxeles)
        private bool BuscarTrayectoria(double mx, double my, out FlightPlan vuelo, out int tramo, out Position punto)
        {
            vuelo = null;
            tramo = 0;
            punto = null;
            double mejor = 6 / escala;

            for (int i = 0; i < miLista.GetNumber(); i++)
            {
                FlightPlan f = miLista.GetFlightPlan(i);
                if (f.HasArrived()) continue;

                List<Position> tray = f.GetTrayectoria();
                for (int k = 0; k < tray.Count - 1; k++)
                {
                    Position proy;
                    double d = DistanciaASegmento(mx, my, tray[k], tray[k + 1], out proy);
                    if (d < mejor)
                    {
                        mejor = d;
                        vuelo = f;
                        tramo = k;
                        punto = proy;
                    }
                }
            }
            return vuelo != null;
        }

        private void panelSimular_MouseClick(object sender, MouseEventArgs e)
        {
            if (!modoDesvio) return;

            double mx = FromPixels(e.X);
            double my = FromPixels(e.Y);

            if (vueloEnEdicion == null)
            {
                // Primer clic: tiene que caer sobre una línea de trayectoria -> punto verde
                FlightPlan vuelo;
                int tramo;
                Position punto;
                if (BuscarTrayectoria(mx, my, out vuelo, out tramo, out punto))
                {
                    vuelo.IniciarDesvio(punto, tramo);
                    vueloEnEdicion = vuelo;
                }
            }
            else
            {
                // Siguientes clics: puntos azules, en orden de clic
                vueloEnEdicion.AnadirPuntoAzul(new Position(mx, my));
            }
            panelSimular.Invalidate();
        }

        private void buttonDesviar_Click(object sender, EventArgs e)
        {
            modoDesvio = !modoDesvio;
            vueloEnEdicion = null;

            if (modoDesvio)
            {
                MoureAutomatic = false;              // pausamos para poder hacer clic con calma
                timerAutomatic.Enabled = false;
                buttonDesviar.Text = "Terminar desvío";
                panelSimular.Cursor = Cursors.Cross;
            }
            else
            {
                buttonDesviar.Text = "Desviar vuelo";
                panelSimular.Cursor = Cursors.Default;
            }
        }

        private void buttonBorrarDesvio_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < miLista.GetNumber(); i++)
                miLista.GetFlightPlan(i).LimpiarRuta();
            vueloEnEdicion = null;
            panelSimular.Invalidate();
        }
    }

}