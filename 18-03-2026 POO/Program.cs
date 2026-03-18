using System;

namespace BibliotecaPOO
{
    public abstract class MaterialBiblioteca
    {
        public string Titulo { get; protected set; }
        public string Autor { get; protected set; }

        protected MaterialBiblioteca(string titulo, string autor)
        {
            Titulo = titulo ?? "Sin título";
            Autor = autor ?? "Anónimo";
        }

        // ABSTRACTO - ABSTRACCIÓN
        public abstract string ObtenerTipo();

        // VIRTUAL - POLIMORFISMO
        public virtual void MostrarInfo()
        {
            Console.WriteLine($" {ObtenerTipo()}: {Titulo} por {Autor}");
        }
    }
}