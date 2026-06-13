//Lia Marie Guzman 2025-0948//

using System;
class Program
{
    static void Main(string[] args)
    {
        bool salir = false;

        while (!salir)
        {
            Console.WriteLine("\n===== MENÚ PRINCIPAL =====");
            Console.WriteLine("1. Sumar");
            Console.WriteLine("2. Restar");
            Console.WriteLine("3. Multiplicar");
            Console.WriteLine("4. Dividir");
            Console.WriteLine("5. Verificar si un estudiante aprobó");
            Console.WriteLine("6. Salir");
            Console.Write("Seleccione una opción: ");

            string opcion = Console.ReadLine();

            try
            {
                switch (opcion)
                {
                    case "1":
                        RealizarOperacion("+");
                        break;

                    case "2":
                        RealizarOperacion("-");
                        break;

                    case "3":
                        RealizarOperacion("*");
                        break;

                    case "4":
                        RealizarOperacion("/");
                        break;

                    case "5":
                        VerificarAprobacion();
                        break;

                    case "6":
                        salir = true;
                        Console.WriteLine("Programa finalizado.");
                        break;

                    default:
                        Console.WriteLine("Opción no válida. Intente nuevamente.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ha ocurrido un error: {ex.Message}");
            }
        }
    }

    static void RealizarOperacion(string operacion)
    {
        Console.Write("Ingrese el primer número: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Ingrese el segundo número: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        double resultado = 0;

        switch (operacion)
        {
            case "+":
                resultado = num1 + num2;
                Console.WriteLine($"Resultado: {resultado}");
                break;

            case "-":
                resultado = num1 - num2;
                Console.WriteLine($"Resultado: {resultado}");
                break;

            case "*":
                resultado = num1 * num2;
                Console.WriteLine($"Resultado: {resultado}");
                break;

            case "/":
                if (num2 == 0)
                {
                    Console.WriteLine("Error: No se puede dividir entre cero.");
                }
                else
                {
                    resultado = num1 / num2;
                    Console.WriteLine($"Resultado: {resultado}");
                }
                break;
        }
    }

    static void VerificarAprobacion()
    {
        Console.Write("Ingrese el nombre del estudiante: ");
        string nombre = Console.ReadLine();

        Console.Write("Ingrese la calificación del estudiante (0-100): ");
        double nota = Convert.ToDouble(Console.ReadLine());

        if (nota < 0 || nota > 100)
        {
            Console.WriteLine("Error: La calificación debe estar entre 0 y 100.");
        }
        else if (nota >= 70)
        {
            Console.WriteLine($"{nombre} aprobó con una calificación de {nota}.");
        }
        else
        {
            Console.WriteLine($"{nombre} reprobó con una calificación de {nota}.");
        }
    }
}
