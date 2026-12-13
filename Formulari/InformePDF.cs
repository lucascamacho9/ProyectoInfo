// ###########################################################################
// ##                                                                       ##
// ##   INICI CODI CLAUDE  -  PROCÉS PDF                                    ##
// ##   (tot aquest fitxer és nou, l'ha fet Claude)                         ##
// ##                                                                       ##
// ###########################################################################
//
// Crea un informe en PDF amb els canvis de velocitat que s'han fet
// durant la simulació (abans es guardaven en un fitxer .txt).
//
// No fa servir cap llibreria externa (ni NuGet ni res a instal·lar):
// el PDF s'escriu "a mà". Un PDF per dins és text amb ordres de dibuix
// (rectangles, línies, textos...) i una taula final que diu a quin byte
// comença cada objecte. Les lletres són Helvetica, una font que porten
// tots els lectors de PDF.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;

namespace Formulari
{
    public class InformePDF
    {
        // Mida d'un full A4 en punts (1 punt = 1/72 de polzada)
        const float AMPLE = 595;
        const float ALT = 842;
        const float MARGE = 40;

        // Alçada de cada fila de la taula i files que caben a cada pàgina
        const float ALT_FILA = 38;
        const int FILES_PRIMERA_PAGINA = 13;
        const int FILES_ALTRES_PAGINES = 18;

        // Amplada de cada columna de la taula (suma = 515 = AMPLE - 2*MARGE)
        static readonly float[] AMPLES_COLUMNES = { 24, 62, 150, 58, 58, 73, 90 };

        // Colors de l'informe (els mateixos que la interfície nova)
        static readonly Color colorBlauFosc = Color.FromArgb(15, 27, 45);
        static readonly Color colorAmbre = Color.FromArgb(242, 169, 0);
        static readonly Color colorBlauClar = Color.FromArgb(159, 184, 214);
        static readonly Color colorText = Color.FromArgb(27, 36, 48);
        static readonly Color colorGris = Color.FromArgb(91, 104, 120);
        static readonly Color colorFons = Color.FromArgb(243, 246, 251);
        static readonly Color colorFilaParell = Color.FromArgb(247, 249, 252);
        static readonly Color colorLinia = Color.FromArgb(225, 230, 238);
        static readonly Color colorVerd = Color.FromArgb(30, 142, 90);
        static readonly Color colorVermell = Color.FromArgb(192, 57, 43);
        static readonly Color colorBlau = Color.FromArgb(46, 134, 222);
        static readonly Color colorBarraGris = Color.FromArgb(184, 196, 212);

        // Amplada de cada lletra de la Helvetica (de l'espai ' ' fins a '~'),
        // en mil·lèsimes de la mida de la lletra. Serveix per saber quant
        // ocupa un text i així poder-lo alinear a la dreta o retallar-lo.
        static readonly int[] AMPLADES_NORMAL = {
            278, 278, 355, 556, 556, 889, 667, 191, 333, 333, 389, 584, 278, 333, 278, 278,
            556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 278, 278, 584, 584, 584, 556,
            1015, 667, 667, 722, 722, 667, 611, 778, 722, 278, 500, 667, 556, 833, 722, 778,
            667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 278, 278, 278, 469, 556,
            333, 556, 556, 500, 556, 556, 278, 556, 556, 222, 222, 500, 222, 833, 556, 556,
            556, 556, 333, 500, 278, 556, 500, 722, 500, 500, 500, 334, 260, 334, 584 };

        static readonly int[] AMPLADES_NEGRETA = {
            278, 333, 474, 556, 556, 889, 722, 238, 333, 333, 389, 584, 278, 333, 278, 278,
            556, 556, 556, 556, 556, 556, 556, 556, 556, 556, 333, 333, 584, 584, 584, 611,
            975, 722, 722, 722, 722, 667, 611, 778, 722, 278, 556, 722, 611, 833, 722, 778,
            667, 778, 722, 667, 611, 722, 667, 944, 667, 667, 611, 333, 278, 333, 584, 556,
            333, 556, 611, 556, 611, 556, 333, 611, 611, 278, 278, 556, 278, 889, 611, 611,
            611, 611, 389, 556, 333, 611, 556, 778, 556, 556, 500, 389, 280, 389, 584 };

        // Ordres de dibuix de la pàgina que s'està fent
        StringBuilder pagina;


        // =====================================================================
        // MÈTODE PRINCIPAL: és l'únic que es crida des del formulari Simular
        // =====================================================================
        public static void Generar(string ruta, List<CanviVelocitat> canvis)
        {
            InformePDF informe = new InformePDF();
            List<string> pagines = informe.DibuixarPagines(canvis);
            informe.EscriureFitxer(ruta, pagines);
        }


        // Dibuixa totes les pàgines i retorna les ordres de dibuix de cadascuna
        List<string> DibuixarPagines(List<CanviVelocitat> canvis)
        {
            List<string> pagines = new List<string>();
            DateTime ara = DateTime.Now;

            // Dades per a les targetes del resum
            int increments = 0;
            int reduccions = 0;
            List<string> volsAfectats = new List<string>();
            double velocitatMaxima = 0;
            for (int i = 0; i < canvis.Count; i++)
            {
                CanviVelocitat c = canvis[i];
                if (c.GetVelocitatNova() > c.GetVelocitatAnterior()) increments++;
                if (c.GetVelocitatNova() < c.GetVelocitatAnterior()) reduccions++;
                if (!volsAfectats.Contains(c.GetId())) volsAfectats.Add(c.GetId());
                if (c.GetVelocitatAnterior() > velocitatMaxima) velocitatMaxima = c.GetVelocitatAnterior();
                if (c.GetVelocitatNova() > velocitatMaxima) velocitatMaxima = c.GetVelocitatNova();
            }
            if (velocitatMaxima <= 0) velocitatMaxima = 1;

            // Quantes pàgines hi haurà (per escriure "Pàgina 1 de 3")
            int totalPagines = 1;
            int filesQueFalten = canvis.Count - FILES_PRIMERA_PAGINA;
            while (filesQueFalten > 0)
            {
                totalPagines++;
                filesQueFalten = filesQueFalten - FILES_ALTRES_PAGINES;
            }

            int fila = 0;
            int numPagina = 0;
            while (numPagina == 0 || fila < canvis.Count)
            {
                pagina = new StringBuilder();
                float y;
                int maxFiles;

                if (numPagina == 0)
                {
                    // Primera pàgina: capçalera gran + resum + títol de la taula
                    DibuixarCapcalera(ara);
                    DibuixarResum(canvis.Count, volsAfectats.Count, increments, reduccions);
                    DibuixarTitolSeccio();
                    y = 256;
                    maxFiles = FILES_PRIMERA_PAGINA;
                }
                else
                {
                    // Pàgines següents: capçalera petita
                    DibuixarCapcaleraPetita(ara);
                    y = 74;
                    maxFiles = FILES_ALTRES_PAGINES;
                }

                DibuixarCapcaleraTaula(y);
                y = y + 26;

                int filesDibuixades = 0;
                while (fila < canvis.Count && filesDibuixades < maxFiles)
                {
                    DibuixarFila(canvis[fila], fila, y, velocitatMaxima);
                    y = y + ALT_FILA;
                    fila++;
                    filesDibuixades++;
                }

                DibuixarPeu(numPagina + 1, totalPagines, ara);
                pagines.Add(pagina.ToString());
                numPagina++;
            }
            return pagines;
        }


        // ----------------------- PARTS DE L'INFORME -------------------------

        void DibuixarCapcalera(DateTime ara)
        {
            Rect(0, 0, AMPLE, 110, colorBlauFosc);
            Rect(0, 110, AMPLE, 4, colorAmbre);

            Text(MARGE, 38, "CENTRE DE CONTROL AERI", true, 9, colorAmbre);
            Text(MARGE, 68, "Informe de canvis de velocitat", true, 22, Color.White);
            Text(MARGE, 90, "Simulador de trànsit aeri  ·  Projecte Informàtica 2", false, 10, colorBlauClar);

            TextDreta(AMPLE - MARGE, 62, "Data: " + ara.ToString("dd/MM/yyyy"), true, 10, Color.White);
            TextDreta(AMPLE - MARGE, 80, "Hora: " + ara.ToString("HH:mm"), false, 10, colorBlauClar);
        }

        void DibuixarCapcaleraPetita(DateTime ara)
        {
            Rect(0, 0, AMPLE, 50, colorBlauFosc);
            Rect(0, 50, AMPLE, 3, colorAmbre);
            Text(MARGE, 31, "Informe de canvis de velocitat", true, 13, Color.White);
            TextDreta(AMPLE - MARGE, 31, ara.ToString("dd/MM/yyyy  HH:mm"), false, 9, colorBlauClar);
        }

        // Quatre targetes amb els números més importants
        void DibuixarResum(int numCanvis, int numVols, int increments, int reduccions)
        {
            float separacio = 12;
            float ampleTargeta = (AMPLE - 2 * MARGE - 3 * separacio) / 4;
            float y = 136;
            float x = MARGE;

            Targeta(x, y, ampleTargeta, numCanvis.ToString(), "Canvis registrats", colorBlauFosc);
            x = x + ampleTargeta + separacio;
            Targeta(x, y, ampleTargeta, numVols.ToString(), "Vols afectats", colorBlau);
            x = x + ampleTargeta + separacio;
            Targeta(x, y, ampleTargeta, increments.ToString(), "Augments de velocitat", colorVerd);
            x = x + ampleTargeta + separacio;
            Targeta(x, y, ampleTargeta, reduccions.ToString(), "Reduccions de velocitat", colorVermell);
        }

        void Targeta(float x, float y, float ample, string valor, string etiqueta, Color color)
        {
            Rect(x, y, ample, 62, colorFons);
            Rect(x, y, 4, 62, color);
            Text(x + 16, y + 31, valor, true, 20, color);
            Text(x + 16, y + 49, etiqueta, false, 8.5f, colorGris);
        }

        // Títol "Detall dels canvis" i la llegenda de símbols a la dreta
        void DibuixarTitolSeccio()
        {
            Text(MARGE, 232, "Detall dels canvis", true, 13, colorBlauFosc);

            // Calculem què ocupa la llegenda per posar-la tocant al marge dret
            float ampleLlegenda = 11 + AmpladaText("Augment", false, 8) + 14
                                + 11 + AmpladaText("Reducció", false, 8) + 14
                                + 18 + AmpladaText("Abans", false, 8) + 14
                                + 18 + AmpladaText("Després", false, 8);
            float x = AMPLE - MARGE - ampleLlegenda;
            float y = 232;

            Triangle(x + 4, y - 3, 7, true, colorVerd);
            Text(x + 11, y, "Augment", false, 8, colorGris);
            x = x + 11 + AmpladaText("Augment", false, 8) + 14;

            Triangle(x + 4, y - 3, 7, false, colorVermell);
            Text(x + 11, y, "Reducció", false, 8, colorGris);
            x = x + 11 + AmpladaText("Reducció", false, 8) + 14;

            Rect(x, y - 6, 14, 5, colorBarraGris);
            Text(x + 18, y, "Abans", false, 8, colorGris);
            x = x + 18 + AmpladaText("Abans", false, 8) + 14;

            Rect(x, y - 6, 14, 5, colorBlau);
            Text(x + 18, y, "Després", false, 8, colorGris);

            Linia(MARGE, 242, AMPLE - MARGE, 242, colorLinia, 1);
        }

        void DibuixarCapcaleraTaula(float y)
        {
            float[] x = PosicionsColumnes();
            Rect(MARGE, y, AMPLE - 2 * MARGE, 26, colorBlauFosc);

            float baseLinia = y + 17;
            Text(x[0] + 8, baseLinia, "#", true, 8.5f, Color.White);
            Text(x[1] + 8, baseLinia, "Vol", true, 8.5f, Color.White);
            Text(x[2] + 8, baseLinia, "Companyia i contacte", true, 8.5f, Color.White);
            TextDreta(x[3] + AMPLES_COLUMNES[3] - 8, baseLinia, "Anterior", true, 8.5f, Color.White);
            TextDreta(x[4] + AMPLES_COLUMNES[4] - 8, baseLinia, "Nova", true, 8.5f, Color.White);
            TextDreta(x[5] + AMPLES_COLUMNES[5] - 8, baseLinia, "Variació", true, 8.5f, Color.White);
            Text(x[6] + 8, baseLinia, "Comparativa", true, 8.5f, Color.White);
        }

        void DibuixarFila(CanviVelocitat c, int index, float y, double velocitatMaxima)
        {
            float[] x = PosicionsColumnes();

            double anterior = c.GetVelocitatAnterior();
            double nova = c.GetVelocitatNova();
            double diferencia = nova - anterior;

            // Verd si augmenta, vermell si baixa, gris si és igual
            Color colorCanvi = colorGris;
            if (diferencia > 0) colorCanvi = colorVerd;
            if (diferencia < 0) colorCanvi = colorVermell;

            // Fons de la fila (una sí, una no) i línia de sota
            if (index % 2 == 1)
            {
                Rect(MARGE, y, AMPLE - 2 * MARGE, ALT_FILA, colorFilaParell);
            }
            Linia(MARGE, y + ALT_FILA, AMPLE - MARGE, y + ALT_FILA, colorLinia, 0.75f);

            // Columna 0: número de fila
            Text(x[0] + 8, y + 23, (index + 1).ToString(), false, 9, colorGris);

            // Columna 1: identificador del vol
            Text(x[1] + 8, y + 23, Retallar(c.GetId(), AMPLES_COLUMNES[1] - 12, true, 10), true, 10, colorBlauFosc);

            // Columna 2: companyia i, a sota, el correu i el telèfon
            Text(x[2] + 8, y + 16, Retallar(c.GetCompanyia(), AMPLES_COLUMNES[2] - 12, true, 9.5f), true, 9.5f, colorText);
            string contacte = "";
            if (!string.IsNullOrEmpty(c.GetEmail())) contacte = c.GetEmail();
            if (!string.IsNullOrEmpty(c.GetTelefon()))
            {
                if (contacte != "") contacte = contacte + "  ·  ";
                contacte = contacte + c.GetTelefon();
            }
            if (contacte == "") contacte = "Sense dades de contacte";
            Text(x[2] + 8, y + 29, Retallar(contacte, AMPLES_COLUMNES[2] - 12, false, 7.5f), false, 7.5f, colorGris);

            // Columnes 3 i 4: velocitat anterior i nova
            TextDreta(x[3] + AMPLES_COLUMNES[3] - 8, y + 23, FormatVelocitat(anterior), false, 10, colorText);
            TextDreta(x[4] + AMPLES_COLUMNES[4] - 8, y + 23, FormatVelocitat(nova), true, 10, colorCanvi);

            // Columna 5: triangle (puja/baixa), diferència i percentatge
            if (diferencia > 0) Triangle(x[5] + 12, y + 14, 7, true, colorVerd);
            if (diferencia < 0) Triangle(x[5] + 12, y + 14, 7, false, colorVermell);
            string textDiferencia = FormatVelocitat(diferencia);
            if (diferencia > 0) textDiferencia = "+" + textDiferencia;
            TextDreta(x[5] + AMPLES_COLUMNES[5] - 8, y + 17, textDiferencia, true, 9.5f, colorCanvi);
            if (anterior != 0)
            {
                double percentatge = diferencia / anterior * 100;
                string textPercentatge = percentatge.ToString("0.#") + " %";
                if (percentatge > 0) textPercentatge = "+" + textPercentatge;
                TextDreta(x[5] + AMPLES_COLUMNES[5] - 8, y + 29, textPercentatge, false, 7.5f, colorGris);
            }

            // Columna 6: barres per comparar a cop d'ull (gris = abans, blau = després)
            float ampleMaxim = AMPLES_COLUMNES[6] - 16;
            float ampleAbans = (float)(Math.Max(anterior, 0) / velocitatMaxima * ampleMaxim);
            float ampleDespres = (float)(Math.Max(nova, 0) / velocitatMaxima * ampleMaxim);
            Rect(x[6] + 8, y + 12, Math.Max(ampleAbans, 1), 6, colorBarraGris);
            Rect(x[6] + 8, y + 21, Math.Max(ampleDespres, 1), 6, colorBlau);
        }

        void DibuixarPeu(int numPagina, int totalPagines, DateTime ara)
        {
            Linia(MARGE, 804, AMPLE - MARGE, 804, colorLinia, 0.75f);
            Text(MARGE, 820, "Generat automàticament pel simulador de control aeri  ·  " + ara.ToString("dd/MM/yyyy HH:mm"), false, 8, colorGris);
            TextDreta(AMPLE - MARGE, 820, "Pàgina " + numPagina + " de " + totalPagines, false, 8, colorGris);
        }


        // ------------------- EINES DE DIBUIX BÀSIQUES -----------------------
        // Totes reben la "y" mesurada des de dalt del full (com a Windows Forms).
        // El PDF la mesura des de baix, per això es fa ALT - y.

        void Rect(float x, float y, float ample, float alt, Color color)
        {
            pagina.Append(ColorPDF(color) + " rg " + N(x) + " " + N(ALT - y - alt) + " " + N(ample) + " " + N(alt) + " re f\n");
        }

        void Linia(float x1, float y1, float x2, float y2, Color color, float gruix)
        {
            pagina.Append(ColorPDF(color) + " RG " + N(gruix) + " w " + N(x1) + " " + N(ALT - y1) + " m " + N(x2) + " " + N(ALT - y2) + " l S\n");
        }

        // Triangle centrat a (cx, cy) que apunta amunt o avall
        void Triangle(float cx, float cy, float mida, bool amunt, Color color)
        {
            float m = mida / 2;
            pagina.Append(ColorPDF(color) + " rg ");
            if (amunt)
            {
                pagina.Append(N(cx) + " " + N(ALT - (cy - m)) + " m ");
                pagina.Append(N(cx - m) + " " + N(ALT - (cy + m)) + " l ");
                pagina.Append(N(cx + m) + " " + N(ALT - (cy + m)) + " l h f\n");
            }
            else
            {
                pagina.Append(N(cx) + " " + N(ALT - (cy + m)) + " m ");
                pagina.Append(N(cx - m) + " " + N(ALT - (cy - m)) + " l ");
                pagina.Append(N(cx + m) + " " + N(ALT - (cy - m)) + " l h f\n");
            }
        }

        // Escriu un text. La "y" és la línia de base (on "s'asseuen" les lletres)
        void Text(float x, float y, string text, bool negreta, float mida, Color color)
        {
            string font = negreta ? "F2" : "F1";
            pagina.Append("BT /" + font + " " + N(mida) + " Tf " + ColorPDF(color) + " rg "
                + N(x) + " " + N(ALT - y) + " Td (" + Escapar(text) + ") Tj ET\n");
        }

        // Escriu un text de manera que acabi just a xDreta (alineat a la dreta)
        void TextDreta(float xDreta, float y, string text, bool negreta, float mida, Color color)
        {
            Text(xDreta - AmpladaText(text, negreta, mida), y, text, negreta, mida, color);
        }

        float[] PosicionsColumnes()
        {
            float[] x = new float[AMPLES_COLUMNES.Length];
            float actual = MARGE;
            for (int i = 0; i < AMPLES_COLUMNES.Length; i++)
            {
                x[i] = actual;
                actual = actual + AMPLES_COLUMNES[i];
            }
            return x;
        }


        // ---------------------------- AJUDES --------------------------------

        // Quant ocupa un text (en punts) amb la font i mida indicades
        static float AmpladaText(string text, bool negreta, float mida)
        {
            if (text == null) return 0;
            float total = 0;
            foreach (char lletra in text)
            {
                char c = lletra;
                // Les lletres amb accent (à, é, ç...) fan el mateix que sense accent
                if (c > 126)
                {
                    string senseAccent = c.ToString().Normalize(NormalizationForm.FormD);
                    c = senseAccent[0];
                }
                int amplada = 556;
                if (c >= 32 && c <= 126)
                {
                    if (negreta) amplada = AMPLADES_NEGRETA[c - 32];
                    else amplada = AMPLADES_NORMAL[c - 32];
                }
                else if (c == '·')
                {
                    amplada = 278;
                }
                total = total + amplada;
            }
            return total * mida / 1000f;
        }

        // Si un text no cap, el talla i hi posa "..." al final
        static string Retallar(string text, float ampleMaxim, bool negreta, float mida)
        {
            if (text == null) return "";
            if (AmpladaText(text, negreta, mida) <= ampleMaxim) return text;
            string retallat = text;
            while (retallat.Length > 0 && AmpladaText(retallat + "...", negreta, mida) > ampleMaxim)
            {
                retallat = retallat.Substring(0, retallat.Length - 1);
            }
            return retallat + "...";
        }

        static string FormatVelocitat(double v)
        {
            return v.ToString("0.##");
        }

        // Dins del PDF els números s'han d'escriure SEMPRE amb punt decimal
        // (si fossin amb coma, com en català, el PDF quedaria malament)
        static string N(double valor)
        {
            return valor.ToString("0.##", CultureInfo.InvariantCulture);
        }

        // Un color en format PDF: tres números entre 0 i 1 (vermell verd blau)
        static string ColorPDF(Color c)
        {
            return N(c.R / 255.0) + " " + N(c.G / 255.0) + " " + N(c.B / 255.0);
        }

        // Dins del PDF els textos van entre parèntesis, per això cal
        // "escapar" els caràcters \ ( ) perquè no es confonguin
        static string Escapar(string text)
        {
            if (text == null) return "";
            return text.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)")
                       .Replace("\r", " ").Replace("\n", " ");
        }


        // --------------------- ESCRIURE EL FITXER PDF -----------------------
        // Objectes del PDF:
        //   1 = catàleg, 2 = llista de pàgines, 3 = Helvetica, 4 = Helvetica-Bold,
        //   després, per cada pàgina, 2 objectes (la pàgina i el seu contingut)
        //   i l'últim és la informació del document (títol).
        void EscriureFitxer(string ruta, List<string> pagines)
        {
            Encoding codificacio = Encoding.GetEncoding(1252);   // per als accents
            MemoryStream dades = new MemoryStream();
            int numObjectes = 4 + 2 * pagines.Count + 1;
            long[] posicions = new long[numObjectes + 1];

            EscriureText(dades, codificacio, "%PDF-1.4\n");
            byte[] marcaBinaria = { 37, 226, 227, 207, 211, 10 };
            dades.Write(marcaBinaria, 0, marcaBinaria.Length);

            // 1: catàleg
            posicions[1] = dades.Position;
            EscriureText(dades, codificacio, "1 0 obj\n<< /Type /Catalog /Pages 2 0 R >>\nendobj\n");

            // 2: llista de pàgines
            string fills = "";
            for (int k = 0; k < pagines.Count; k++)
            {
                fills = fills + (5 + 2 * k) + " 0 R ";
            }
            posicions[2] = dades.Position;
            EscriureText(dades, codificacio, "2 0 obj\n<< /Type /Pages /Kids [ " + fills + "] /Count " + pagines.Count + " >>\nendobj\n");

            // 3 i 4: fonts
            posicions[3] = dades.Position;
            EscriureText(dades, codificacio, "3 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding /WinAnsiEncoding >>\nendobj\n");
            posicions[4] = dades.Position;
            EscriureText(dades, codificacio, "4 0 obj\n<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding /WinAnsiEncoding >>\nendobj\n");

            // Cada pàgina i el seu contingut
            for (int k = 0; k < pagines.Count; k++)
            {
                int numPagina = 5 + 2 * k;
                int numContingut = 6 + 2 * k;

                posicions[numPagina] = dades.Position;
                EscriureText(dades, codificacio, numPagina + " 0 obj\n<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] "
                    + "/Resources << /Font << /F1 3 0 R /F2 4 0 R >> >> /Contents " + numContingut + " 0 R >>\nendobj\n");

                byte[] contingut = codificacio.GetBytes(pagines[k]);
                posicions[numContingut] = dades.Position;
                EscriureText(dades, codificacio, numContingut + " 0 obj\n<< /Length " + contingut.Length + " >>\nstream\n");
                dades.Write(contingut, 0, contingut.Length);
                EscriureText(dades, codificacio, "\nendstream\nendobj\n");
            }

            // Informació del document (el títol que surt a la pestanya del lector)
            int numInfo = numObjectes;
            posicions[numInfo] = dades.Position;
            EscriureText(dades, codificacio, numInfo + " 0 obj\n<< /Title (Informe de canvis de velocitat) /Producer (Simulador de control aeri) >>\nendobj\n");

            // Taula final amb la posició (en bytes) de cada objecte
            long posicioTaula = dades.Position;
            StringBuilder taula = new StringBuilder();
            taula.Append("xref\n0 " + (numObjectes + 1) + "\n");
            taula.Append("0000000000 65535 f \n");
            for (int i = 1; i <= numObjectes; i++)
            {
                taula.Append(posicions[i].ToString("D10") + " 00000 n \n");
            }
            taula.Append("trailer\n<< /Size " + (numObjectes + 1) + " /Root 1 0 R /Info " + numInfo + " 0 R >>\n");
            taula.Append("startxref\n" + posicioTaula + "\n%%EOF\n");
            EscriureText(dades, codificacio, taula.ToString());

            File.WriteAllBytes(ruta, dades.ToArray());
        }

        static void EscriureText(MemoryStream dades, Encoding codificacio, string text)
        {
            byte[] bytes = codificacio.GetBytes(text);
            dades.Write(bytes, 0, bytes.Length);
        }
    }
}

// ###########################################################################
// ##   FINAL CODI CLAUDE  -  PROCÉS PDF                                    ##
// ###########################################################################
