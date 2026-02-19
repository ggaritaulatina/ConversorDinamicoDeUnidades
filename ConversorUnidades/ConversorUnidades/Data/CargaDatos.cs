using ConversorUnidades.Entities;
using System;
using System.Collections.Generic;

namespace ConversorUnidades.Datos
{
    static class CargaDatos
    {
        public static List<Unidad> CargarDatos()
        {
            List<Unidad> misDatos = new List<Unidad>
            {
                new Unidad
                {
                    Id = 1,
                    Nombre = "Distancia",
                    Conversiones = new List<Conversion>()
                    {
                        new Conversion
                        {
                            Id = 1,
                            Nombre = "Metros a Kilometros",
                            EsNumerico = true,
                            Convertir = m => m / 1000
                        }
                    }
                },
                new Unidad
                {
                    Id = 2,
                    Nombre = "Temperatura",
                    Conversiones = new List<Conversion>()
                    {
                        new Conversion
                        {
                            Id = 1,
                            Nombre = "Centigrados a Farengeight",
                            EsNumerico = true,
                            Convertir = m => m / 1000
                        }
                    }
                }
            };
            return misDatos;
        }
    }
}
