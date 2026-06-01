using System;

namespace Sistema_Notas
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                // Solicita al usuario ingresar su nombre
                Console.Write("Ingrese su nombre: ");
                string nombre = Console.ReadLine();

                // Solicita al usuario ingresar su edad
                Console.Write("Ingrese su edad: ");
                int edad = int.Parse(Console.ReadLine());

                // Solicita al usuario ingresar su nota
                Console.Write("Ingrese su nota: ");
                double nota = double.Parse(Console.ReadLine());

                // Verifica que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(nombre))
                {
                    throw new Exception("El nombre no puede estar vacío");
                }

                // Verifica que la edad esté entre 10 y 100
                if (edad < 10 || edad > 100)
                {
                    throw new Exception("La edad debe estar entre 10 y 100");
                }

                // Verifica que la nota esté entre 0 y 100
                if (nota < 0 || nota > 100)
                {
                    throw new Exception("La nota debe estar entre 0 y 100");
                }

                // Comprueba si el estudiante aprobó o reprobó
                if (nota >= 70)
                {
                    // Cambia el color del texto a verde
                    Console.ForegroundColor = ConsoleColor.Green;

                    // Muestra mensaje de aprobación
                    Console.WriteLine("Felicidades " + nombre + ", aprobaste con " + nota);
                }
                else
                {
                    // Cambia el color del texto a rojo
                    Console.ForegroundColor = ConsoleColor.Red;

                    // Muestra mensaje de reprobación
                    Console.WriteLine("Lo siento " + nombre + ", reprobaste con " + nota);
                }

                // Restablece el color original de la consola
                Console.ResetColor();
            }
            catch (FormatException)
            {
                // Captura errores cuando se ingresan datos incorrectos
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Debes ingresar valores numéricos válidos");
            }
            catch (Exception ex)
            {
                // Captura cualquier otro error personalizado
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Advertencia: " + ex.Message);
            }
            finally
            {
                // Se ejecuta siempre al finalizar el programa
                Console.ResetColor();
                Console.WriteLine("Proceso finalizado");
            }

            // Espera una tecla antes de cerrar la consola
            Console.ReadKey();
        }
    }
}