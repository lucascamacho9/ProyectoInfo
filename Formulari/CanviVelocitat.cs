using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Formulari
{
    public class CanviVelocitat
    {
        string id;
        string companyia;
        string email;
        string telefon;
        double velocitatAnterior;
        double velocitatNova;
        public CanviVelocitat(string id, string companyia, string email, string telefon, double velocitatAnterior, double velocitatNova)
        {
            this.id = id;
            this.companyia = companyia;
            this.email = email;
            this.telefon = telefon;
            this.velocitatAnterior = velocitatAnterior;
            this.velocitatNova = velocitatNova;
        }
        public string GetId()
        {
            return this.id;
        }
        public string GetCompanyia()
        {
            return this.companyia;
        }
        public string GetEmail()
        {
            return this.email;
        }
        public string GetTelefon()
        {
            return this.telefon;
        }
        public double GetVelocitatAnterior()
        {
            return this.velocitatAnterior;
        }
        public double GetVelocitatNova()
        {
            return this.velocitatNova;
        }



    }
}
