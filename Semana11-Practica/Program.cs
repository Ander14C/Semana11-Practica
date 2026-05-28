using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Clases;

namespace Semana11_Practica
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Arbol a = new Arbol();
            int op;

            do
            {
                Console.Clear();

                Console.WriteLine("---------- MENU ----------");
                Console.WriteLine("1. Insertar persona");
                Console.WriteLine("2. Mostrar InOrden");
                Console.WriteLine("3. Contar miembros");
                Console.WriteLine("4. Mostrar descendientes");
                Console.WriteLine("0. Salir");          
                Console.WriteLine("--------------------------");
                Console.Write("Opcion: ");
                op = int.Parse(Console.ReadLine());

                switch (op)
                {
                    case 0:
                        Console.WriteLine("Fin del programa");
                        Console.ReadKey();
                        break;
                    case 1:
                        Persona p = new Persona();

                        Console.Write("Nombre: ");
                        p.nomb = Console.ReadLine();

                        Console.Write("Apellido: ");
                        p.apell = Console.ReadLine();

                        Console.Write("Edad: ");
                        p.edad = int.Parse(Console.ReadLine());

                        a.Insertar(ref a.raiz_principal, p);

                        Console.ReadKey();
                        break;
                    case 2:
                        Console.WriteLine("\n=== PERSONAS ===");

                        a.InOrden(a.raiz_principal);

                        Console.ReadKey();
                        break;
                    case 3:
                        int cantidad = a.Contar(a.raiz_principal);

                        Console.WriteLine($"\nMiembros registrados: {cantidad}");

                        Console.ReadKey();
                        break;
                    case 4:
                        Console.Write("\nIngrese nombre: ");
                        string nombre = Console.ReadLine();

                        a.MostrarDecendientes(nombre);

                        Console.ReadKey();
                        break;          
                }
            } while (op != 0);
        }
    }
}
