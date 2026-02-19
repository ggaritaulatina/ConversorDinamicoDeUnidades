using System;
using System.Collections.Generic;

namespace ConversorUnidades.Entities
{
    class Unidad
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }

        public List<Conversion> Conversiones = new List<Conversion>();
    }
}
