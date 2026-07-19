//Lia Marie Guzman 2025-0948//

using System;
using System.Collections.Generic;
using System.Linq;

namespace ControlCitasSalonBelleza
{

    // ================= CLASE SERVICIO =================

    class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public decimal Precio { get; set; }


        public Servicio(int id, string nombre, decimal precio)
        {
            Id = id;
            Nombre = nombre;
            Precio = precio;
        }


        public override string ToString()
        {
            return $"ID: {Id} | Servicio: {Nombre} | Precio: RD${Precio}";
        }
    }



    // ================= CLASE CLIENTE =================

    class Cliente
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }


        public Cliente(int id, string nombre, string telefono)
        {
            Id = id;
            Nombre = nombre;
            Telefono = telefono;
        }


        public override string ToString()
        {
            return $"ID: {Id} | Cliente: {Nombre} | Teléfono: {Telefono}";
        }
    }



    // ================= CLASE CITA =================

    class Cita
    {
        public int Id { get; set; }
        public Cliente Cliente { get; set; }
        public Servicio Servicio { get; set; }
        public DateTime Fecha { get; set; }
        public string Estado { get; set; }


        public Cita(int id, Cliente cliente, Servicio servicio, DateTime fecha)
        {
            Id = id;
            Cliente = cliente;
            Servicio = servicio;
            Fecha = fecha;
            Estado = "Activa";
        }


        public void Cancelar()
        {
            Estado = "Cancelada";
        }


        public override string ToString()
        {
            return $"ID Cita: {Id} | Cliente: {Cliente.Nombre} | Servicio: {Servicio.Nombre} | Fecha: {Fecha.ToShortDateString()} | Estado: {Estado}";
        }

    }




    // ------------------ BASE DE DATOS EN MEMORIA ---------------------

    class BaseDatos
    {
        public static List<Servicio> Servicios = new List<Servicio>();

        public static List<Cliente> Clientes = new List<Cliente>();

        public static List<Cita> Citas = new List<Cita>();
    }





    // ================= GESTION SERVICIOS =================

    class GestionServicios
    {

        public void Agregar(Servicio servicio)
        {
            BaseDatos.Servicios.Add(servicio);
        }


        public List<Servicio> Listar()
        {
            return BaseDatos.Servicios;
        }


        public Servicio Buscar(int id)
        {
            return BaseDatos.Servicios
                .FirstOrDefault(x => x.Id == id);
        }


        public void Modificar(int id, string nombre, decimal precio)
        {
            Servicio servicio = Buscar(id);

            if (servicio != null)
            {
                servicio.Nombre = nombre;
                servicio.Precio = precio;
            }
        }


        public void Eliminar(int id)
        {
            Servicio servicio = Buscar(id);

            if (servicio != null)
            {
                BaseDatos.Servicios.Remove(servicio);
            }
        }

    }




    // ================= GESTION CLIENTES =================

    class GestionClientes
    {

        public void Agregar(Cliente cliente)
        {
            BaseDatos.Clientes.Add(cliente);
        }


        public List<Cliente> Listar()
        {
            return BaseDatos.Clientes;
        }


        public Cliente Buscar(int id)
        {
            return BaseDatos.Clientes
                .FirstOrDefault(x => x.Id == id);
        }


        public void Modificar(int id, string nombre, string telefono)
        {
            Cliente cliente = Buscar(id);

            if (cliente != null)
            {
                cliente.Nombre = nombre;
                cliente.Telefono = telefono;
            }
        }


        public void Eliminar(int id)
        {
            Cliente cliente = Buscar(id);

            if (cliente != null)
            {
                BaseDatos.Clientes.Remove(cliente);
            }
        }

    }





    // ================= GESTION CITAS =================

    class GestionCitas
    {

        public void Agregar(Cita cita)
        {
            BaseDatos.Citas.Add(cita);
        }


        public List<Cita> Listar()
        {
            return BaseDatos.Citas;
        }


        public Cita Buscar(int id)
        {
            return BaseDatos.Citas
                .FirstOrDefault(x => x.Id == id);
        }


        public List<Cita> BuscarPorFecha(DateTime fecha)
        {
            return BaseDatos.Citas
                .Where(x => x.Fecha.Date == fecha.Date)
                .ToList();
        }


        public void Cancelar(int id)
        {
            Cita cita = Buscar(id);

            if (cita != null)
            {
                cita.Cancelar();
            }
        }

    }


    class Program
    {

        static GestionServicios gestionServicios = new GestionServicios();

        static GestionClientes gestionClientes = new GestionClientes();

        static GestionCitas gestionCitas = new GestionCitas();



        static int idServicio = 1;

        static int idCliente = 1;

        static int idCita = 1;




        static void Main(string[] args)
        {

            int opcion = -1;


            while (opcion != 0)
            {

                try
                {

                    Console.WriteLine("\n====== CONTROL DE CITAS SALÓN DE BELLEZA ======");
                    Console.WriteLine("1. Servicios");
                    Console.WriteLine("2. Clientes");
                    Console.WriteLine("3. Citas");
                    Console.WriteLine("4. Buscar");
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
                            BuscarGeneral();
                            break;


                        case 0:
                            Console.WriteLine("Aplicación cerrada.");
                            break;


                        default:
                            Console.WriteLine("Opción incorrecta.");
                            break;

                    }


                }

                catch (Exception error)
                {
                    Console.WriteLine("Error: " + error.Message);
                }


            }

        }

        // MENUS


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

                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();

                    Console.Write("Precio: ");
                    decimal precio = decimal.Parse(Console.ReadLine());


                    gestionServicios.Agregar(
                        new Servicio(idServicio++, nombre, precio)
                    );

                    Console.WriteLine("Servicio agregado.");

                    break;



                case 2:

                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());

                    Console.Write("Nuevo nombre: ");
                    nombre = Console.ReadLine();

                    Console.Write("Nuevo precio: ");
                    precio = decimal.Parse(Console.ReadLine());


                    gestionServicios.Modificar(id, nombre, precio);

                    break;



                case 3:

                    Console.Write("ID: ");
                    id = int.Parse(Console.ReadLine());

                    gestionServicios.Eliminar(id);

                    break;



                case 4:

                    foreach (var s in gestionServicios.Listar())
                        Console.WriteLine(s);

                    break;

            }

        }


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

                    Console.Write("Nombre: ");
                    string nombre = Console.ReadLine();


                    Console.Write("Teléfono: ");
                    string telefono = Console.ReadLine();


                    gestionClientes.Agregar(
                        new Cliente(idCliente++, nombre, telefono)
                    );

                    break;



                case 2:

                    Console.Write("ID: ");
                    int id = int.Parse(Console.ReadLine());


                    Console.Write("Nombre nuevo: ");
                    nombre = Console.ReadLine();


                    Console.Write("Teléfono nuevo: ");
                    telefono = Console.ReadLine();


                    gestionClientes.Modificar(id, nombre, telefono);

                    break;



                case 3:

                    Console.Write("ID: ");
                    id = int.Parse(Console.ReadLine());

                    gestionClientes.Eliminar(id);

                    break;



                case 4:

                    foreach (var c in gestionClientes.Listar())
                        Console.WriteLine(c);

                    break;

            }

        }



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

                    Console.Write("ID Cliente: ");
                    int clienteId = int.Parse(Console.ReadLine());


                    Console.Write("ID Servicio: ");
                    int servicioId = int.Parse(Console.ReadLine());


                    Cliente cliente = gestionClientes.Buscar(clienteId);

                    Servicio servicio = gestionServicios.Buscar(servicioId);



                    if (cliente != null && servicio != null)
                    {

                        Console.Write("Fecha (dd/mm/yyyy): ");
                        DateTime fecha = DateTime.Parse(Console.ReadLine());


                        gestionCitas.Agregar(
                            new Cita(idCita++, cliente, servicio, fecha)
                        );


                        Console.WriteLine("Cita creada.");

                    }
                    else
                    {
                        Console.WriteLine("Datos inválidos.");
                    }

                    break;




                case 2:

                    Console.Write("ID Cita: ");
                    int id = int.Parse(Console.ReadLine());

                    gestionCitas.Cancelar(id);

                    break;



                case 3:

                    foreach (var c in gestionCitas.Listar())
                        Console.WriteLine(c);

                    break;

            }

        }



        // BUSQUEDA;


        static void BuscarGeneral()
        {

            Console.WriteLine("1. Buscar cliente por nombre");
            Console.WriteLine("2. Buscar cita por fecha");


            int op = int.Parse(Console.ReadLine());



            if (op == 1)
            {

                Console.Write("Nombre: ");

                string nombre = Console.ReadLine();


                var resultado = BaseDatos.Clientes
                    .Where(x => x.Nombre.ToLower()
                    .Contains(nombre.ToLower()));


                foreach (var c in resultado)
                    Console.WriteLine(c);

            }


            else if (op == 2)
            {

                Console.Write("Fecha: ");

                DateTime fecha = DateTime.Parse(Console.ReadLine());


                foreach (var c in gestionCitas.BuscarPorFecha(fecha))
                    Console.WriteLine(c);

            }

        }

    }

}
