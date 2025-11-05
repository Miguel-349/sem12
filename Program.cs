using System;

namespace SEM12
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string cont;
            Estudiantes e = new Estudiantes();

            do
            {
                Console.Clear();
                Console.WriteLine("BIENVENIDOS AL SISTEMA DE REGISTRO DE EDADES\n");
                Console.WriteLine("**** Menú de opciones ***");
                Console.WriteLine("1. Registrar");
                Console.WriteLine("2. Mostrar");
                Console.WriteLine("3. Eliminar");
                Console.WriteLine("4. Ordenar");
                Console.WriteLine("0. Salir \n");

                int opc;

                while (true)
                {
                    Console.Write("Ingrese una opción: ");
                    if (int.TryParse(Console.ReadLine(), out opc) && opc >= 0 && opc <= 4)
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Ingrese una opción válida!\n");
                    }
                }

                switch (opc)
                {
                    case 0:
                        return;
                    case 1:
                        e.registrar();
                        break;
                    case 2:
                        e.mostrar();
                        break;
                    case 3:
                       
                        break;
                    case 4:
                        
                        break;
                }

                while (true)
                {
                    Console.Write("\n¿Desea continuar? (S/N): ");
                    cont = Console.ReadLine().Trim().ToLower();

                    if (cont == "s" || cont == "n")
                    {
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Ingrese únicamente 's' o 'n' \n");
                    }
                }

            } while (cont == "s"); 
        }
    }
}
