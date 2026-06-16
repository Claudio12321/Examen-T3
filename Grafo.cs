using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana13_T3
{
    class Grafo
    {

        public NodoVertice Inicio;
        public Grafo()
        {
            Inicio = null;
        }
        public NodoVertice BuscarVertice(int id)
        {
            NodoVertice aux = Inicio;
            while (aux != null)
            {
                if (aux.Id == id)
                    return aux;
                aux = aux.Siguiente;
            }
            return null;
        }
        public void AgregarVertice(int id)
        {
            if (BuscarVertice(id) != null)
                return;
            NodoVertice nuevo = new NodoVertice(id);
            nuevo.Siguiente = Inicio;
            Inicio = nuevo;
        }
        public bool ExisteArista(int origen, int destino)
        {
            NodoVertice v = BuscarVertice(origen);
            if (v == null)
                return false;
            NodoArista a = v.ListaAristas;
            while (a != null)
            {
                if (a.Destino == destino)
                    return true;
                a = a.Siguiente;
            }
            return false;
        }
        public void AgregarArista(
            int v1,
            int v2,
            double distancia,
            int tiempo)
        {
            AgregarVertice(v1);
            AgregarVertice(v2);
            if (ExisteArista(v1, v2))
                return;
            NodoVertice origen = BuscarVertice(v1);
            NodoVertice destino = BuscarVertice(v2);
            NodoArista a1 =
                new NodoArista(v2, distancia, tiempo);
            a1.Siguiente = origen.ListaAristas;
            origen.ListaAristas = a1;
            NodoArista a2 =
              new NodoArista(v1, distancia, tiempo);
            a2.Siguiente = destino.ListaAristas;
            destino.ListaAristas = a2;
        }

        public void MostrarGrafo()
        {
            NodoVertice v = Inicio;
            while (v != null)
            {
                Console.Write("Vertice " + v.Id + " -> ");
                NodoArista a = v.ListaAristas;
                while (a != null)
                {
                    Console.Write(
                      "[" + a.Destino + ", " + a.Distancia +"km, " + a.Tiempo +"min] ");
                    a = a.Siguiente;
                }
                Console.WriteLine();
                v = v.Siguiente;
            }
        }
        public int ContarVertices()
        {
            int contador = 0;
            NodoVertice aux = Inicio;
            while (aux != null)
            {
                contador++;
                aux = aux.Siguiente;
            }
           return contador;
       }
        public int ObtenerVerticePorPosicion(int pos)
       {
            int contador = 0;
            NodoVertice aux = Inicio;
            while (aux != null)
            {
                if (contador == pos)
                    return aux.Id;
                contador++;
                aux = aux.Siguiente;
            }
            return -1;
        }
        public NodoArista BuscarArista(int origen, int destino)

        {

            NodoVertice v = BuscarVertice(origen);



            if (v == null)

                return null;



            NodoArista a = v.ListaAristas;



            while (a != null)

            {

                if (a.Destino == destino)

                    return a;



                a = a.Siguiente;

            }



            return null;

        }
    }
}