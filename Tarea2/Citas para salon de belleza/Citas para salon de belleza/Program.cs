//Lia Marie Guzman 2025-0948//

using System;
using System.Collections.Generic;
using System.Linq;

namespace ControlCitasSalonBelleza
{
    // Clase Servicio
    class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Servicio: {Nombre} | Precio: RD${Precio}";
        }
    }

    // Clase Cliente
    class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Cliente: {Nombre} | Teléfono: {Telefono}";
        }
    }

    // Clase Cita
    class Cita
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public Servicio Servicio { get; set; }
        public DateTime Fecha { get; set; }

        public override string ToString()
        {
            return $"ID: {Id} | Cliente: {Cliente.Nombre} | Servicio: {Servicio.Nombre} | Fecha: {Fecha}";
        }
    }


    class Program
    {
        static List<Servicio> servicios = new List<Servicio>();
        static List<Cliente> clientes = new List<Cliente>();
        static List<Cita> citas = new List<Cita>();

        static Dictionary<int, string> estados = new Dictionary<int, string>();

        static int idServicio = 1;
        static int idCliente = 1;
        static int idCita = 1;


        static void Main(string[] args)
        {
            int opcion = 0;

            while (opcion != 0)
            {
                try
                {
                    Console.WriteLine("\n===== CONTROL DE CITAS SALÓN DE BELLEZA =====");
                    Console.WriteLine("1. Gestionar Servicios");
                    Console.WriteLine("2. Gestionar Clientes");
                    Console.WriteLine("3. Gestionar Citas");
                    Console.WriteLine("4. Buscar información");
                    Console.WriteLine("0. Salir");

                    Console.Write("Seleccione una opción: ");
                    opcion = int.Parse(Console.ReadLine());


                    switch (opcion)
                    {
                        case 1:
                            MenuServicios();
                            break;

                        case 2:
                            MenuClientes();
                            break;

                        case 3:
                            MenuCitas();
                            break;

                        case 4:
                            Buscar();
                            break;

                        case 0:
                            Console.WriteLine("Programa finalizado.");
                            break;

                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine("Error: " + e.Message);
                }
            }
        }


        // ================= SERVICIOS =================

        static void MenuServicios()
        {
            Console.WriteLine("\n--- SERVICIOS ---");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Modificar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Listar");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    AgregarServicio();
                    break;

                case 2:
                    ModificarServicio();
                    break;

                case 3:
                    EliminarServicio();
                    break;

                case 4:
                    ListarServicios();
                    break;
            }
        }


        static void AgregarServicio()
        {
            Servicio s = new Servicio();

            s.Id = idServicio++;

            Console.Write("Nombre del servicio: ");
            s.Nombre = Console.ReadLine();

            Console.Write("Precio: ");
            s.Precio = decimal.Parse(Console.ReadLine());

            servicios.Add(s);

            Console.WriteLine("Servicio agregado correctamente.");
        }


        static void ModificarServicio()
        {
            Console.Write("ID del servicio: ");
            int id = int.Parse(Console.ReadLine());

            Servicio s = servicios.Find(x => x.Id == id);

            if (s != null)
            {
                Console.Write("Nuevo nombre: ");
                s.Nombre = Console.ReadLine();

                Console.Write("Nuevo precio: ");
                s.Precio = decimal.Parse(Console.ReadLine());

                Console.WriteLine("Servicio modificado.");
            }
            else
            {
                Console.WriteLine("Servicio no encontrado.");
            }
        }


        static void EliminarServicio()
        {
            Console.Write("ID del servicio: ");
            int id = int.Parse(Console.ReadLine());

            Servicio s = servicios.Find(x => x.Id == id);

            if (s != null)
            {
                servicios.Remove(s);
                Console.WriteLine("Servicio eliminado.");
            }
            else
            {
                Console.WriteLine("No existe ese servicio.");
            }
        }


        static void ListarServicios()
        {
            foreach (Servicio s in servicios)
            {
                Console.WriteLine(s);
            }
        }



        // ================= CLIENTES =================


        static void MenuClientes()
        {
            Console.WriteLine("\n--- CLIENTES ---");
            Console.WriteLine("1. Agregar");
            Console.WriteLine("2. Modificar");
            Console.WriteLine("3. Eliminar");
            Console.WriteLine("4. Listar");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    AgregarCliente();
                    break;

                case 2:
                    ModificarCliente();
                    break;

                case 3:
                    EliminarCliente();
                    break;

                case 4:
                    ListarClientes();
                    break;
            }
        }


        static void AgregarCliente()
        {
            Cliente c = new Cliente();

            c.Id = idCliente++;

            Console.Write("Nombre cliente: ");
            c.Nombre = Console.ReadLine();

            Console.Write("Teléfono: ");
            c.Telefono = Console.ReadLine();

            clientes.Add(c);

            Console.WriteLine("Cliente registrado.");
        }


        static void ModificarCliente()
        {
            Console.Write("ID Cliente: ");
            int id = int.Parse(Console.ReadLine());

            Cliente c = clientes.Find(x => x.Id == id);

            if (c != null)
            {
                Console.Write("Nuevo nombre: ");
                c.Nombre = Console.ReadLine();

                Console.Write("Nuevo teléfono: ");
                c.Telefono = Console.ReadLine();

                Console.WriteLine("Cliente actualizado.");
            }
        }


        static void EliminarCliente()
        {
            Console.Write("ID Cliente: ");
            int id = int.Parse(Console.ReadLine());

            Cliente c = clientes.Find(x => x.Id == id);

            if (c != null)
            {
                clientes.Remove(c);
                Console.WriteLine("Cliente eliminado.");
            }
        }


        static void ListarClientes()
        {
            foreach (Cliente c in clientes)
            {
                Console.WriteLine(c);
            }
        }



        // ================= CITAS =================


        static void MenuCitas()
        {
            Console.WriteLine("\n--- CITAS ---");
            Console.WriteLine("1. Crear cita");
            Console.WriteLine("2. Cancelar cita");
            Console.WriteLine("3. Listar citas");

            int op = int.Parse(Console.ReadLine());

            switch (op)
            {
                case 1:
                    CrearCita();
                    break;

                case 2:
                    CancelarCita();
                    break;

                case 3:
                    ListarCitas();
                    break;
            }
        }



        static void CrearCita()
        {
            Cita c = new Cita();

            c.Id = idCita++;

            Console.Write("ID Cliente: ");
            int idCli = int.Parse(Console.ReadLine());

            c.Cliente = clientes.Find(x => x.Id == idCli);


            Console.Write("ID Servicio: ");
            int idSer = int.Parse(Console.ReadLine());

            c.Servicio = servicios.Find(x => x.Id == idSer);


            if (c.Cliente != null && c.Servicio != null)
            {
                Console.Write("Fecha (dd/mm/yyyy): ");
                c.Fecha = DateTime.Parse(Console.ReadLine());

                citas.Add(c);

                estados.Add(c.Id, "Activa");

                Console.WriteLine("Cita creada correctamente.");
            }
            else
            {
                Console.WriteLine("Cliente o servicio inexistente.");
            }

        }



        static void CancelarCita()
        {
            Console.Write("ID cita: ");
            int id = int.Parse(Console.ReadLine());

            if (estados.ContainsKey(id))
            {
                estados[id] = "Cancelada";
                Console.WriteLine("Cita cancelada.");
            }
            else
            {
                Console.WriteLine("Cita no encontrada.");
            }
        }



        static void ListarCitas()
        {
            foreach (Cita c in citas)
            {
                Console.WriteLine(c +
                " Estado: " + estados[c.Id]);
            }
        }



        // ================= BUSQUEDAS =================


        static void Buscar()
        {
            Console.WriteLine("\nBuscar por:");
            Console.WriteLine("1. Nombre cliente");
            Console.WriteLine("2. Fecha de cita");

            int op = int.Parse(Console.ReadLine());


            switch (op)
            {
                case 1:

                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();

                    var resultado = clientes
                        .Where(x => x.Nombre
                        .ToLower()
                        .Contains(nombre.ToLower()));

                    foreach (var c in resultado)
                    {
                        Console.WriteLine(c);
                    }

                    break;


                case 2:

                    Console.Write("Fecha: ");
                    DateTime fecha = DateTime.Parse(Console.ReadLine());

                    var citasFecha = citas
                        .Where(x => x.Fecha.Date == fecha.Date);


                    foreach (var c in citasFecha)
                    {
                        Console.WriteLine(c);
                    }

                    break;
            }
        }

    }
}
