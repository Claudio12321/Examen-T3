
using Semana13_T3;
using System.Security.Cryptography.X509Certificates;

class Program
{
    static void Main(string[] args)
    {
        UberApp app = new UberApp();       
        app.grafo.AgregarArista(1,2,2,5);
        app.grafo.AgregarArista(1,3,1,3);
        app.grafo.AgregarArista(2,4,3,7);
        app.grafo.AgregarArista(3,5,2,4);
        app.grafo.AgregarArista(4,6,1,2);
        app.grafo.AgregarArista(5,7,4,8);
        app.grafo.AgregarArista(6,8,2,5);
        app.grafo.AgregarArista(7,9,3,6);
        app.grafo.AgregarArista(8,10,1,2);
        app.grafo.AgregarArista(9,10,2,4);

        app.Menu();
        app.grafo.MostrarGrafo();        
        Console.ReadKey();
    }
}