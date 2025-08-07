using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    public class Reserva
    {

        public Sala Sala { get; set; }
        public Evento Evento { get; set; }
        public Sala.EstadoReserva Estado { get; set; }

        public Reserva(Sala sala, Evento evento)
        {
            this.Sala = sala;
            this.Evento = evento;
            this.Estado = Sala.EstadoReserva.Pendiente;
        }

        public void ProcesarReserva()
        {
            Estado = Sala.Reservar(Evento);
        }
    }
}
