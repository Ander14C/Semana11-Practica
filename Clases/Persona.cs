using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clases
{
    public class Persona
    {
        public int edad;
        public string nomb;
        public string apell;

        public override string ToString()
        {
            return $"------------------\n" +
                   $"Nombres: {nomb}\n" +
                   $"Apellidos: {apell}\n" +
                   $"Edad: {edad}\n" +
                   $"------------------"; 
        }
    }
}
