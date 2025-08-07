using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    public class GestorDeReservas
    {
        public List<Reserva> reservas = new List<Reserva>();


        public void AgregarReserva(Reserva reserva)
        {
            bool rev = reservas.Any(review => review.Sala == reserva.Sala && review.Estado == Sala.EstadoReserva.Confirmada);
            if (rev)
            {
                reserva.Estado = Sala.EstadoReserva.Rechazada;
                Console.WriteLine("No se puede reservar la misma sala 2 veces");
            }
            else
            {
                reserva.ProcesarReserva();
                if(reserva.Estado == Sala.EstadoReserva.Rechazada)
                {
                    Console.WriteLine("Reserva Rechazada");
                }
                else
                {
                    Console.WriteLine("Reserva realizada con Exito");
                }
            }
            reservas.Add(reserva);
        }

        public void ListarReservas()
        {
            foreach(var res in reservas)
            {
                Console.WriteLine("----------------------------------------------------------------------------");
                Console.WriteLine($"Sala: {res.Sala.nombre}, Evento: {res.Evento.nombre}, Estado: {res.Estado}");
            }
        }
    }
}
