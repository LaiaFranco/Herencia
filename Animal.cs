using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    abstract class Animal
    {
        public string Nombre { get; set; } 
        public int Edad { get; set; }
        public string Especie { get; set;  }
        //CONSTRUCTORES

        public Animal()
        {
            Nombre = "Animal";
            Edad = 0;
            Especie = "ninguna";

        }
        public Animal(string nombre, int edad, string especie)
        {
            Nombre = nombre; 
            if(edad >= 0)
            {
                Edad = edad; 
            }
            Especie = especie; 

        }
        
        //METODOS 
        public virtual void Describir()
        {
            Console.WriteLine("Nombre: " + Nombre); 
            Console.WriteLine("Edad: "+ Edad); 
            Console.WriteLine("Especie: "+ Especie); 

        }
        public abstract string HacerSonido();
        
    }
}
