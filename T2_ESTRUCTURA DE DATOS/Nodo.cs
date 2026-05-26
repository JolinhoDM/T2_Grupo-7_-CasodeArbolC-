using System;

namespace Clases
{
    public class Nodo
    {
        public string Cargo;
        public Nodo Izquierda;
        public Nodo Derecha;

        public Nodo(string cargo)
        {
            Cargo = cargo;
            Izquierda = null;
            Derecha = null;
        }
    }
}