using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herencia
{
    static class RegistroVeterinaria
    {
         private static int numeroTurno = 0;
        
        public static int Generarld()
        {
            numeroTurno = numeroTurno + 1;
            return numeroTurno; 
        }
    }
}
