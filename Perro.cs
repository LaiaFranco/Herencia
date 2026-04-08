using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Perro: Animal,IAtendible
    {
        public string Raza { get; set; }
        public Perro(string nombre, int edad, string raza)
        {
            Nombre = nombre;
            Edad = edad;
            Raza = raza; 
        }

        public override void Describir()
        {
            base.Describir();
            Console.WriteLine("Raza: " + Raza); 
        } 
        public void Atender()
        {
            Console.WriteLine ("Atendiendo al perro " + Nombre + ": revision general y vacunas"); 
        }
        public override string HacerSonido()
        {
           return  "Guau...Guau";
        }
    }
}
