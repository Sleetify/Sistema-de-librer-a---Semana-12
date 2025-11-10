using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Libreria
{
    internal class Libreria
    {
        private string[] nombres;
        private double[] precios;
        private int cantidad;

        public Libreria()
        {
            nombres = new string[0];
            precios = new double[0];
            cantidad = 0;
        }

        private void Expandir()
        {
            string[] temp1 = new string[cantidad + 1];
            double[] temp2 = new double[cantidad + 1];

            for (int i = 0; i < cantidad; i++)
            {
                temp1[i] = nombres[i];
                temp2[i] = precios[i];
            }

            nombres = temp1;
            precios = temp2;
        }

        private int Buscar(string nombre)
        {
            for (int i = 0; i < cantidad; i++)
            {
                if (nombres[i].ToLower() == nombre.ToLower())
                    return i;
            }
            return -1;
        }

        public void Registrar()
        {
            Console.WriteLine("\n=== REGISTRAR LIBRO ===");

            string nombre = "";
            while (true)
            {
                Console.Write("Nombre: ");
                nombre = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(nombre))
                {
                    Console.WriteLine("ERROR: Nombre vacío");
                    continue;
                }

                if (Buscar(nombre) != -1)
                {
                    Console.WriteLine("ERROR: Ya existe");
                    continue;
                }

                break;
            }

            double precio = 0;
            while (true)
            {
                Console.Write("Precio: ");
                string texto = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(texto))
                {
                    Console.WriteLine("ERROR: Precio vacío");
                    continue;
                }

                if (!double.TryParse(texto, out precio))
                {
                    Console.WriteLine("ERROR: Precio inválido");
                    continue;
                }

                if (precio < 0)
                {
                    Console.WriteLine("ERROR: Precio negativo");
                    continue;
                }

                if (precio > 1000)
                {
                    Console.WriteLine("ERROR: Precio máximo 1000");
                    continue;
                }

                break;
            }

            Expandir();
            nombres[cantidad] = nombre;
            precios[cantidad] = precio;
            cantidad++;

            Console.WriteLine("Registrado correctamente");
        }

        public void Mostrar()
        {
            Console.WriteLine("\n=== LISTA DE LIBROS ===");

            if (cantidad == 0)
            {
                Console.WriteLine("No hay libros");
                return;
            }

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine((i + 1) + ". " + nombres[i] + " - S/. " + precios[i]);
            }

            Console.WriteLine("Total: " + cantidad);
        }

        public void Modificar()
        {
            Console.WriteLine("\n=== MODIFICAR LIBRO ===");

            if (cantidad == 0)
            {
                Console.WriteLine("No hay libros");
                return;
            }

            Console.Write("Nombre a buscar: ");
            string buscar = Console.ReadLine();
            int pos = Buscar(buscar);

            if (pos == -1)
            {
                Console.WriteLine("ERROR: No existe");
                return;
            }

            Console.WriteLine("Encontrado: " + nombres[pos] + " - S/. " + precios[pos]);

            Console.Write("Nuevo nombre (ENTER=mantener): ");
            string nuevoNombre = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(nuevoNombre))
            {
                int existe = Buscar(nuevoNombre);
                if (existe != -1 && existe != pos)
                {
                    Console.WriteLine("ERROR: Ese nombre ya existe");
                    return;
                }
                nombres[pos] = nuevoNombre;
            }

            Console.Write("Nuevo precio (ENTER=mantener): ");
            string precioTexto = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(precioTexto))
            {
                if (double.TryParse(precioTexto, out double nuevoPrecio))
                {
                    if (nuevoPrecio >= 0 && nuevoPrecio <= 1000)
                    {
                        precios[pos] = nuevoPrecio;
                    }
                    else
                    {
                        Console.WriteLine("ERROR: Precio debe ser 0-1000");
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("ERROR: Precio inválido");
                    return;
                }
            }

            Console.WriteLine("Modificado correctamente");
        }

        public void Eliminar()
        {
            Console.WriteLine("\n=== ELIMINAR LIBRO ===");

            if (cantidad == 0)
            {
                Console.WriteLine("No hay libros");
                return;
            }

            Console.Write("Nombre a eliminar: ");
            string buscar = Console.ReadLine();
            int pos = Buscar(buscar);

            if (pos == -1)
            {
                Console.WriteLine("ERROR: No existe");
                return;
            }

            Console.WriteLine("Encontrado: " + nombres[pos] + " - S/. " + precios[pos]);
            Console.Write("¿Eliminar? (S/N): ");

            if (Console.ReadLine().ToUpper() != "S")
            {
                Console.WriteLine("Cancelado");
                return;
            }

            for (int i = pos; i < cantidad - 1; i++)
            {
                nombres[i] = nombres[i + 1];
                precios[i] = precios[i + 1];
            }

            string[] temp1 = new string[cantidad - 1];
            double[] temp2 = new double[cantidad - 1];

            for (int i = 0; i < cantidad - 1; i++)
            {
                temp1[i] = nombres[i];
                temp2[i] = precios[i];
            }

            nombres = temp1;
            precios = temp2;
            cantidad--;

            Console.WriteLine("Eliminado correctamente");
        }
    }
}
