using System;

namespace ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===== SISTEMA DE RESERVAS =====");

            Console.WriteLine("Seleccione el Tipo de Reserva (1: Solo Evento, 2: Con Catering, 3: Full):");
            int tipoReserva = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese Nombre del Cliente:");
            string nombre = Console.ReadLine();

            Console.WriteLine("Ingrese Cantidad de Invitados:");
            int invitados = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Ingrese Cantidad de Horas:");
            int horas = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("¿Requiere servicio de Mozos? (S/N):");
            bool requiereMozos = Console.ReadLine().ToUpper() == "S";

            Console.WriteLine("Ingrese el Día de la semana (V: Viernes, S: Sábado, D: Domingo):");
            char dia = Convert.ToChar(Console.ReadLine().ToUpper());

            char tipoMenu = 'N';
            int cantidadAnimaciones = 0;

            if (tipoReserva == 2 || tipoReserva == 3)
            {
                Console.WriteLine("Seleccione Tipo de Menú (B: Básico, P: Premium):");
                tipoMenu = Convert.ToChar(Console.ReadLine().ToUpper());
            }

            if (tipoReserva == 3)
            {
                Console.WriteLine("Ingrese la Cantidad de Animaciones:");
                cantidadAnimaciones = Convert.ToInt32(Console.ReadLine());
            }

            Reserva reserva = new Reserva(nombre, invitados, horas, requiereMozos, dia, tipoReserva, tipoMenu, cantidadAnimaciones);

            Console.Clear();
            Console.WriteLine("===== RESUMEN DE LA RESERVA =====");
            Console.WriteLine(reserva.ObtenerResumen());
            Console.WriteLine("=================================");
            Console.ReadKey();
        }
    }
}
