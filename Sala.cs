using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    public abstract class Sala
    {
        public enum EstadoReserva
        {
            Confirmada,
            Rechazada,
            Pendiente
        }

        public string nombre;
        public int capacidad;
        public string ubicacion;

        public Sala(string nombre, int capacidad, string ubicacion)
        {
            this.nombre = nombre;
            this.capacidad = capacidad;
            this.ubicacion = ubicacion;
        }

        public abstract EstadoReserva Reservar(Evento evento);
    }
}
