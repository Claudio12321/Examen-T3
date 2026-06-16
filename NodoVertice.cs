using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana13_T3
{
    internal class NodoVertice
    {
        public int Id;
        public NodoArista ListaAristas;
        public NodoVertice Siguiente;
        public NodoVertice(int id)
        {
            Id = id;
            ListaAristas = null;
            Siguiente = null;
        }
    }
}
