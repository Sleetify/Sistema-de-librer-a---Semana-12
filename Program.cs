using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libreria libreria = new Libreria();
            int opcion = 0;

            do
            {
                Console.Clear();  // Limpiar pantalla
                Console.WriteLine("===============================================");
                Console.WriteLine("\tSISTEMA DE GESTIÓN DE LIBRERÍA");
                Console.WriteLine("===============================================");
                Console.WriteLine("  1. Registrar libro             ");
                Console.WriteLine("  2. Mostrar libros              ");
                Console.WriteLine("  3. Modificar libro             ");
                Console.WriteLine("  4. Eliminar libro              ");
                Console.WriteLine("  5. Salir                       ");
                Console.WriteLine("===============================================");
                Console.Write("Seleccione una opción: ");

                try
                {
                    opcion = Convert.ToInt32(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            libreria.Registrar();
                            break;
                        case 2:
                            libreria.Mostrar();
                            break;
                        case 3:
                            libreria.Modificar();
                            break;
                        case 4:
                            libreria.Eliminar();
                            break;
                        case 5:
                            Console.WriteLine("\n¡Gracias por usar el sistema!");
                            break;
                        default:
                            Console.WriteLine("\nERROR: Opción inválida.");
                            break;
                    }
                }
                catch (Exception)
                {
                    Console.WriteLine("\nERROR: Debe ingresar un número válido.");
                    opcion = 0;
                }

                if (opcion != 5)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar...");
                    Console.ReadKey();
                }

            } while (opcion != 5);
        }
    }
}
