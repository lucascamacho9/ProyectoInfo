using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FlightLib
{
    public class FlightPlan
    {
        // Atributos
        string id; // identificador
        string company;
        Position initialPosition;
        Position currentPosition; // posicion actual
        Position finalPosition; // posicion final
        double velocidad;
        Stack<Position> historialPosiciones;
        List<Position> ruta = new List<Position>();      // puntos del desvío (verde + azules) en orden de clic
        List<bool> rutaVerde = new List<bool>();         // rutaVerde[i] = true si ruta[i] es verde
        int indiceRuta = 0;                              // primer punto de la ruta aún no alcanzado
        Stack<int> historialIndices = new Stack<int>();  // para que Retroceder también devuelva el índice

        // Constructures
        public FlightPlan(string id, string company,double cpx, double cpy, double fpx, double fpy, double velocidad)
        {
            this.id = id;
            this.company = company;
            this.initialPosition = new Position(cpx, cpy);
            this.currentPosition = new Position(cpx, cpy);
            this.finalPosition = new Position(fpx, fpy);
            this.velocidad = velocidad;
            this.historialPosiciones = new Stack<Position>();
        }

        // Metodos

        public string GetID()
        {
            return this.id;
        }

        public Position GetInitialPosition() ///Posició inical
        {
            return this.initialPosition;
        }
        public Position GetCurrentPosition()///Posició actual
        {
            return this.currentPosition;
        }

        public Position GetFinalPosition()///Posició final
        {
            return this.finalPosition;
        }

        public double GetVelocidad()///Velocitat
        {
            return this.velocidad;
        }

        public void SetId(string id)///Identificador
        {
            this.id = id;
        }

        public string GetCompany()///Aconseguir la Companyia
        {
            return this.company;
        }   

        public void SetCompany(string company)
        {
            this.company = company;
        }

        public void SetInitialPosition(Position initialPosition)
        {
            this.initialPosition = initialPosition;
        }

        public void SetCurrentPosition(Position currentPosition)
        {
            this.currentPosition = currentPosition;
        }

        public void SetFinalPosition(Position finalPosition)
        {
            this.finalPosition = finalPosition;
        }

        public void SetVelocidad(double velocidad)
        // setter del atributo velocidad
        { this.velocidad = velocidad; }

        public Boolean HasArrived()///Indica si el vol ha arribat al destí
        {
            if (currentPosition.Distancia(finalPosition) == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private Position ObjetivoActual()
        {
            if (indiceRuta < ruta.Count)
                return ruta[indiceRuta];
            return finalPosition;
        }

        public void Mover(double tiempo)/// mou el vol segons la velocitat i el temps donat
        {
            historialPosiciones.Push(new Position(currentPosition.GetX(), currentPosition.GetY()));
            historialIndices.Push(indiceRuta);

            double distanciaRestante = tiempo * this.velocidad / 60;

            // Avanzamos tramo a tramo: si llegamos a un punto, lo que sobra se usa hacia el siguiente
            while (distanciaRestante > 0 && !HasArrived())
            {
                Position objetivo = ObjetivoActual();
                double dist = currentPosition.Distancia(objetivo);

                if (distanciaRestante >= dist)
                {
                    currentPosition = new Position(objetivo.GetX(), objetivo.GetY());
                    distanciaRestante = distanciaRestante - dist;
                    if (indiceRuta < ruta.Count)
                        indiceRuta++;          // era un punto del desvío: pasamos al siguiente
                }
                else
                {
                    double coseno = (objetivo.GetX() - currentPosition.GetX()) / dist;
                    double seno = (objetivo.GetY() - currentPosition.GetY()) / dist;
                    currentPosition = new Position(currentPosition.GetX() + distanciaRestante * coseno,
                                                   currentPosition.GetY() + distanciaRestante * seno);
                    distanciaRestante = 0;
                }
            }
        }

        public bool Retroceder()///retrocedeix a la posició anterior
        {
            if (historialPosiciones.Count > 0)
            {
                currentPosition = historialPosiciones.Pop();
                indiceRuta = Math.Min(historialIndices.Pop(), ruta.Count);
                return true;
            }
            return false;
        }
        public void Reestart()///torna a començar la simulació
        {
            historialPosiciones.Clear();
            historialIndices.Clear();
            indiceRuta = 0;
            currentPosition = new Position(initialPosition.GetX(), initialPosition.GetY());
        }

        public double Distance(FlightPlan plan)///calcula la distancia entre 2 vols
        {
            return this.currentPosition.Distancia(plan.currentPosition);
        }

        public bool EstaEnDestino()///mesura si el vol ha arribat a la posició final
        {
            bool resultado = false;
            if (currentPosition.Distancia(finalPosition) == 0)
                resultado = true;
            return resultado;
        }

        public bool Conflicto(FlightPlan b, double distanciaSeguridad)///mesura si una altre el·lipse col·lisiona amb el vol

        {
            bool conflicto = false; 
            if (this.currentPosition.Distancia(b.currentPosition) < (2*distanciaSeguridad))
                conflicto = true;
            return conflicto;
        }

        public void SumarNudos(double v)///augmenta la velocitat del vol 
        {
            this.velocidad = velocidad + v;
        }

        public bool PreverConflictos(FlightPlan b, double distanciaSeguridad)
        {
            bool conflicto = false;
            double D1 = this.initialPosition.Distancia(this.finalPosition);
            double D2 = b.initialPosition.Distancia(b.finalPosition);
            if (D1 == 0 || D2 == 0)
                return false;
            double vx1 = (this.finalPosition.GetX() - this.initialPosition.GetX()) / D1 * this.velocidad;
            double vy1 = (this.finalPosition.GetY() - this.initialPosition.GetY()) / D1 * this.velocidad;
            double vx2 = (b.finalPosition.GetX() - b.initialPosition.GetX()) / D2 * b.velocidad;
            double vy2 = (b.finalPosition.GetY() - b.initialPosition.GetY()) / D2 * b.velocidad;
            double dX = this.initialPosition.GetX() - b.initialPosition.GetX();
            double dY = this.initialPosition.GetY() - b.initialPosition.GetY();
            double dVx = vx1 - vx2;
            double dVy = vy1 - vy2;
            double tFinal = Math.Min(D1/this.velocidad, D2 / b.velocidad);
            double v2 = dVx * dVx + dVy * dVy;
            double tmin = 0;
            if (v2 > 0)
            {
                tmin = -(dX * dVx + dY * dVy) / v2;
            }
            if (tmin < 0)
                tmin = 0;
            if (tmin > tFinal)
                tmin = tFinal;

            double xmin = dX + dVx * tmin;
            double ymin = dY + dVy * tmin;
            double Dmin = Math.Sqrt(xmin * xmin + ymin * ymin);
            if (Dmin < 2*distanciaSeguridad)
                conflicto = true;
            return conflicto;
        }

        // Fase 11: busca una velocitat nova per a un dels vols perquè no hi hagi conflicte
        public void ResoldreConflicte(FlightPlan b, double distanciaSeguridad)
        {
            double velocitat1 = this.velocidad;
            double velocitat2 = b.GetVelocidad();
            double novaVelocitat = 0;
            bool trobada = false;
            int volCanviat = 0;

            // Primer provem canviant la velocitat del vol 2, de 5% en 5% (primer més lent i després més ràpid)
            int i = 1;
            while (i <= 40 && !trobada)
            {
                if (i < 20)
                {
                    novaVelocitat = velocitat2 - velocitat2 * 0.05 * i;
                    b.SetVelocidad(novaVelocitat);
                    if (!PreverConflictos(b, distanciaSeguridad))
                    {
                        trobada = true;
                        volCanviat = 2;
                    }
                }
                if (!trobada)
                {
                    novaVelocitat = velocitat2 + velocitat2 * 0.05 * i;
                    b.SetVelocidad(novaVelocitat);
                    if (!PreverConflictos(b, distanciaSeguridad))
                    {
                        trobada = true;
                        volCanviat = 2;
                        
                    }
                }
                i = i + 1;
            }
            if (!trobada)
            {
                b.SetVelocidad(velocitat2); //restaurar la velocitat del vol 2 abans de provar vol 1
            }
            // Si no s'ha trobat, provem el mateix canviant la velocitat del vol 1
            i = 1;
            while (i <= 40 && !trobada)
            {
                if (i < 20)
                {
                    novaVelocitat = velocitat1 - velocitat1 * 0.05 * i;
                    this.SetVelocidad(novaVelocitat);
                    if (!PreverConflictos(b, distanciaSeguridad))
                    {
                        trobada = true;
                        volCanviat = 1;
                        
                    }
                }
                if (!trobada)
                {
                    novaVelocitat = velocitat1 + velocitat1 * 0.05 * i;
                    this.SetVelocidad(novaVelocitat);
                    if (!PreverConflictos(b, distanciaSeguridad))
                    {
                        trobada = true;
                        volCanviat = 1;
                        
                    }
                }
                i = i + 1;
            }
            if (!trobada)
            {
                this.SetVelocidad(velocitat1);
                b.SetVelocidad(velocitat2);
            }
        }

        // Crea el punto verde sobre el tramo 'tramo' de la trayectoria (0 = el tramo actual).
        // Lo que hubiera planeado más allá de ese punto se descarta.
        public void IniciarDesvio(Position verde, int tramo)
        {
            int corte = indiceRuta + tramo;
            ruta.RemoveRange(corte, ruta.Count - corte);
            rutaVerde.RemoveRange(corte, rutaVerde.Count - corte);
            ruta.Add(verde);
            rutaVerde.Add(true);
        }

        public void AnadirPuntoAzul(Position azul)
        {
            ruta.Add(azul);
            rutaVerde.Add(false);
        }

        public void LimpiarRuta()
        {
            ruta.Clear();
            rutaVerde.Clear();
            indiceRuta = 0;
        }

        // Posición actual -> puntos pendientes -> destino
        public List<Position> GetTrayectoria()
        {
            List<Position> puntos = new List<Position>();
            puntos.Add(currentPosition);
            for (int i = indiceRuta; i < ruta.Count; i++)
                puntos.Add(ruta[i]);
            puntos.Add(finalPosition);
            return puntos;
        }

        public List<Position> GetRuta() { return ruta; }
        public List<bool> GetRutaVerde() { return rutaVerde; }
        public int GetIndiceRuta() { return indiceRuta; }

        // Para la simulación "fantasma" de PredecirButton: copia solo los puntos pendientes
        public void CopiarRutaDe(FlightPlan otro)
        {
            ruta.Clear();
            rutaVerde.Clear();
            indiceRuta = 0;
            for (int i = otro.indiceRuta; i < otro.ruta.Count; i++)
            {
                ruta.Add(new Position(otro.ruta[i].GetX(), otro.ruta[i].GetY()));
                rutaVerde.Add(otro.rutaVerde[i]);
            }
        }

        public FlightPlan Copia ()
        {
            FlightPlan copia = new FlightPlan(this.id, this.company, this.initialPosition.GetX(), this.initialPosition.GetY(), this.finalPosition.GetX(), this.finalPosition.GetY(), this.velocidad);
            return copia;
        }

        

        public void EscribeConsola()
        // escribe en consola los datos del plan de vuelo
        {
            Console.WriteLine("******************************");
            Console.WriteLine("Datos del vuelo: ");
            Console.WriteLine("Identificador: {0}", id);
            Console.WriteLine("Velocidad: {0:f2}", velocidad);
            Console.WriteLine("Posición actual: ({0:f2},{1:f2})", currentPosition.GetX(), currentPosition.GetY());
            if (this.EstaEnDestino())
            {
                Console.WriteLine("Ha llegado al destino");
            }
            Console.WriteLine("******************************");
        }
    }
   
}
