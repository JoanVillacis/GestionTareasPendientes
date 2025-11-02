using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionTareasPendientes.Class
{
    public class Tarea
    {
        public String Nombre { get; set; }

        public Tarea(String nombre)
        {
            Nombre = nombre;
        }

        public String GetInfo()
        {
            return "Tarea: " + Nombre;
        }
    }
}
