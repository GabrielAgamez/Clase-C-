using System;
using System.Collections.Generic;

// Clase que representa una verdura en el inventario
class Verdura
{
    public int Id { get; set; } // Identificador único de la verdura
    public string Nombre { get; set; } // Nombre de la verdura
    public int Cantidad { get; set; } // Cantidad disponible en stock
    public decimal Precio { get; set; } // Precio de la verdura

    // Constructor para inicializar los datos de la verdura
    public Verdura(int id, string nombre, int cantidad, decimal precio)
    {
        Id = id;
        Nombre = nombre;
        Cantidad = cantidad;
        Precio = precio;
    }
}

// Clase principal del sistema de inventario de verduras
class InventarioVerduras
{
    private List<Verdura> verduras = new List<Verdura>(); // Lista para almacenar las verduras

    // Método para agregar una verdura al inventario
    public void AgregarVerdura(Verdura verdura)
    {
        verduras.Add(verdura); // Añade la verdura a la lista
        Console.WriteLine($"Verdura '{verdura.Nombre}' agregada con éxito."); // Mensaje de confirmación
    }

    // Método para mostrar todas las verduras en el inventario
    public void MostrarInventario()
    {
        Console.WriteLine("Inventario de verduras:"); // Título
        foreach (var verdura in verduras) // Recorre cada verdura en la lista
        {
            Console.WriteLine($"ID: {verdura.Id}, Nombre: {verdura.Nombre}, Cantidad: {verdura.Cantidad}, Precio: ${verdura.Precio:F2}"); // Muestra los datos
        }
    }

    // Método para actualizar la cantidad de una verdura
    public void ActualizarCantidad(int id, int nuevaCantidad)
    {
        var verdura = verduras.Find(v => v.Id == id); // Busca la verdura por ID
        if (verdura != null) // Si se encuentra la verdura
        {
            verdura.Cantidad = nuevaCantidad; // Actualiza la cantidad
            Console.WriteLine($"Cantidad actualizada para '{verdura.Nombre}'."); // Mensaje de confirmación
        }
        else
        {
            Console.WriteLine("Verdura no encontrada."); // Mensaje de error
        }
    }

    // Método para actualizar el precio de una verdura
    public void ActualizarPrecio(int id, decimal nuevoPrecio)
    {
        var verdura = verduras.Find(v => v.Id == id); // Busca la verdura por ID
        if (verdura != null)
        {
            verdura.Precio = nuevoPrecio; // Actualiza el precio
            Console.WriteLine($"Precio actualizado para '{verdura.Nombre}'.");
        }
        else
        {
            Console.WriteLine("Verdura no encontrada.");
        }
    }


    public void EliminarVerdura(int id)
    {
        var verdura = verduras.Find(v => v.Id == id);
        if (verdura != null)
        {
            verduras.Remove(verdura);
            Console.WriteLine($"Verdura '{verdura.Nombre}' eliminada.");
        }
        else
        {
            Console.WriteLine("Verdura no encontrada.");
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        InventarioVerduras inventario = new InventarioVerduras();

        
        inventario.AgregarVerdura(new Verdura(1, "Tomate", 20, 2000m));
        inventario.AgregarVerdura(new Verdura(2, "Cebolla en rama", 15, 1000m));
        inventario.AgregarVerdura(new Verdura(3, "Yuca", 25, 2.000m));
        inventario.AgregarVerdura(new Verdura(4, "Zanahoria", 30, 3000m));

        inventario.MostrarInventario();

        inventario.ActualizarCantidad(2, 10);
        inventario.ActualizarPrecio(4, 3000);

        inventario.EliminarVerdura(3);

        inventario.MostrarInventario();

        Console.ReadLine();
    }
}