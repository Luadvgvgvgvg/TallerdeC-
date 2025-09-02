using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerdeC_
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Escribir mensaje
            Console.WriteLine("Bienvenido a Csharp");

            //-- Definir variables -- 

            int a, b, producto;

            //-- Entrada de datos -- 
            Console.WriteLine("Ingrese primer numero:");

            //-- Guardar datos --

            a = int.Parse(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); //Booleano True o False

            Console.WriteLine("ingresa Segundo numero:");

            //-- Guardar datos --

            b = int.Parse(Console.ReadLine());
            //a = int.TryParse(Console.ReadLine()); //Booleano True o False

            //Proceso
            producto = a * b;

            //Salida de datos
            Console.WriteLine("El producto es: "+ (producto+2));
            Console.WriteLine($"El producto de {a} * {b} = {producto}");
            //Detener pantalla para mostrar resultado
            Console.ReadKey(); 


        }
    }
}
