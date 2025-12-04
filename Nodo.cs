using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ListasCircular
{
    internal class Nodo
    {
        public string Dato { get; set; } //Guarda el valor que tendrá el nodo (texto).
        public Nodo sig { get; set; }   //Guarda una referencia al siguiente nodo, permite enlazar la lista.

        public Nodo(string dato) //constructor
        {
            Dato = dato;  // Guarda el dato enviado
            sig = null;  // De inicio no apunta a nadie
        }

        //constructor node cabecera P\
        //la cabecera no almacena valor
        public Nodo()
        {
            Dato = null; ///No almacena información.
            sig = null;//Solo sirve como punto de referencia para saber dónde inicia y termina la lista.
        }
    }
}
