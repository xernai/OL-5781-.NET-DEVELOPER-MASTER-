using System;
using System.Collections;
using System.Collections.Generic;

namespace M1S102
{
    class Persona
    {
        // Estado
        private string direccion; // Campo privado que se llama campo de respaldo (backing field)

        public string Direccion
        {
            get { return direccion; }
            set { direccion = value; }
        }
        public string Nombre { get; set; }
        public int Edad { get; set; }

        // Comportamiento
        public void SaludarGente()
        {
            Console.WriteLine($"Hola, mi nombre es {Nombre} y tengo {Edad} años.");
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            // Tipos de datos: valor y referencia
            // Tipos de valor: int, float, double, char, bool se guardan en la pila (stack)
            // Tipos de referencia: class, string, object, arrays, delegates se guardan en el heap
            int edad;

            edad = 30;

            int age = 25;
            age = edad;

            Console.WriteLine($"Edad: {edad}, Age: {age}");

            Persona persona1 = new Persona();
            persona1.Nombre = "Juan";
            persona1.Edad = 30;
            persona1.Direccion = "Calle 123";

            Persona persona2 = new Persona();

            // persona2 = persona1; // persona2 apunta a la misma referencia que persona1

            persona2.Nombre = "Pedro";

            if (persona1 == persona2)
            {
                Console.WriteLine("persona1 y persona2 son iguales");
            }
            else
            {
                Console.WriteLine("persona1 y persona2 son diferentes");
            }

            Console.WriteLine($"Nombre: {persona1.Nombre}, Edad: {persona1.Edad}, Dirección: {persona1.Direccion}");
            int[] califaciones = new int[5];

            int[] calificaciones2 = { 90, 80, 70, 60, 50 };

            Console.WriteLine($"Calificación 1: {calificaciones2[0]}");

            // Index, offset

            List<Persona> personas = new List<Persona>();
            List<int> personas4 = new List<int>();
            personas4.Add(1);
       
            ArrayList personas2 = new ArrayList();

            // boxing: convertir un tipo de dato de valor a un tipo de referencia
            personas2.Add(1);
            personas2.Add("Juan");
            personas2.Add(new Persona() { Nombre = "Pedro", Edad = 25, Direccion = "Calle 456" });

            // cast de un objeto a un tipo de dato específico
            // unboxing: convertir un tipo de dato de referencia a un tipo de valor
            int numero = (int)personas2[0];

            Console.WriteLine(personas2[0]);

            /*
                object x1 = 1;
                x1 = "Hola";

            */

        }
    }
}
