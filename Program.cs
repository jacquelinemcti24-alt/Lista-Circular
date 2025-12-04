using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasCircular
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool s = false;
            ListaCircular ListaLineal = new ListaCircular(); //a clase lista circular, donde se ejecutarán las operaciones.

            while (!s) //salir == false
            {
                Console.WriteLine("\nLISTA  CIRCULAR " +
                    "\n 1.Insertar Inicio (despues de P) \n 2.Insertar Final \n 3.Insertar despues de dato" +
                    "\n 4.Eliminar 1er nodo \n 5.Eliminar Ultimo nodo \n 6.Eliminar nodo por dato especifico" +
                    "\n 7.Buscar nodo por dato \n 8.Recorrido");
                Console.WriteLine(" 9.Salir \n");

                Console.WriteLine("Ingrese la opcion");
                string opcion = Console.ReadLine();
                string dato, datoBuscado;

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("Ingrese dato");
                        dato = Console.ReadLine();
                        ListaLineal.InsertarAlInicio(dato);
                        break;

                    case "2":
                        Console.WriteLine("Ingrese dato");
                        dato = Console.ReadLine();
                        ListaLineal.InsertarFinal(dato);
                        break;

                    case "3":
                        Console.WriteLine("Ingrese nuevo dato");
                        dato = Console.ReadLine();
                        Console.WriteLine("Ingrese dato de referencia");
                        datoBuscado = Console.ReadLine();
                        ListaLineal.InsertarDespues(dato, datoBuscado);
                        break;

                    //ELIMINAR

                    case "4":
                        ListaLineal.EliminarInicio();
                        break;

                    case "5":
                        ListaLineal.EliminarUltNodo();
                        break;

                    case "6":
                        Console.WriteLine("Ingrese dato del nodo a eliminar");
                        dato = Console.ReadLine();
                        ListaLineal.EliminarNodoPorDato(dato);
                        break;

                    //BUSCAR

                    case "7":
                        Console.WriteLine("Ingrese dato a buscar: ");
                        datoBuscado = Console.ReadLine();
                        ListaLineal.BuscarNodo(datoBuscado);
                        break;

                    case "8":
                        //Console.WriteLine("DATOS ALMACENADOS");
                        ListaLineal.Recorrido();
                        break;

                    case "9":
                        s = true;
                        break;

                    default:
                        Console.WriteLine("Opcion no valida");
                        break;
                }
            }

        }
    }

}
