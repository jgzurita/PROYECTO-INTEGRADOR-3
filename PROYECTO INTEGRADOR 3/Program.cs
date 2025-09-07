
///////////////UEA ////////////
/////////// PRACTICO EXPERIMENTAL 3
/// JUAN GABRIEL ZURITA MANOBANDA 
class Libro  /// DEFINIMOS LA ESTRUCTURA DE UN LIBRO  EN LA CLASE 
{
    public string ID { get; set; }      
    public string Titulo { get; set; }
    public string Autor { get; set; }
    public string Categoria { get; set; }
}

class Biblioteca   
{
    // USAMOS UN MAPA CON CLAVE : ID 
    private Dictionary<string, Libro> libros = new Dictionary<string, Libro>();

    // USAMOS HASH PARA LAS CATEGORIAS
    private HashSet<string> categorias = new HashSet<string>();

    public void AgregarLibro()
    {
        Console.Write("Ingrese ID: ");
        string id = Console.ReadLine();

        if (libros.ContainsKey(id))
        {
            Console.WriteLine("ya existe.");
            return;
        }

        Console.Write("Ingrese el  título: ");
        string titulo = Console.ReadLine();
        Console.Write("Ingrese el autor: ");
        string autor = Console.ReadLine();
        Console.Write("Ingrese la categoría: ");
        string categoria = Console.ReadLine();

        Libro nuevo = new Libro   
        {
            ID = id,
            Titulo = titulo,
            Autor = autor,
            Categoria = categoria
        };

        // INSERTAMOS EN EL  MAPA
        libros[id] = nuevo;

        // INSERTAMOS EN LA CATEORIA
        categorias.Add(categoria);

        Console.WriteLine("Libro agregado.");
    }

    public void BuscarLibro()  //// BUSCAMOS LIBROS 
    {
        Console.Write("Nombre del libro, autor o categoría: ");
        string criterio = Console.ReadLine().ToLower();

        bool encontrado = false;

        foreach (var libro in libros.Values)
        {
            if (libro.Titulo.ToLower().Contains(criterio) ||
                libro.Autor.ToLower().Contains(criterio) ||
                libro.Categoria.ToLower().Contains(criterio))
            {
                Console.WriteLine($" {libro.ID}: {libro.Titulo} - {libro.Autor} ({libro.Categoria})");
                encontrado = true;
            }
        }

        if (!encontrado)
            Console.WriteLine("Libro no encontrado.");
    }

    public void EliminarLibro()
    {
        Console.Write("Ingrese ID del libro a eliminar: ");
        string id = Console.ReadLine();

        if (libros.ContainsKey(id))
        {
            Libro eliminado = libros[id];
            libros.Remove(id);
            Console.WriteLine($"Libro '{eliminado.Titulo}' eliminado.");
        }
        else
        {
            Console.WriteLine("No se eoncontro un libro con ese ID.");
        }
    }

    public void MostrarCategorias()  ///// MOSTRAMOS LAS CATEGORIAS
    {
        Console.WriteLine("Categorías registradas:");
        foreach (var c in categorias)
        {
            Console.WriteLine($"- {c}");
        }
    }
}

class Program
{
    static void Main()
    {
        Biblioteca biblioteca = new Biblioteca();
        string opcion;

        do
        {
            Console.WriteLine(" Menu Biblioteca ");
            Console.WriteLine("1. Agregar libro");
            Console.WriteLine("2. Buscar libro");
            Console.WriteLine("3. Eliminar libro");
            Console.WriteLine("4. Mostrar categorías");
            Console.WriteLine("5. Salir");
            Console.Write("Seleccione una opción: ");
            opcion = Console.ReadLine();

            switch (opcion)
            {
                case "1":
                    biblioteca.AgregarLibro();
                    break;
                case "2":
                    biblioteca.BuscarLibro();
                    break;
                case "3":
                    biblioteca.EliminarLibro();
                    break;
                case "4":
                    biblioteca.MostrarCategorias();
                    break;
                case "5":
                    Console.WriteLine("Hasta la proxima...");
                    break;
                default:
                    Console.WriteLine("Numero no válida.");
                    break;
            }
        } while (opcion != "5");
    }
}
