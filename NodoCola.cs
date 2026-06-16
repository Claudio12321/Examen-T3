using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana13_T3
{
    internal class NodoCola
    {
        public int Dato;
        public int Nivel;
        public NodoCola Siguiente;
        public NodoCola(int dato, int nivel)
        {
            Dato = dato;
            Nivel = 0;
            Siguiente = null;
        }
    }
}
