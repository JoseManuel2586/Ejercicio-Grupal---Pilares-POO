using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POO_en_Grupos
{
    
    public class Evento
    {
        public string nombre {  get; set; }
        private string contacto { get; set; }
        private string notas { get; set; }

        public Evento(string nombre, string contacto, string notas)
        {
            this.nombre = nombre;
            this.contacto = contacto;
            this.notas = notas;
        }        
    }
}
