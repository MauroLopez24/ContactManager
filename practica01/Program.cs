using System;
using System.Collections.Generic;

class Program
{
    static void Main (string[] args)
    {
        List<Contacto> contactos = new List<Contacto>();
        CargarContactos(contactos);
        int opcion;

        do
        {
            Console.Clear();
            Console.WriteLine("<<GESTOR DE CONTACTOS>>");
            Console.WriteLine("[1] Agregar contacto");
            Console.WriteLine("[2] Editar contacto");
            Console.WriteLine("[3] Eliminar contacto");
            Console.WriteLine("[4] Listar contactos");
            Console.WriteLine("[0] Salir");
            Console.Write("Opcion: ");

            int.TryParse(Console.ReadLine(), out opcion);

            switch (opcion)
            {
                case 1:
                    AgregarContacto(contactos);
                    break;
                case 2:
                    EditarContacto(contactos);
                    break;
                case 3:
                    EliminarContacto(contactos);
                    break;
                case 4:
                    ListarContactos(contactos);
                    break;
            }
        } while (opcion != 0);
    }

    static void CargarContactos(List<Contacto> contactos)
    {
        if (!File.Exists("contactos.txt"))
            return;

        string[] lineas = File.ReadAllLines("contactos.txt");
        
        foreach(string line in lineas)
        {
            string[] datos = line.Split(';');
            int id = int.Parse(datos[0]);
            string nombre = datos[1];
            string telefono = datos[2];

            contactos.Add(new Contacto(id, nombre, telefono));
        }


    }

    static void GuardarContactos(List<Contacto> contactos)
    {
        List<string> lineas = new List<string>();

        foreach(Contacto c in contactos)
        {
            lineas.Add($"{c.Id};{c.Nombre};{c.Telefono}");
        }

        File.WriteAllLines("contactos.txt", lineas);
    }

    static void AgregarContacto(List<Contacto> contactos)
    {
        Console.Clear();

        int nuevoId = contactos.Count == 0 ? 1 : contactos[^1].Id + 1;

        Console.Write("Nombre: ");
        string nombre = Console.ReadLine() ?? "";

        Console.Write("Telefono: ");
        string telefono = Console.ReadLine() ?? "";

        contactos.Add(new Contacto(nuevoId, nombre, telefono));
        GuardarContactos(contactos);



        Console.WriteLine("Contacto agregado correctamente");
        Console.ReadKey();
    }

    static void ListarContactos(List<Contacto> contactos)
    {
        Console.Clear();
        Console.WriteLine("<<LISTA DE CONTACTOS>>");
        Console.WriteLine("ID - NOMBRE - TELEFONO");

        foreach (Contacto c in contactos)
        {
            Console.WriteLine($"{c.Id} - {c.Nombre} - {c.Telefono}  ");
        }

        Console.ReadKey();
    }

    static void EliminarContacto(List<Contacto> contactos)
    {
        Console.Clear();
        ListarContactos(contactos);

        Console.WriteLine("\nIngrese ID a eliminar: ");
        int.TryParse(Console.ReadLine(), out int id);

        Contacto? contacto = contactos.Find(c => c.Id == id);

        if (contacto != null)
        {
            contactos.Remove(contacto);
            ReordenarId(contactos);
            GuardarContactos(contactos);
            Console.WriteLine("Contacto eliminado");
        }
        else
        {
            Console.WriteLine("ID no encontrado");
        }
        Console.ReadKey();
    }

    static void EditarContacto(List<Contacto> contactos)
    {
        Console.Clear();
        ListarContactos(contactos);

        Console.Write("\nIngrese el ID a editar: ");
        int.TryParse (Console.ReadLine(), out int id);

        Contacto? contacto = contactos.Find(c=> c.Id == id);

        if (contacto != null) 
        {
            Console.Write("Nuevo Nombre: ");
            contacto.Nombre = Console.ReadLine() ?? contacto.Nombre;

            Console.Write("Nuevo Telefono: ");
            contacto.Telefono = Console.ReadLine() ?? contacto.Telefono;

            GuardarContactos(contactos);
            Console.WriteLine("Contacto editado con exito");
        }
        else
        {
            Console.WriteLine("ID no encontrado");
        }

        Console.ReadKey();

    }

    static void ReordenarId(List<Contacto> contactos)
    {
        for (int i = 0; i < contactos.Count; i++)
        {
            contactos[i].Id = i+1;
        }
    }
}