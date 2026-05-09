using System;
using System.Collections.Generic;

namespace Tarea_2___Unidad_2
{
    delegate double OperacionMatematica(double a, double b);

    class ListaNumeros<T>
    {
        private List<T> numeros = new List<T>();
        public void AgregarNumero(T numero)
        {
            numeros.Add(numero);
            Console.WriteLine("Numero agregado correctamente.");
        }

        public void MostrarLista()
        {
            if (numeros.Count == 0)
            {
                Console.WriteLine("La lista esta vacia.");
                return;
            }

            Console.Write("Numeros en la lista: ");

            foreach (T numero in numeros)
            {
                Console.Write(numero + " ");
            }

            Console.WriteLine();
        }

        public int ObtenerCantidad()
        {
            return numeros.Count;
        }

        public double RealizarOperacion(OperacionMatematica operacion)
        {
            if (numeros.Count < 2)
            {
                throw new InvalidOperationException(
                    "Debe haber al menos 2 numeros en la lista."
                );
            }

            double resultado = Convert.ToDouble(numeros[0]);

            for (int i = 1; i < numeros.Count; i++)
            {
                double siguiente = Convert.ToDouble(numeros[i]);

                resultado = operacion(resultado, siguiente);
            }

            return resultado;
        }
    }
    internal class Program
    {
        static double Sumar(double a, double b)
        {
            return a + b;
        }

        static double Restar(double a, double b)
        {
            return a - b;
        }

        static double Multiplicar(double a, double b)
        {
            return a * b;
        }

        static double Dividir(double a, double b)
        {
            if (b == 0)
            {
                throw new DivideByZeroException(
                    "No se puede dividir entre cero."
                );
            }

            return a / b;

        }
        static void Main(string[] args)
        {
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine(" Seleccione el tipo de dato ");
            Console.WriteLine("-----------------------------------------");

            Console.WriteLine("1. int");
            Console.WriteLine("2. double");

            Console.Write("Opcion: ");

            string tipo = Console.ReadLine()!;

            switch (tipo)
            {
                case "1":
                    ListaNumeros<int> listaInt = new ListaNumeros<int>();
                    EjecutarMenuInt(listaInt);
                    break;

                case "2":
                    ListaNumeros<double> listaDouble = new ListaNumeros<double>();
                    EjecutarMenuDouble(listaDouble);
                    break;

                default:
                    Console.WriteLine("Opcion invalida.");
                    break;
            }
        }

        static void EjecutarMenuInt(ListaNumeros<int> lista)
        {
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine();
                Console.WriteLine("----------- MENU -----------");
                Console.WriteLine("1. Agregar numero");
                Console.WriteLine("2. Mostrar lista");
                Console.WriteLine("3. Sumar");
                Console.WriteLine("4. Restar");
                Console.WriteLine("5. Multiplicar");
                Console.WriteLine("6. Dividir");
                Console.WriteLine("7. Salir");

                Console.Write("Seleccione una opcion: ");

                string opcion = Console.ReadLine()!;

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese un numero: ");
                        try
                        {
                            int numero = int.Parse(Console.ReadLine()!);
                            lista.AgregarNumero(numero);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Debe ingresar un numero valido.");
                        }
                        break;

                    case "2":
                        lista.MostrarLista();
                        break;

                    case "3":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Sumar);
                            Console.WriteLine("Resultado de la suma: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "4":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Restar);
                            Console.WriteLine("Resultado de la resta: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "5":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Multiplicar);
                            Console.WriteLine("Resultado de la multiplicacion: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "6":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Dividir);
                            Console.WriteLine("Resultado de la division: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        catch (DivideByZeroException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "7":
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            }
        }

        static void EjecutarMenuDouble(ListaNumeros<double> lista)
        {
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine();
                Console.WriteLine("----------- MENU -----------");
                Console.WriteLine("1. Agregar numero");
                Console.WriteLine("2. Mostrar lista");
                Console.WriteLine("3. Sumar");
                Console.WriteLine("4. Restar");
                Console.WriteLine("5. Multiplicar");
                Console.WriteLine("6. Dividir");
                Console.WriteLine("7. Salir");

                Console.Write("Seleccione una opcion: ");

                string opcion = Console.ReadLine()!;

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese un numero: ");
                        try
                        {
                            double numero = double.Parse(Console.ReadLine()!);
                            lista.AgregarNumero(numero);
                        }
                        catch (FormatException)
                        {
                            Console.WriteLine("Error: Debe ingresar un numero valido.");
                        }
                        break;

                    case "2":
                        lista.MostrarLista();
                        break;

                    case "3":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Sumar);
                            Console.WriteLine("Resultado de la suma: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "4":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Restar);
                            Console.WriteLine("Resultado de la resta: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "5":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Multiplicar);
                            Console.WriteLine("Resultado de la multiplicacion: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "6":
                        try
                        {
                            double resultado = lista.RealizarOperacion(Dividir);
                            Console.WriteLine("Resultado de la division: " + resultado);
                        }
                        catch (InvalidOperationException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        catch (DivideByZeroException ex)
                        {
                            Console.WriteLine("Error: " + ex.Message);
                        }
                        break;

                    case "7":
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opcion invalida.");
                        break;
                }
            }
        }
    }
}
