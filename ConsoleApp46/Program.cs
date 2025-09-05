using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp46
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //que lea e imprima los nombres, edad y estatura
            //de un alumno y determinar su año de nacimiento 

            //ENTRADA (declarar variable)
            string nombres; //a-z 1-9 $"!$#!
            int edad;             // 18
            float estatura;      // 1.80
            int anio;


            //PROCESO (logica)
            Console.WriteLine("ingrese sus nombres");
            nombres = Console.ReadLine();//leer lineas en la consola
            Console.Beep(800,700);
            Console.WriteLine("ingrese su edad");
            edad =int.Parse(Console.ReadLine());//leer lineas en la consola
            Console.Beep(1000, 900);
            Console.WriteLine("ingrese su estatura");
            estatura =float.Parse(Console.ReadLine());//leer lineas en la consola
            Console.Beep(1300, 1100);
            anio = 2025 - edad; // anio = 2025 - 30


            //SALIDA (imprimir lso resultados)
            Console.WriteLine("Bienvenido!!!");
            Console.WriteLine(nombres+"tu edad es:"+edad+" años");
            Console.WriteLine("y tu año de nacimiento es"+anio);


        }
    }
}
