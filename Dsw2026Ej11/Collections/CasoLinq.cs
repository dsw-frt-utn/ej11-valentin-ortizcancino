namespace Dsw2026Ej11.Collections;
using Dsw2026Ej11.Domain;

/*
 * Para cada punto crear un método que permita:
 * 1. Obtener el primer libro (GetPrimero)
 * 2. Obtener el último libro (GetUltimo)
 * 3. Obtener la suma de precios (GetTotalPrecios)
 * 4. Obtener el promedio de precios (GetPromedioPrecios)
 * 5. Obtener la lista de libros con Id mayor a 15 (GetListById)
 * 6. Obtener una lista de cada libro con su título y precio en formato moneda (GetLibros) 
 (debe retornar una lista de string)
 * 7. Obtener el libro con el precio más alto (GetMayorPrecio)
 * 8. Obtener el libro con el precio más bajo (GetMenorPrecio)
 * 9. Obtener los libros cuyo precio sea mayor al promedio (GetMayorPromedio)
 * 10. Obtener los libros ordenados por título de forma descendente
 * En todos los casos debe aplicarse LINQ
 */
public class CasoLinq
{
    private List<Libro> ListaLibros = Libro.CrearLista();
    public Libro GetPrimero()
    {
        var primero = ListaLibros.First();
        return primero; // $"Id: {primero.Id}, Título: {primero.Titulo}, Precio: {primero.Precio:C}";
    }

    public Libro GetUltimo()
    {
        var ultimo = ListaLibros.Last();
        return ultimo;
    }


    public long GetTotalPrecios()
    {
        long total=0;
        var precios = from libro in ListaLibros
                      select libro.Precio;

        foreach (int precio in precios)
        {
            total += precio;
        }
        return total;
    }

    public decimal GetPromedioPrecios()
    {
        int libros = ListaLibros.Count();
        decimal prom = GetTotalPrecios() / libros;
        return prom;
    }

    public List<Libro> GetListById()
    {
        var lista = new List<Libro>();
        var libros = from libro in ListaLibros
                     where (libro.Id > 15)
                     select libro;
        foreach (var libro in libros)
        {
            lista.Add(libro);
        }
        return lista;
    }

    public List<string> GetLibros()
    {
        var lista = new List<string>();
        var libros = from libro in ListaLibros
                     select libro;
        foreach(var libro in libros)
        {
            string nombre = libro.Titulo;
            string precio = libro.Precio.ToString("C");
            string lib = nombre + " " + precio;
            lista.Add(lib); 
        }
        return lista;
    }

    public Libro GetMayorPrecio()
    {
        Libro MasCaro = new Libro(0, "titulo", 0);
        decimal mayor_precio = MasCaro.Precio;
        var libros = from libro in ListaLibros
                     select libro;
        foreach(var libro in libros)
        {
            if(libro.Precio > mayor_precio)
            {
                MasCaro = libro;
            }
        }
        return MasCaro;
    }

    public Libro GetMenorPrecio()
    {
        Libro MasCaro = GetMayorPrecio();
        Libro MasBarato = MasCaro;
        decimal menor_precio = MasCaro.Precio;
        var libros = from libro in ListaLibros
                     select libro;
        foreach(var libro in libros)
        {
            if(libro.Precio < menor_precio)
            {
                MasBarato = libro;
            }
        }
        return MasBarato;
    }

    public List<Libro> GetMayorPromedio()
    {
        var LibrosCaros = new List<Libro>();
        var precio_promedio = GetPromedioPrecios();
        var libros = from libro in ListaLibros
                     select libro;
        foreach(var libro in libros)
        {
            if (libro.Precio > precio_promedio)
            {
                LibrosCaros.Add(libro);
            }
        }
        return LibrosCaros;
    }

    public List<Libro> GetOrdenDescendente()
    {
        var ListaOrdenada = new List<Libro>();
        var libros = from libro in ListaLibros
                     orderby libro.Titulo
                     select libro;
        foreach(var libro in libros)
        {
            ListaOrdenada.Add(libro);
        }
        return ListaOrdenada;
    }
}
