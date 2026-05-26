using System;
using System.Collections.Generic;

namespace Clases
{
    public class ArbolEmpresa
    {
        public Nodo Raiz;

        // INSERTAR
        public Nodo Insertar(Nodo raiz, string cargo)
        {
            if (raiz == null)
            {
                return new Nodo(cargo);
            }

            if (string.Compare(cargo, raiz.Cargo) < 0)
            {
                raiz.Izquierda = Insertar(raiz.Izquierda, cargo);
            }
            else if (string.Compare(cargo, raiz.Cargo) > 0)
            {
                raiz.Derecha = Insertar(raiz.Derecha, cargo);
            }

            return raiz;
        }

        // MOSTRAR ARBOL
        public void MostrarArbol(Nodo raiz, int nivel)
        {
            if (raiz != null)
            {
                MostrarArbol(raiz.Derecha, nivel + 1);

                for (int i = 0; i < nivel; i++)
                {
                    Console.Write("     ");
                }

                Console.WriteLine(raiz.Cargo);

                MostrarArbol(raiz.Izquierda, nivel + 1);
            }
        }

        // PREORDEN
        public void PreOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                Console.WriteLine(raiz.Cargo);
                PreOrden(raiz.Izquierda);
                PreOrden(raiz.Derecha);
            }
        }

        // INORDEN
        public void InOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                InOrden(raiz.Izquierda);
                Console.WriteLine(raiz.Cargo);
                InOrden(raiz.Derecha);
            }
        }

        // POSTORDEN
        public void PostOrden(Nodo raiz)
        {
            if (raiz != null)
            {
                PostOrden(raiz.Izquierda);
                PostOrden(raiz.Derecha);
                Console.WriteLine(raiz.Cargo);
            }
        }

        // BUSCAR
        public bool Buscar(Nodo raiz, string cargo)
        {
            if (raiz == null)
            {
                return false;
            }

            if (raiz.Cargo.Equals(cargo, StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if (string.Compare(cargo, raiz.Cargo) < 0)
            {
                return Buscar(raiz.Izquierda, cargo);
            }
            else
            {
                return Buscar(raiz.Derecha, cargo);
            }
        }

        // MOSTRAR NIVELES
        public void MostrarNiveles()
        {
            if (Raiz == null)
            {
                Console.WriteLine("El árbol está vacío.");
                return;
            }

            Queue<Nodo> cola = new Queue<Nodo>();
            cola.Enqueue(Raiz);

            int nivel = 0;

            while (cola.Count > 0)
            {
                int cantidad = cola.Count;

                Console.Write("Nivel " + nivel + ": ");

                for (int i = 0; i < cantidad; i++)
                {
                    Nodo actual = cola.Dequeue();

                    Console.Write(actual.Cargo + "   ");

                    if (actual.Izquierda != null)
                    {
                        cola.Enqueue(actual.Izquierda);
                    }

                    if (actual.Derecha != null)
                    {
                        cola.Enqueue(actual.Derecha);
                    }
                }

                Console.WriteLine();
                nivel++;
            }
        }

        // MOSTRAR RAMAS
        public void MostrarRamas(Nodo raiz, string camino)
        {
            if (raiz == null)
            {
                return;
            }

            camino += raiz.Cargo;

            if (raiz.Izquierda == null && raiz.Derecha == null)
            {
                Console.WriteLine(camino);
                return;
            }

            camino += " -> ";

            MostrarRamas(raiz.Izquierda, camino);
            MostrarRamas(raiz.Derecha, camino);
        }

        // ELIMINAR
        public Nodo Eliminar(Nodo raiz, string cargo)
        {
            if (raiz == null)
            {
                return null;
            }

            if (string.Compare(cargo, raiz.Cargo) < 0)
            {
                raiz.Izquierda = Eliminar(raiz.Izquierda, cargo);
            }
            else if (string.Compare(cargo, raiz.Cargo) > 0)
            {
                raiz.Derecha = Eliminar(raiz.Derecha, cargo);
            }
            else
            {
                // SIN HIJOS
                if (raiz.Izquierda == null && raiz.Derecha == null)
                {
                    return null;
                }

                // UN HIJO
                if (raiz.Izquierda == null)
                {
                    return raiz.Derecha;
                }

                if (raiz.Derecha == null)
                {
                    return raiz.Izquierda;
                }

                // DOS HIJOS
                Nodo reemplazo = ObtenerMinimo(raiz.Derecha);

                raiz.Cargo = reemplazo.Cargo;

                raiz.Derecha = Eliminar(raiz.Derecha, reemplazo.Cargo);
            }

            return raiz;
        }

        // OBTENER MINIMO
        private Nodo ObtenerMinimo(Nodo nodo)
        {
            while (nodo.Izquierda != null)
            {
                nodo = nodo.Izquierda;
            }

            return nodo;
        }
    }
}