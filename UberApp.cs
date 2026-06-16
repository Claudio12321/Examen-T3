using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Semana13_T3
{

    class UberApp
    {
    public Grafo grafo;
        Carro[] carros;
        int cantidadCarros;
        Random rnd;
        public UberApp()
        {
            grafo = new Grafo();
            carros = new Carro[100];
           cantidadCarros = 0;
           rnd = new Random();
        }
        public void AgregarCarro()
        {
            Carro nuevo = new Carro();
            Console.Write("Placa: ");
            nuevo.Placa = Console.ReadLine();
            Console.Write("Color: ");
            nuevo.Color = Console.ReadLine();
            Console.Write("Tipo (Taxi/Particular): ");
            nuevo.Tipo = Console.ReadLine();
            if (nuevo.Tipo.ToUpper() == "TAXI")
            {
                Console.Write("Soles por minuto: ");
                nuevo.SolesXMin =
                     Convert.ToDouble(Console.ReadLine());
                nuevo.Vertice = 1; // temporal
            }
            else
            {
                nuevo.SolesXMin = 0;
                nuevo.Vertice = 0;
            }
            carros[cantidadCarros] = nuevo;
            cantidadCarros++;
            Console.WriteLine("Carro agregado.");

        }
        public void Menu()
        {
            int opcion;
            do
            {
               Console.WriteLine("1. Agregar Carro");
               Console.WriteLine("2. Modificar tipo carro");
               Console.WriteLine("3. Agregar Arista");
               Console.WriteLine("4. Asignar ubicaciones taxis");
               Console.WriteLine("5. Buscar taxis cercanos");
               Console.WriteLine("6. distancia entre 2 puntos");
               Console.WriteLine("7. Tomar taxi");

                Console.WriteLine("9. Salir");
                
                opcion = Convert.ToInt32(Console.ReadLine());
                switch (opcion)
                {
                   case 1:
                        AgregarCarro();
                       break;
                   case 2:  ModificarTipoCarro();
                        break;
                   case 3:
                        AgregarArista();
                        break;
                    case 4: AsignarUbicacionesTaxis();
                        break;
                    case 5: BuscarTaxisCercanos();
                       break;
                    case 6:
                        DistanciaEntrePuntos();
                        break;
                        case 7: TomarTaxi();
                        break;  

                }
            } while (opcion != 9);
        }
        public void ModificarTipoCarro()
        {
            Console.Write("Ingrese placa: ");
            string placa = Console.ReadLine();
            for (int i = 0; i < cantidadCarros; i++)
            {
                if (carros[i].Placa == placa)
                {
                    Console.Write("Nuevo tipo (Taxi/Particular): ");
                    string tipo = Console.ReadLine();
                    carros[i].Tipo = tipo;
                    if (tipo.ToUpper() == "TAXI")
                    {
                       Console.Write("Soles por minuto: ");
                        carros[i].SolesXMin =
                            Convert.ToDouble(Console.ReadLine());
                        carros[i].Vertice = 1; // temporal
                    }
                    else
                    {
                        carros[i].SolesXMin = 0;
                        carros[i].Vertice = 0;
                    }
                     Console.WriteLine("Carro modificado.");
                   return;
                }
            }
            Console.WriteLine("Placa no encontrada.");
        }

        public void AgregarArista()
        {
            int v1, v2;
            double distancia;
            int tiempo;
            Console.Write("Vertice 1: ");
            v1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Vertice 2: ");
            v2 = Convert.ToInt32(Console.ReadLine());
            if (grafo.ExisteArista(v1, v2))
            {
               Console.WriteLine("La arista ya existe.");
                return;
            }
            Console.Write("Distancia (km): ");
           distancia = Convert.ToDouble(Console.ReadLine());
            Console.Write("Tiempo (min): ");
            tiempo = Convert.ToInt32(Console.ReadLine());
            grafo.AgregarArista(v1, v2, distancia, tiempo);
            Console.WriteLine("Arista agregada correctamente.");
        }

        public void AsignarUbicacionesTaxis()
        {
            int totalVertices =
                grafo.ContarVertices();
            if (totalVertices == 0)
            {
                Console.WriteLine(  "No existen vertices.");
                return;
            }
            for (int i = 0;
                 i < cantidadCarros;
                 i++)
            {
                if (carros[i].Tipo.ToUpper()
                    == "TAXI")
                {
                    int pos =
                       rnd.Next(totalVertices);
                    carros[i].Vertice =
                        grafo.ObtenerVerticePorPosicion(pos);
                   Console.WriteLine("Taxi " + carros[i].Placa + " ubicado en vertice " + carros[i].Vertice);

                 
                }

            }

        }
        public void BuscarTaxisCercanos()
        {
            Console.Write("Vertice origen: ");
            int origen =
                Convert.ToInt32(Console.ReadLine());
            Console.WriteLine(
                "Taxis encontrados:");

            for (int i = 0;
                 i < cantidadCarros;
                 i++)
            {
                if (carros[i].Tipo.ToUpper()
                    == "TAXI")
                {
                   if (carros[i].Vertice == origen)
                    {
                       Console.WriteLine(
                           carros[i].Placa);
                    }

                }

            }

        }
        public void DistanciaEntrePuntos()

        {

            Console.Write("Vertice origen: ");

            int origen =

                Convert.ToInt32(Console.ReadLine());



            Console.Write("Vertice destino: ");

            int destino =

                Convert.ToInt32(Console.ReadLine());



            NodoArista a =

                grafo.BuscarArista(origen, destino);



            if (a != null)

            {

                Console.WriteLine(

                    "Distancia: "

                    + a.Distancia

                    + " km");



                Console.WriteLine(

                    "Tiempo: "

                    + a.Tiempo

                    + " min");

            }

            else

            {

                Console.WriteLine(

                    "No existe conexion directa.");

            }

        }
        public void TomarTaxi()

        {

            Console.Write("Vertice origen: ");

            int origen =

                Convert.ToInt32(Console.ReadLine());



            Console.Write("Vertice destino: ");

            int destino =

                Convert.ToInt32(Console.ReadLine());



            Console.WriteLine();

            Console.WriteLine("Taxis disponibles:");



            int contador = 1;



            for (int i = 0; i < cantidadCarros; i++)

            {

                if (carros[i].Tipo.ToUpper() == "TAXI")

                {

                    Console.WriteLine(

                        contador + ". " +

                        carros[i].Placa);



                    contador++;

                }

            }



            if (contador == 1)

            {

                Console.WriteLine(

                    "No existen taxis.");

                return;

            }



            Console.Write("Seleccione taxi: ");

            int opcion =

                Convert.ToInt32(Console.ReadLine());



            contador = 1;



            for (int i = 0; i < cantidadCarros; i++)

            {

                if (carros[i].Tipo.ToUpper() == "TAXI")

                {

                    if (contador == opcion)

                    {

                        double costo =

                            carros[i].SolesXMin * 10;



                        Console.WriteLine();

                        Console.WriteLine(

                            "Pagar por Yape: S/ "

                            + costo);



                        return;

                    }



                    contador++;

                }

            }

        }
    } 
}

