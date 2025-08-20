using System; // Importa funcionalidades básicas del sistema

// Clase principal para ejecutar la encuesta de satisfacción
class EncuestaProgram
{
    static void Main(string[] args)
    {
        Console.WriteLine("Encuesta de Satisfacción"); // Título de la encuesta
        Console.WriteLine("-------------------------");

        // Pregunta 1: ¿Cómo califica nuestro servicio?
        Console.WriteLine("1. ¿Cómo califica nuestro servicio? (1=Malo, 2=Regular, 3=Bueno, 4=Excelente)");
        int servicio = LeerRespuesta(1, 4);

        // Pregunta 2: ¿Recomendaría nuestro negocio?
        Console.WriteLine("2. ¿Recomendaría nuestro negocio? (1=No, 2=Tal vez, 3=Sí)");
        int recomendacion = LeerRespuesta(1, 3);

        // Pregunta 3: ¿Algún comentario adicional?
        Console.WriteLine("3. ¿Algún comentario adicional?");
        string comentario = Console.ReadLine() ?? string.Empty;

        // Muestra las respuestas ingresadas
        Console.WriteLine("\n¡Gracias por participar en la encuesta!");
        Console.WriteLine($"Calificación del servicio: {servicio}");
        Console.WriteLine($"Recomendación: {recomendacion}");
        Console.WriteLine($"Comentario: {comentario}");

        Console.ReadLine();
    }

    static int LeerRespuesta(int min, int max)
    {
        int respuesta;
        while (true)
        {
            Console.Write("Ingrese su respuesta: ");
            if (int.TryParse(Console.ReadLine(), out respuesta) && respuesta >= min && respuesta <= max)
            {
                return respuesta; // Retorna la respuesta válida
            }
            Console.WriteLine($"Por favor, ingrese un número entre {min} y {max}.");
        }
    }
}