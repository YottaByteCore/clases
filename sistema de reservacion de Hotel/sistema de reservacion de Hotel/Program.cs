using System;
using System.Collections.Generic;


// ABSTRACCIÓN

abstract class Persona
{
    public string Nombre { get; set; }
    public string Cedula { get; set; }

    public abstract void MostrarInfo();
}


// HERENCIA

class Cliente : Persona
{
    public override void MostrarInfo()
    {
        Console.WriteLine($"Cliente: {Nombre}, Cédula: {Cedula}");
    }
}


// ENCAPSULAMIENTO

class Habitacion
{
    public int Numero { get; private set; }
    private bool disponible;

    public bool Disponible => disponible;

    public Habitacion(int numero)
    {
        Numero = numero;
        disponible = true;
    }

    public bool Reservar()
    {
        if (!disponible)
            return false;

        disponible = false;
        return true;
    }

    public void Liberar()
    {
        disponible = true;
    }

    public void MostrarInfo()
    {
        Console.WriteLine($"Habitación {Numero} - {(disponible ? "Disponible" : "Ocupada")}");
    }
}


// POLIMORFISMO

class Reserva
{
    public Cliente Cliente { get; set; }
    public Habitacion Habitacion { get; set; }

    public virtual bool ConfirmarReserva()
    {
        if (Habitacion.Reservar())
        {
            Console.WriteLine("Reserva confirmada.");
            return true;
        }

        Console.WriteLine("Habitación no disponible.");
        return false;
    }

    public virtual void MostrarReserva()
    {
        Console.WriteLine($"{Cliente.Nombre} - Habitación {Habitacion.Numero}");
    }
}

class ReservaVIP : Reserva
{
    public override bool ConfirmarReserva()
    {
        if (Habitacion.Reservar())
        {
            Console.WriteLine("Reserva VIP confirmada con beneficios especiales.");
            return true;
        }

        Console.WriteLine("Habitación no disponible.");
        return false;
    }

    public override void MostrarReserva()
    {
        Console.WriteLine($"{Cliente.Nombre} - Habitación {Habitacion.Numero} (VIP)");
    }
}


// PROGRAMA PRINCIPAL

class Program
{
    static List<Habitacion> habitaciones = new List<Habitacion>();
    static List<Reserva> reservas = new List<Reserva>();

    static void Main()
    {
        // Habitaciones predefinidas 
        for (int i = 1; i <= 30; i++)
        {
            habitaciones.Add(new Habitacion(i));
        }

        int opcion;

        do
        {
            Console.WriteLine("\n--- SISTEMA DE HOTEL ---");
            Console.WriteLine("1. Ver habitaciones");
            Console.WriteLine("2. Crear reserva");
            Console.WriteLine("3. Ver reservas");
            Console.WriteLine("4. Modificar reserva");
            Console.WriteLine("5. Cancelar reserva");
            Console.WriteLine("6. Salir");
            Console.Write("Opción: ");
            opcion = int.Parse(Console.ReadLine());

            switch (opcion)
            {
                case 1: MostrarHabitaciones(); break;
                case 2: CrearReserva(); break;
                case 3: VerReservas(); break;
                case 4: ModificarReserva(); break;
                case 5: CancelarReserva(); break;
            }

        } while (opcion != 6);
    }

    static void MostrarHabitaciones()
    {
        Console.WriteLine("\n--- HABITACIONES ---");
        foreach (var h in habitaciones)
        {
            h.MostrarInfo();
        }
    }

    static void CrearReserva()
    {
        Console.Write("Nombre: ");
        string nombre = Console.ReadLine();

        Console.Write("Cédula: ");
        string cedula = Console.ReadLine();

        Cliente cliente = new Cliente { Nombre = nombre, Cedula = cedula };

        MostrarHabitaciones();

        Console.Write("Seleccione número de habitación: ");
        int num = int.Parse(Console.ReadLine());

        Habitacion hab = habitaciones.Find(h => h.Numero == num);

        if (hab == null)
        {
            Console.WriteLine("Habitación inválida.");
            return;
        }

        Console.Write("¿VIP? (s/n): ");
        string tipo = Console.ReadLine();

        Reserva reserva = (tipo.ToLower() == "s") ? new ReservaVIP() : new Reserva();

        reserva.Cliente = cliente;
        reserva.Habitacion = hab;

        if (reserva.ConfirmarReserva())
        {
            reservas.Add(reserva);
        }
    }

    static void VerReservas()
    {
        Console.WriteLine("\n--- RESERVAS ---");

        for (int i = 0; i < reservas.Count; i++)
        {
            Console.Write($"{i + 1}. ");
            reservas[i].MostrarReserva();
        }
    }

    static void ModificarReserva()
    {
        VerReservas();

        Console.Write("Seleccione reserva: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index < 0 || index >= reservas.Count)
        {
            Console.WriteLine("Inválido.");
            return;
        }

        Console.Write("Nuevo nombre: ");
        reservas[index].Cliente.Nombre = Console.ReadLine();

        Console.WriteLine("Reserva actualizada.");
    }

    static void CancelarReserva()
    {
        VerReservas();

        Console.Write("Seleccione reserva a cancelar: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        if (index < 0 || index >= reservas.Count)
        {
            Console.WriteLine("Inválido.");
            return;
        }

        reservas[index].Habitacion.Liberar();
        reservas.RemoveAt(index);

        Console.WriteLine("Reserva cancelada.");
    }
}