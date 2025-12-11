using System;
using System.Collections.Generic;
using System.Linq;

public class Alumno
{
    public string Nombre { get; set; }
    public string Curso { get; set; }
    public double Nota { get; set; }
}

class Program
{
    static void Main()
    {
        var alumnos = new List<Alumno>
        {
            new Alumno { Nombre = "Ana", Curso = "Matemáticas", Nota = 5.0 },
            new Alumno { Nombre = "Carlos", Curso = "Matemáticas", Nota = 6.0 },
            new Alumno { Nombre = "Diego", Curso = "Matemáticas", Nota = 5.0 },
            new Alumno { Nombre = "Luis", Curso = "Historia", Nota = 4.5 },
            new Alumno { Nombre = "María", Curso = "Historia", Nota = 5.5 },
            new Alumno { Nombre = "Pedro", Curso = "Historia", Nota = 4.8 }
        };

        var resultado = alumnos
            .GroupBy(a => a.Curso)
            .Select(grupo =>
            {
                // Usamos Aggregate para calcular la suma
                double suma = grupo.Aggregate(0.0, (acum, alu) => acum + alu.Nota);
                double promedio = suma / grupo.Count();
                return new { Curso = grupo.Key, Promedio = Math.Round(promedio, 2) };
            });

        foreach (var r in resultado)
        {
            Console.WriteLine($"Curso: {r.Curso}, Promedio: {r.Promedio}");
        }
    }
}
