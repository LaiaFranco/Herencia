using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Gato : Animal, IAtendible
    {
        public bool EsDelInterior { get; set; }

        public Gato(string nombre,int edad, bool esInterior){
            Nombre = nombre;
            Edad = edad;
            EsDelInterior = esInterior; 
        }
        public override void Describir()
        {
            base.Describir();
            Console.WriteLine("Es de interior: " + EsDelInterior); 
        }

        public void Atender()
        {
            Console.WriteLine("Atendiendo al gato " + Nombre + ": desparacitacion");
        }
        public override string HacerSonido()
        {
            return "Miau...Miau..";
        }

    }
}
