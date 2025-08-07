using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    public class Laboratorio : Sala
    {
        public bool computadoras;

        public Laboratorio(string nombre, int capacidad, string ubicacion, bool computadoras) : base(nombre, capacidad, ubicacion)
        {
            this.computadoras = computadoras;
        }
        public override EstadoReserva Reservar(Evento evento)
        {
            if (evento is Practica)
            {
                return EstadoReserva.Confirmada;
            }
            else
            {
                Console.WriteLine("Esta sala solo admite eventos de Practicas");
                return EstadoReserva.Rechazada;
            }
        }
    }
}
