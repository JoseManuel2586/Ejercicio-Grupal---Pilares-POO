using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    public class Conferencia: Evento
    {
        public Conferencia(string nombre, string contacto, string notas) : base(nombre, contacto, notas)
        {
        }
    }
}
