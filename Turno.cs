using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    internal class Turno
    {
        public Animal Paciente { get; set; }
        public Veterinario Profesional { get; set; }
        public DateTime FechaHora { get; set; }
        
        public Turno(Animal paciente,Veterinario profesional, DateTime fechaHora )
        {
            Paciente = paciente;
            Profesional = profesional;
            FechaHora = fechaHora; 

        }

        public void MostrarResumen()
        {
            Console.WriteLine("Paciente: " + Paciente.Nombre +", Edad: " +Paciente.Edad);
            Console.WriteLine("Veterinario: " + Profesional.Nombre + ", Matricula: "+Profesional.Matricula);
        }


    }
}
