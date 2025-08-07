using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    public class SalaComun: Sala
    {
     public bool proyector;
        
     public SalaComun(string nombre, int capacidad, string ubicacion, bool proyector): base (nombre, capacidad, ubicacion) {
            this.proyector = proyector;
        }

        public override EstadoReserva Reservar(Evento evento)
        {
            if(evento is Clase)
            {
                return EstadoReserva.Confirmada;
            }
            else
            {
                Console.WriteLine("Esta sala solo admite eventos de enseñanza");
                return EstadoReserva.Rechazada;
            }
        }
    }
}
