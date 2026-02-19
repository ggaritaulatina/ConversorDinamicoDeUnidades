using System;
using System.Collections.Generic;

namespace ConversorUnidades.Entities
{
    class Conversion
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public bool EsNumerico { get; set; }

        public Func<dynamic, dynamic>? Convertir;
    }
}
