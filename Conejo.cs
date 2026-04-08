using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Conejo:Animal, IAtendible
    {
        public decimal Peso { get; set; }
        public Conejo(string nombre, decimal peso)
        {
            Nombre = nombre; 
            Peso = peso; 
        }
        
        public void Atender()
        {
           Console.WriteLine("Atendiendo al conejo " + Nombre + ": control de peso");
        }
        public override string HacerSonido()
        {
            return "Squack..."; 
        }

    }
}
