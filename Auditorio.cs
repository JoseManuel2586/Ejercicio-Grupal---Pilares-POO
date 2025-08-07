using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    public class Auditorio: Sala
    {
        public bool equipoDeSonido;

        public Auditorio(string nombre, int capacidad, string ubicacion, bool equipoDeSonido) : base(nombre, capacidad, ubicacion)
        {
            this.equipoDeSonido = equipoDeSonido;
        }
        public override EstadoReserva Reservar(Evento evento)
        {
            if (evento is Conferencia)
            {
                return EstadoReserva.Confirmada;
            }
            else
            {
                Console.WriteLine("Esta sala solo admite eventos de Conferencia");
                return EstadoReserva.Rechazada;
            }
        }
    }
}
