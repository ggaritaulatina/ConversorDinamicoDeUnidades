using ConversorUnidades.Entities;
using ConversorUnidades.Datos;

namespace ConversorUnidades
{
    internal class Program
    {
        static List<Unidad> unidades = new List<Unidad>();
        static void Main(string[] args)
        {
            unidades = CargaDatos.CargarDatos();
            MenuPrincipal();
        }

        static void MenuPrincipal()
        {
            Console.Clear();
            Console.WriteLine("*************************");
            Console.WriteLine("**CONVERSOR DE UNIDADES**");
            Console.WriteLine("*************************");
            Console.WriteLine("*************************");
            
            foreach(Unidad uni in unidades)
            {
                Console.WriteLine($"*** {uni.Id}. {uni.Nombre} ***");
            }

            Console.WriteLine("*** 0. Salir          ***");
            Console.WriteLine("*************************");
            Console.WriteLine("*************************");

            char opt = Console.ReadKey().KeyChar;
            if (opt != '0')
            {
                MenuUnidad(opt);
            }
        }

        static void MenuUnidad(char opt)
        {
            Console.Clear();

            Unidad? unidadSeleccionada = unidades.Where(x => x.Id.ToString() == opt.ToString()).SingleOrDefault();
            if (unidadSeleccionada is null)
            {
                Console.WriteLine("La unidad seleccionada no existe. Trata de nuevo.");
                Console.ReadKey();
                MenuPrincipal();
            }

            Console.WriteLine("*************************");

            foreach (Conversion conv in unidadSeleccionada!.Conversiones)
            {
                Console.WriteLine($"*** {conv.Id}. {conv.Nombre} ***");
            }

            Console.WriteLine("*** 0. Atras          ***");
            Console.WriteLine("*************************");
            Console.WriteLine("*************************");

            char opt2 = Console.ReadKey().KeyChar;
            if (opt2 != '0')
            {
                ConvertirUnidad(opt, opt2);
            }

            Console.ReadKey();
            MenuPrincipal();
        }

        static void ConvertirUnidad(char opt, char opt2)
        {
            Console.Clear();
            Console.WriteLine("***********************************");
            Console.WriteLine("*** Digite el dato a convertir: ");
            Console.WriteLine("***********************************");
            string linea = Console.ReadLine()!;

            Unidad? unidadSeleccionada = unidades.Where(x => x.Id.ToString() == opt.ToString()).SingleOrDefault();
            if (unidadSeleccionada is null)
            {
                Console.WriteLine("La unidad seleccionada no existe. Trata de nuevo.");
                Console.ReadKey();
                MenuPrincipal();
            }

            Conversion? conversionSeleccionada = unidadSeleccionada!.Conversiones.Where(y => y.Id.ToString() == opt2.ToString()).SingleOrDefault();
            if (conversionSeleccionada is null)
            {
                Console.WriteLine("La conversion seleccionada no existe. Trata de nuevo.");
                Console.ReadKey();
                MenuUnidad(opt);
            }

            var resultado = conversionSeleccionada.Convertir(conversionSeleccionada.EsNumerico ? float.Parse(linea) : linea);

            Console.WriteLine($"El resultado es: { resultado }");
            Console.ReadKey();
            MenuUnidad(opt);
        }
    }
}
