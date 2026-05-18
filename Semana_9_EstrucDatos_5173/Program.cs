using Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana_9_EstrucDatos_5173
{
    public class Program
    {
        static void Main(string[] args)
        {
            Arbol abb = new Arbol();


            abb.Insertar(ref abb.raizPrincipal, 10);
            abb.Insertar(ref abb.raizPrincipal, 15);
            abb.Insertar(ref abb.raizPrincipal, 6);
            abb.Insertar(ref abb.raizPrincipal, 7);
            abb.DibujarArbol(abb.raizPrincipal, 0 );
            
        }
    }
}
