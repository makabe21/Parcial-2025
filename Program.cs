using System;
using System.Collections.Generic;
using System.Linq;

// Clase, un curso con su nombre y nota
class Curso
{
    public string Nombre { get; set; }
    public double Nota { get; set; }

    // Constructor para inicializar un curso con nombre y nota
    public Curso(string nombre, double nota)
    {
        Nombre = nombre;
        Nota = nota;
    }
}

// Clase que gestiona la lista de cursos y operaciones sobre las notas
class GestorNotas
{
    // Lista genérica que almacenará los cursos
    private List<Curso> cursos = new List<Curso>();

    // Método para agregar un curso a la lista
    public void AgregarCurso(string nombre, double nota)
    {
        cursos.Add(new Curso(nombre, nota));
    }

   
    public double CalcularPromedio()
    {
        // Validación: si la lista está vacía, se lanza una excepción
        if (!cursos.Any())
            throw new InvalidOperationException("La lista de cursos está vacía, no se puede calcular el promedio.");

        // Se calcula el promedio de las notas
        return cursos.Average(c => c.Nota);
    }

    // Método para mostrar en pantalla todos los cursos con su respecyiva nota
    public void MostrarCursos()
    {
        foreach (var curso in cursos)
            Console.WriteLine($"Curso: {curso.Nombre}, Nota: {curso.Nota}");
    }
}

// Clase principal que ejecuta el programa
class Program
{
    static void Main()
    {
        // Creamos el gestor de notas
        GestorNotas gestor = new GestorNotas();

        // Agregamos cursos con sus notas
        gestor.AgregarCurso("Matemáticas", 85);
        gestor.AgregarCurso("Lengua", 90);
        gestor.AgregarCurso("Historia", 75);
        gestor.AgregarCurso("Química", 88);
        gestor.AgregarCurso("Física", 92);
        gestor.AgregarCurso("Biología", 80);
        gestor.AgregarCurso("Inglés", 78);
        gestor.AgregarCurso("Computación", 95);
        gestor.AgregarCurso("Arte", 70);
        gestor.AgregarCurso("Música", 82);

        // Mostramos la lista de cursos registrados
        gestor.MostrarCursos();

        // Intentamos calcular el promedio con manejo de excepción
        try
        {
            double promedio = gestor.CalcularPromedio();
            Console.WriteLine($"\nEl promedio general es: {promedio:F2}");
        }
        catch (InvalidOperationException ex)
        {
            // Si la lista estaba vacía, muestra el error
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}


// b) Si alguien intenta calcular el promedio sin haber agregado cursos, el sistema no se caiga, sino que muestre un mensaje claro de error.