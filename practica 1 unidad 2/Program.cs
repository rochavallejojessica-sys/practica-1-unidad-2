namespace practica_1_unidad_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}

class Persona
{
    public string Nombre { get; set; }
    public int Edad { get; set; }
}

class Program
{
    static void Main(string[] args)
    {
        // VARIABLES
        int cantidadPersonas = 0;
        List<Persona> listaTodas = new List<Persona>();

        Console.WriteLine("=== REGISTRO DE PERSONAS ===");

     
        while (true)
        {
            Console.Write("Ingrese la cantidad de personas a registrar: ");
            string entrada = Console.ReadLine();

           
            if (int.TryParse(entrada, out cantidadPersonas) && cantidadPersonas >= 1)
            {
                break; // El dato es correcto, salimos del bucle
            }
            else
            {
                Console.WriteLine("⚠️  Error: Ingrese un número entero válido (mayor o igual a 1).");
            }
        }

        for (int i = 0; i < cantidadPersonas; i++)
        {
            Console.WriteLine($"\n--- Datos de la persona #{i + 1} ---");

           
            Console.Write("Nombre: ");
            string nombreIngresado = Console.ReadLine();

            int edadIngresada = 0;
            while (true)
            {
                Console.Write("Edad: ");
                string entradaEdad = Console.ReadLine();

                if (int.TryParse(entradaEdad, out edadIngresada) && edadIngresada >= 0)
                {
                    break; // Edad válida
                }
                else
                {
                    Console.WriteLine("Error: La edad debe ser un número válido.");
                }
            }

            
            listaTodas.Add(new Persona { Nombre = nombreIngresado, Edad = edadIngresada });
        }

        Console.WriteLine("\n==========================================");

       

        if (cantidadPersonas == 1)
        {
        
            Persona p = listaTodas[0];
            string estado = (p.Edad >= 18) ? "Mayor de edad" : "Menor de edad";

            Console.WriteLine($"RESULTADO INDIVIDUAL:");
            Console.WriteLine($"Nombre: {p.Nombre} | Edad: {p.Edad} -> {estado}");
        }
        else
        {
           

       
            Console.WriteLine("LISTA GENERAL DE REGISTRADOS:");
            foreach (var p in listaTodas)
            {
                Console.WriteLine($"- {p.Nombre} ({p.Edad} años)");
            }

            
            List<Persona> mayores = new List<Persona>();
            List<Persona> menores = new List<Persona>();

            foreach (var p in listaTodas)
            {
                if (p.Edad >= 18)
                    mayores.Add(p);
                else
                    menores.Add(p);
            }

            Console.WriteLine("\n--- CLASIFICACIÓN ---");

            // 6.3 y 6.4 Mostrar listas solo si tienen datos

            if (mayores.Count > 0)
            {
                Console.WriteLine("\n[ MAYORES DE EDAD ]");
                foreach (var p in mayores)
                {
                    Console.WriteLine($"-> {p.Nombre} ({p.Edad} años)");
                }
            }

            if (menores.Count > 0)
            {
                Console.WriteLine("\n[ MENORES DE EDAD ]");
                foreach (var p in menores)
                {
                    Console.WriteLine($"-> {p.Nombre} ({p.Edad} años)");
                }
            }
        }

        Console.WriteLine("\nPresione cualquier tecla para salir...");
        Console.ReadKey();
    }
}