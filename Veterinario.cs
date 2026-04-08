using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    public class Veterinario
    {
        public string Nombre{ get; set; }
        public string Matricula { get; set; }

        public Veterinario(string nombre, string matricula)
        {
            Nombre = nombre;
            Matricula = matricula; 
        }


    }
}
