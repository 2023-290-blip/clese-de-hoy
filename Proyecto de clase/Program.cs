using System;
using System.Collections.Generic;

namespace BibliotecaPOO
{
    // 1. ABSTRACCIÓN 
    public abstract class MaterialBiblioteca
    {
        public string Titulo { get; protected set; }
        public string Autor { get; protected set; }

        protected MaterialBiblioteca(string titulo, string autor)
        {
            Titulo = titulo ?? "Sin titulo";
            Autor = autor ?? "Anonimo";
        }

        // ABSTRACTO - Obliga implementación
        public abstract string ObtenerTipo();

        // VIRTUAL - Se puede sobrescribir
        public virtual void MostrarInfo()
        {
            Console.WriteLine($" {ObtenerTipo()}: {Titulo} por {Autor}");
        }
    }

    // 2. HERENCIA + POLIMORFISMO 
    public class Libro : MaterialBiblioteca
    {
        public int Paginas { get; private set; }
        public string ISBN { get; private set; }

        public Libro(string titulo, string autor, int paginas, string isbn)
            : base(titulo, autor)
        {
            Paginas = Math.Max(paginas, 1);
            ISBN = isbn ?? "N/A";
        }

        public override string ObtenerTipo() => "LIBRO";

        public override void MostrarInfo()
        {
            Console.WriteLine($" LIBRO: '{Titulo}'");
            Console.WriteLine($" {Paginas} páginas | ISBN: {ISBN}");
            Console.WriteLine($" Autor: {Autor}\n");
        }
    }

    public class Revista : MaterialBiblioteca
    {
        public int Numero { get; private set; }
        public int Anio { get; private set; }

        public Revista(string titulo, string autor, int numero, int anio)
            : base(titulo, autor)
        {
            Numero = numero;
            Anio = anio;
        }

        public override string ObtenerTipo() => $" REVISTA #{Numero}";

        public override void MostrarInfo()
        {
            Console.WriteLine($" REVISTA #{Numero} ({Anio})");
            Console.WriteLine($"  '{Titulo}' por {Autor}\n");
        }
    }

    //  3. ENCAPSULAMIENTO 
    public class Lector
    {
        private string _nombre;
        private int _prestamosActivos;
        private readonly DateTime _fechaRegistro;

        // Propiedades con CONTROL
        public string Nombre
        {
            get => _nombre;
            private set => _nombre = !string.IsNullOrEmpty(value) ? value : "Anonimo";
        }

        public int PrestamosActivos
        {
            get => _prestamosActivos;
            private set => _prestamosActivos = Math.Max(0, value);
        }

        public DateTime FechaRegistro => _fechaRegistro;

        public Lector(string nombre)
        {
            Nombre = nombre;
            _fechaRegistro = DateTime.Now;
            PrestamosActivos = 0;
        }

        // Lógica INTERNA
        public void PrestarLibro()
        {
            if (PrestamosActivos < 3)
            {
                PrestamosActivos++;
                Console.WriteLine($" {Nombre} prestó libro ({PrestamosActivos}/3)");
            }
            else
            {
                Console.WriteLine($" {Nombre}: Límite alcanzado");
            }
        }

        public void MostrarInfo()
        {
            Console.WriteLine($"  LECTOR: {Nombre}");
            Console.WriteLine($"  Desde: {_fechaRegistro:dd/MM/yyyy}");
            Console.WriteLine($"  Prestamos: {PrestamosActivos}/3 ");
        }
    }

    // PROGRAMA  PRINCIPAL 
    class Program
    {
        static void Main()
        {
            Console.WriteLine(" BIBLIOTECA POO - 4 PRINCIPIOS POO");
            

            // 1️⃣ ENCAPSULAMIENTO
            Console.WriteLine("1️⃣ ENCAPSULAMIENTO - Lector:");
            Lector lector = new Lector("María García");
            lector.PrestarLibro();
            lector.MostrarInfo();

            // 2️⃣ ABSTRACCIÓN + HERENCIA + POLIMORFISMO
            Console.WriteLine("\n2️⃣ ABSTRACCIÓN/HERENCIA/POLIMORFISMO:");
            List<MaterialBiblioteca> biblioteca = new()
            {
                new Libro("C# Avanzado", "Juan Pérez", 450, "9781234567890"),
                new Revista("PC Magazine", "Equipo Tech", 150, 2024),
                new Libro("Clean Code", "Robert Martin", 432, "9780132350884")
            };

            foreach (MaterialBiblioteca material in biblioteca)
            {
                material.MostrarInfo(); 
            }

            Console.WriteLine(" RESUMEN - PRINCIPIOS IMPLEMENTADOS:");
            Console.WriteLine(" ENCAPSULAMIENTO → Lector (private fields + validación)");
            Console.WriteLine(" ABSTRACCIÓN → MaterialBiblioteca (abstract class)");
            Console.WriteLine(" HERENCIA → Libro/Revista : MaterialBiblioteca");
            Console.WriteLine(" POLIMORFISMO → foreach ejecuta método correcto");

            Console.WriteLine(" Presiona cualquier tecla...");
            Console.ReadKey();
        }
    }
}
