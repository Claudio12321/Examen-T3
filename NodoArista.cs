using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana13_T3
{
    internal class NodoArista
    {
        public int Destino;
        public double Distancia;
        public int Tiempo;
        public NodoArista Siguiente;
        public NodoArista(int destino, double distancia, int tiempo)
        {
            Destino = destino;
            Distancia = distancia;
            Tiempo = tiempo;
            Siguiente = null;
        }
    }
}
