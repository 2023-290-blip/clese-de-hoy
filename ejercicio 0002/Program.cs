using System;

namespace BibliotecaPOO
{
    public class Libro : BibliotecaPOO
    {
        public int Paginas { get; private set; }
        public string ISBN { get; private set; }

        // HERENCIA
        public Libro(string titulo, string autor, int paginas, string isbn)
            : base(titulo, autor)
        {
            Paginas = Math.Max(paginas, 1);
            ISBN = isbn ?? "N/A";
        }

        // POLIMORFISMO
        public override string ObtenerTipo() => " LIBRO";

        public override void MostrarInfo()
        {
            Console.WriteLine($" LIBRO: '{Titulo}'");
            Console.WriteLine($" {Paginas} páginas | ISBN: {ISBN}");
            Console.WriteLine($" Autor: {Autor}\n");
        }
    }
}

