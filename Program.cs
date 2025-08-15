using System;

class Program
{
    static void Main(string[] args)
    {
        // ================================
        // Ejercicio 1: Declaración de variables
        // ================================
        int anioNacimiento;
        string nombre;
        double edadMeses;

        Console.WriteLine("¡¡Listo!!"); // Para comprobar que el código corre hasta aquí

        // ================================
        // Ejercicio 2: Leer datos del usuario
        // ================================
        Console.Write("Ingresa tu nombre: ");
        nombre = Console.ReadLine();

        Console.Write("Ingresa tu año de nacimiento: ");
        anioNacimiento = int.Parse(Console.ReadLine());

        Console.Write("Ingresa tu edad en meses: ");
        edadMeses = double.Parse(Console.ReadLine());

        // ================================
        // Ejercicio 3: Condicional de año de nacimiento
        // ================================
        if (anioNacimiento < 2000)
        {
            Console.WriteLine("Naciste antes del segundo milenio.");
        }
        else if (anioNacimiento < 2018)
        {
            Console.WriteLine("Naciste antes de la pandemia.");
        }
        else
        {
            Console.WriteLine("Naciste después de la pandemia.");
        }

        // ================================
        // Ejercicio 4: ¿Cuántos lustros has vivido?
        // ================================
        // Meses a años
        int edadAnios = (int)(edadMeses / 12);

        Console.WriteLine("\nHas vivido los siguientes lustros:");
        for (int i = 0; i <= edadAnios; i += 5)
        {
            Console.WriteLine($"Lustro {i / 5}");
        }

        // ================================
        // Ejercicio 5 y 6: Verificación de contraseña
        // ================================
        string contraseniaSecreta = "1234";
        string intento;
        int intentos = 0;
        bool acceso = false;

        do
        {
            Console.Write("Ingresa la contraseña: ");
            intento = Console.ReadLine();
            intentos++;

            if (intento == contraseniaSecreta)
            {
                Console.WriteLine("¡¡Contraseña correcta!!");
                acceso = true;
                break;
            }
            else
            {
                Console.WriteLine("Contraseña incorrecta :(");
            }

        } while (intentos < 3);

        // Si no acertó en 3 intentos, el programa termina sin más mensajes.
    }
}
