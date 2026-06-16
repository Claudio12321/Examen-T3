using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana13_T3
{
    internal class Cola
    {        
    NodoCola Frente;
        NodoCola Fin;
        public Cola()
        {
            Frente = null;
            Fin = null;
        }
        public bool Vacia()
        {
           return Frente == null;
        }
        public void Encolar(int dato, int nivel)
        {
            NodoCola nuevo = new NodoCola(dato, nivel);
            if (Vacia())
            {
                Frente = nuevo;
                Fin = nuevo;
            }
            else
            {
                Fin.Siguiente = nuevo;
               Fin = nuevo;
           }
        }
        public NodoCola Desencolar()
        {
            if (Vacia())
               return null;
            NodoCola aux = Frente;
            Frente = Frente.Siguiente;
            return aux;
        }
    }
}
