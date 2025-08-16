using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TAREA_5___BASE_DATOS.Models
{
    public class Planta
    {
        public int? PlantaID { get; set; }
        public string? Nombre { get; set; }
        public string? Origen { get; set; }
        public string? Especie { get; set; }
        public int? AlturaMaxima { get; set; }
        public string? Notas { get; set; }
        public string? ImagenURL { get; set; }

    }
}