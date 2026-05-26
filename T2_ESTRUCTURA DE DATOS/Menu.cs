using System;

namespace Clases
{
    public class Menu
    {
        ArbolEmpresa empresa = new ArbolEmpresa();

        public void Iniciar()
        {
            int opcion;
            string cargo;

            do
            {
                Console.Clear();

                Console.WriteLine("=======================================");
                Console.WriteLine("    SISTEMA ORGANIZACIONAL EMPRESA");
                Console.WriteLine("           ÁRBOL BINARIO");
                Console.WriteLine("=======================================");

                Console.WriteLine("\n1. Insertar cargo");
                Console.WriteLine("2. Mostrar árbol");
                Console.WriteLine("3. Recorrido PreOrden");
                Console.WriteLine("4. Recorrido InOrden");
                Console.WriteLine("5. Recorrido PostOrden");
                Console.WriteLine("6. Mostrar niveles");
                Console.WriteLine("7. Mostrar ramas");
                Console.WriteLine("8. Buscar cargo");
                Console.WriteLine("9. Eliminar cargo");
                Console.WriteLine("0. Salir");

                Console.Write("\nSeleccione opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion))
                {
                    Console.WriteLine("\nIngrese un número válido.");
                    Console.ReadKey();
                    continue;
                }

                switch (opcion)
                {
                    case 1:

                        Console.Clear();

                        Console.WriteLine("===== INSERTAR CARGO =====");

                        Console.Write("\nIngrese cargo: ");
                        cargo = Console.ReadLine();

                        empresa.Raiz = empresa.Insertar(empresa.Raiz, cargo);

                        Console.WriteLine("\nCargo insertado correctamente.");

                        break;

                    case 2:

                        Console.Clear();

                        Console.WriteLine("===== ÁRBOL DE LA EMPRESA =====\n");

                        if (empresa.Raiz == null)
                        {
                            Console.WriteLine("El árbol está vacío.");
                        }
                        else
                        {
                            empresa.MostrarArbol(empresa.Raiz, 0);
                        }

                        break;

                    case 3:

                        Console.Clear();

                        Console.WriteLine("===== RECORRIDO PREORDEN =====\n");

                        empresa.PreOrden(empresa.Raiz);

                        break;

                    case 4:

                        Console.Clear();

                        Console.WriteLine("===== RECORRIDO INORDEN =====\n");

                        empresa.InOrden(empresa.Raiz);

                        break;

                    case 5:

                        Console.Clear();

                        Console.WriteLine("===== RECORRIDO POSTORDEN =====\n");

                        empresa.PostOrden(empresa.Raiz);

                        break;

                    case 6:

                        Console.Clear();

                        Console.WriteLine("===== NIVELES DEL ÁRBOL =====\n");

                        empresa.MostrarNiveles();

                        break;

                    case 7:

                        Console.Clear();

                        Console.WriteLine("===== RAMAS DEL ÁRBOL =====\n");

                        empresa.MostrarRamas(empresa.Raiz, "");

                        break;

                    case 8:

                        Console.Clear();

                        Console.WriteLine("===== BUSCAR CARGO =====");

                        Console.Write("\nIngrese cargo a buscar: ");
                        cargo = Console.ReadLine();

                        bool encontrado = empresa.Buscar(empresa.Raiz, cargo);

                        if (encontrado)
                        {
                            Console.WriteLine("\nCargo encontrado.");
                        }
                        else
                        {
                            Console.WriteLine("\nCargo no encontrado.");
                        }

                        break;

                    case 9:

                        Console.Clear();

                        Console.WriteLine("===== ELIMINAR CARGO =====");

                        Console.Write("\nIngrese cargo a eliminar: ");
                        cargo = Console.ReadLine();

                        empresa.Raiz = empresa.Eliminar(empresa.Raiz, cargo);

                        Console.WriteLine("\nProceso de eliminación completado.");

                        break;

                    case 0:

                        Console.WriteLine("\nSaliendo del sistema...");

                        break;

                    default:

                        Console.WriteLine("\nOpción inválida.");

                        break;
                }

                if (opcion != 0)
                {
                    Console.WriteLine("\nPresione una tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 0);
        }
    }
}