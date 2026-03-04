using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace BibliotecaConjuntosMapas
{
    public class Libro
    {
        public string ISBN { get; set; } = "";
        public string Titulo { get; set; } = "";
        public string Autor { get; set; } = "";
        public int Anio { get; set; }
        public bool Disponible { get; set; } = true;

        public override string ToString()
        {
            string estado = Disponible ? "Disponible" : "Prestado";
            return $"ISBN: {ISBN} | Título: {Titulo} | Autor: {Autor} | Año: {Anio} | Estado: {estado}";
        }
    }

    class Program
    {
        // Conjunto para evitar duplicados
        static HashSet<string> isbns = new HashSet<string>();

        // Mapa: ISBN -> Libro
        static Dictionary<string, Libro> biblioteca = new Dictionary<string, Libro>();

        static void Main(string[] args)
        {
            bool salir = false;
            while (!salir)
            {
                Console.Clear();
                Console.WriteLine("=== SISTEMA DE BIBLIOTECA (Conjuntos y Mapas) ===");
                Console.WriteLine("1) Registrar libro");
                Console.WriteLine("2) Consultar libro por ISBN");
                Console.WriteLine("3) Listar todos los libros");
                Console.WriteLine("4) Listar libros por autor");
                Console.WriteLine("5) Cambiar estado (Prestar / Devolver)");
                Console.WriteLine("6) Medir tiempo de ejecución (prueba rápida)");
                Console.WriteLine("0) Salir");
                Console.Write("Seleccione una opción: ");

                string op = Console.ReadLine() ?? "";
                switch (op)
                {
                    case "1": RegistrarLibro(); break;
                    case "2": ConsultarPorISBN(); break;
                    case "3": ListarTodos(); break;
                    case "4": ListarPorAutor(); break;
                    case "5": CambiarEstado(); break;
                    case "6": MedirTiempos(); break;
                    case "0": salir = true; break;
                    default:
                        Console.WriteLine("Opción inválida. Enter para continuar...");
                        Console.ReadLine();
                        break;
                }
            }
        }

        static void RegistrarLibro()
        {
            Console.Clear();
            Console.WriteLine("=== REGISTRAR LIBRO ===");

            Console.Write("ISBN: ");
            string isbn = (Console.ReadLine() ?? "").Trim();

            if (string.IsNullOrWhiteSpace(isbn))
            {
                Console.WriteLine("ISBN no puede estar vacío. Enter...");
                Console.ReadLine();
                return;
            }

            // Validación de duplicado con HashSet
            if (isbns.Contains(isbn))
            {
                Console.WriteLine("ERROR: Ya existe un libro con ese ISBN (duplicado). Enter...");
                Console.ReadLine();
                return;
            }

            Console.Write("Título: ");
            string titulo = (Console.ReadLine() ?? "").Trim();

            Console.Write("Autor: ");
            string autor = (Console.ReadLine() ?? "").Trim();

            Console.Write("Año: ");
            if (!int.TryParse(Console.ReadLine(), out int anio))
            {
                Console.WriteLine("Año inválido. Enter...");
                Console.ReadLine();
                return;
            }

            Libro libro = new Libro
            {
                ISBN = isbn,
                Titulo = titulo,
                Autor = autor,
                Anio = anio,
                Disponible = true
            };

            // Guardado en HashSet + Dictionary
            isbns.Add(isbn);
            biblioteca.Add(isbn, libro);

            Console.WriteLine("Libro registrado correctamente. Enter...");
            Console.ReadLine();
        }

        static void ConsultarPorISBN()
        {
            Console.Clear();
            Console.WriteLine("=== CONSULTAR POR ISBN ===");
            Console.Write("Ingrese ISBN: ");
            string isbn = (Console.ReadLine() ?? "").Trim();

            if (biblioteca.TryGetValue(isbn, out Libro? libro))
            {
                Console.WriteLine("Libro encontrado:");
                Console.WriteLine(libro);
            }
            else
            {
                Console.WriteLine("No existe un libro con ese ISBN.");
            }

            Console.WriteLine("Enter para continuar...");
            Console.ReadLine();
        }

        static void ListarTodos()
        {
            Console.Clear();
            Console.WriteLine("=== LISTA DE TODOS LOS LIBROS ===");

            if (biblioteca.Count == 0)
            {
                Console.WriteLine("No hay libros registrados.");
            }
            else
            {
                foreach (var item in biblioteca.Values)
                {
                    Console.WriteLine(item);
                }
            }

            Console.WriteLine("Enter para continuar...");
            Console.ReadLine();
        }

        static void ListarPorAutor()
        {
            Console.Clear();
            Console.WriteLine("=== LISTAR POR AUTOR ===");
            Console.Write("Autor a buscar: ");
            string autor = (Console.ReadLine() ?? "").Trim();

            var resultados = biblioteca.Values
                .Where(l => l.Autor.Equals(autor, StringComparison.OrdinalIgnoreCase))
                .ToList();

            if (resultados.Count == 0)
            {
                Console.WriteLine("No se encontraron libros para ese autor.");
            }
            else
            {
                Console.WriteLine($"Libros de {autor}:");
                foreach (var libro in resultados)
                {
                    Console.WriteLine(libro);
                }
            }

            Console.WriteLine("Enter para continuar...");
            Console.ReadLine();
        }

        static void CambiarEstado()
        {
            Console.Clear();
            Console.WriteLine("=== PRESTAR / DEVOLVER ===");
            Console.Write("Ingrese ISBN: ");
            string isbn = (Console.ReadLine() ?? "").Trim();

            if (!biblioteca.TryGetValue(isbn, out Libro? libro))
            {
                Console.WriteLine("No existe un libro con ese ISBN. Enter...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Libro actual:");
            Console.WriteLine(libro);

            Console.WriteLine("1) Prestar (marcar como NO disponible)");
            Console.WriteLine("2) Devolver (marcar como disponible)");
            Console.Write("Opción: ");
            string op = Console.ReadLine() ?? "";

            if (op == "1") libro.Disponible = false;
            else if (op == "2") libro.Disponible = true;
            else
            {
                Console.WriteLine("Opción inválida. Enter...");
                Console.ReadLine();
                return;
            }

            Console.WriteLine("Estado actualizado. Enter...");
            Console.ReadLine();
        }

        static void MedirTiempos()
        {
            Console.Clear();
            Console.WriteLine("=== MEDICIÓN DE TIEMPOS (Stopwatch) ===");
            Console.Write("Número de libros de prueba (ej: 10000): ");

            if (!int.TryParse(Console.ReadLine(), out int n) || n <= 0)
            {
                Console.WriteLine("Número inválido. Enter...");
                Console.ReadLine();
                return;
            }

            // Copias locales para no dañar tus datos reales
            var setTest = new HashSet<string>();
            var dictTest = new Dictionary<string, Libro>();

            var sw = new Stopwatch();

            // 1) Medir inserción
            sw.Start();
            for (int i = 0; i < n; i++)
            {
                string isbn = "ISBN-" + i;
                setTest.Add(isbn);
                dictTest.Add(isbn, new Libro { ISBN = isbn, Titulo = "T" + i, Autor = "A" + (i % 10), Anio = 2000 + (i % 25) });
            }
            sw.Stop();
            long tInsert = sw.ElapsedMilliseconds;

            // 2) Medir búsquedas (Contains / TryGetValue)
            sw.Reset();
            sw.Start();
            for (int i = 0; i < n; i++)
            {
                string isbn = "ISBN-" + i;
                setTest.Contains(isbn);
                dictTest.TryGetValue(isbn, out _);
            }
            sw.Stop();
            long tSearch = sw.ElapsedMilliseconds;

            Console.WriteLine($"Inserción de {n} elementos (HashSet + Dictionary): {tInsert} ms");
            Console.WriteLine($"Búsqueda de {n} elementos (Contains + TryGetValue): {tSearch} ms");
            Console.WriteLine();
            Console.WriteLine("Nota: El rendimiento suele ser cercano a O(1) promedio por ser estructuras hash.");
            Console.WriteLine("Enter para continuar...");
            Console.ReadLine();
        }
    }
}