using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasCircular
{
    internal class ListaCircular
    {
        private Nodo P; //nodo cabecera

        public ListaCircular()
        {
            P = new Nodo(); //crear nodo P en cabecera
            P.sig = P;
        }

        public void Recorrido()
        {
            if (P.sig == P)
            {
                Console.WriteLine("Lista circular vacía");
            }
            else
            {
                Console.Write("[P]--> ");
                Nodo Q = P.sig; //posicionar a Q en el primer nodo despues de la cabecera
                while (Q != P)
                {
                    Console.Write("[" + Q.Dato + "]");
                    Q = Q.sig;
                    if (Q != P) 
                    {
                        Console.Write("--> ");
                    }
                }
                Console.WriteLine("-->");
            }
        }

        public void InsertarAlInicio(string dato)
        {
            Nodo Q = new Nodo(dato);
            Q.sig = P.sig;
            P.sig = Q;
            Console.WriteLine("\nNodo " + dato + " Insertado al inicio despues de P \n");
            Recorrido();
        }

        public void InsertarFinal(string dato)
        {
            Nodo Q = P;
            while (Q.sig != P)
            {
                Q = Q.sig;
            }
            Nodo nuevo = new Nodo(dato);
            nuevo.sig = P;  // Mantener circularidad
            Q.sig = nuevo;
            Console.WriteLine("\nNodo " + dato + " Insertado al final\n");
            Recorrido();
        }
        

        public void InsertarDespues(string dato, string datoBuscado)
        {
            Nodo Q = P.sig;
            while (Q != P && Q.Dato != datoBuscado)//Recorre la lista encontarndo el ultimo nodo
            {
                Q = Q.sig;//recorriendo nodo
            }
            if (Q != P)
            {
                Nodo nuevoNodo = new Nodo(dato);
                nuevoNodo.sig = Q.sig;
                Q.sig = nuevoNodo;
                Console.WriteLine("\nNodo " + dato + " Insertado despues de " + datoBuscado);
            }
            else
            {
                Console.WriteLine("\nNo se encontro el nodo con el dato: " + datoBuscado);
            }
            
            Recorrido();
        }

        public void EliminarInicio()
        {
            if (P.sig == P)
            {
                Console.WriteLine("Lista circular vacia");
            }
            else
            {
                string datoEliminado = P.sig.Dato;
                P.sig = P.sig.sig; //se asigna el valor que esta despues del valor que esta en P
                Console.WriteLine("Primer nodo [" + datoEliminado + "] eliminado");
            }
            Recorrido();
        }

        public void EliminarUltNodo()
        {
            if (P.sig == P)
            {
                Console.WriteLine("Lista circular vacia");
            }
            else
            {
                Nodo Q = P;
                while (Q.sig.sig != P)
                {
                    Q = Q.sig;
                }
                string datoEliminado = Q.sig.Dato;
                Q.sig = P; //se asigna el valor que esta despues del valor que esta en P
                Console.WriteLine("Ultimo nodo [" + datoEliminado + "] eliminado");
            }
            Recorrido();

        }
        

        public void EliminarNodoPorDato(string dato)
        {
            if (P.sig == P)
            {
                Console.WriteLine("Lista circular vacia");
            }
            else
            {
                Nodo Q = P;
                while (Q.sig != P && Q.sig.Dato != dato)
                {
                    Q = Q.sig;
                }
                if (Q.sig != P)
                {
                    Q.sig = Q.sig.sig;
                    Console.WriteLine("El nodo [" + dato + "] es eliminado");
                }
                else
                {
                    Console.WriteLine("El nodo [" + dato + "] no se encontro en la lista");
                }
            }
            Recorrido();

        }

        public void BuscarNodo(string datoBuscado)
        {
            if (P.sig == P)
            {

                Console.WriteLine("Lista circular vacia");
            }
            else
            {
                Nodo Q = P.sig;
                bool encontrar = false;
                int posicion = 1;

                while (Q != P)
                {
                    if (Q.Dato == datoBuscado)
                    {
                        encontrar = true;
                        Console.WriteLine("El nodo [" + datoBuscado + "] fue encontrado en la posicion " + posicion);
                    }
                    Q = Q.sig;
                    posicion++;
                }
                if (!encontrar)
                {
                    Console.WriteLine("El nodo [" + datoBuscado + "] no se encontro en la lista");
                }
            }
            Recorrido();
        }

    }
}
