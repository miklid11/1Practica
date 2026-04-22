using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace _1Practica
{

    /// <summary>///
    /// NAHR 24032026///
    /// Programa para leer 5 lineas y guardarlos en un archivo de texto///
    /// </summary>///

    internal class Program
    {
        private static void Main(string[] args)
        {
            
            string ruta = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "registro.txt");

            
            if (File.Exists(ruta))
            {
                File.WriteAllText(ruta, string.Empty);
            }
            else
            {
               
            }

            string[] lineasGuardadas = new string[5];

            for (int i = 0; i < 5; i++)
            {
                Console.Write($"Ingrese su linea {i + 1}: ");
                string linea = Console.ReadLine() ?? string.Empty;
                lineasGuardadas[i] = linea;

                File.AppendAllText(ruta, linea + Environment.NewLine);
                Console.WriteLine($"Línea {i + 1} guardada correctamente.");
            }

            Console.WriteLine();
            Console.WriteLine("Resumen de las líneas guardadas:");
            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"{i + 1}: {lineasGuardadas[i]}");
            }

            Console.WriteLine();
            Console.WriteLine("Presione Enter para salir...");
            Console.ReadLine();

            
            File.WriteAllText(ruta, string.Empty);
        }
    }
}