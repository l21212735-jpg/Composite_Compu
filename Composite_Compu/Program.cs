namespace Composite_Compu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computadora compu = new Directorio("Tienda");
            Computadora paqueteLujo = new Paquetes("Paquete A", 0);
            Computadora paqueteRegu = new Paquetes("Paquete B", 0);
            Computadora paqueteEco = new Paquetes("Paquete C", 0);


            Computadora cpu1 = new Componentes("Intel Core i9 / Ryzen 9", 500);
            Computadora RAM1 = new Componentes("32GB – 64GB DDR5", 200);
            Computadora Disco1 = new Componentes("SSD NVMe 1TB–2TB", 150);
            Computadora GPU1 = new Componentes("RTX 4080 / 4090", 1000);
            Computadora Mouse1 = new Componentes("Gaming premium (Logitech G Pro, Razer)", 80);
            Computadora Teclado1 = new Componentes("Mecánico RGB premium", 120);
            Computadora Moni1 = new Componentes("4K / 144Hz", 500);

            Computadora cpu2 = new Componentes("Intel Core i5 / Ryzen 5", 200);
            Computadora RAM2 = new Componentes("16GB DDR4 / DDR5", 60);
            Computadora Disco2 = new Componentes("SSD 500GB – 1TB", 60);
            Computadora GPU2 = new Componentes("RTX 3060 / RX 6600", 300);
            Computadora Mouse2 = new Componentes("Gaming estándar", 30);
            Computadora Teclado2 = new Componentes("Membrana o mecánico básico", 50);
            Computadora Moni2 = new Componentes("1080p / 144Hz", 150);

            Computadora cpu3 = new Componentes("Intel i3 / Ryzen 3", 100);
            Computadora RAM3 = new Componentes("8GB DDR4", 30);
            Computadora Disco3 = new Componentes("HDD 1TB o SSD 256GB", 40);
            Computadora GPU3 = new Componentes("Integrada (Intel UHD / Vega)", 0);
            Computadora Mouse3 = new Componentes("Básico", 10);
            Computadora Teclado3 = new Componentes("Básico", 15);
            Computadora Moni3 = new Componentes("1080p / 60Hz", 80);


            paqueteLujo.AgregarHijo(cpu1);
            paqueteLujo.AgregarHijo(RAM1);
            paqueteLujo.AgregarHijo(Disco1);
            paqueteLujo.AgregarHijo(GPU1);
            paqueteLujo.AgregarHijo(Mouse1);
            paqueteLujo.AgregarHijo(Teclado1);
            paqueteLujo.AgregarHijo(Moni1);

            paqueteRegu.AgregarHijo(cpu2);
            paqueteRegu.AgregarHijo(RAM2);
            paqueteRegu.AgregarHijo(Disco2);
            paqueteRegu.AgregarHijo(GPU2);
            paqueteRegu.AgregarHijo(Mouse2);
            paqueteRegu.AgregarHijo(Teclado2);
            paqueteRegu.AgregarHijo(Moni2);

            paqueteEco.AgregarHijo(cpu3);
            paqueteEco.AgregarHijo(RAM3);
            paqueteEco.AgregarHijo(Disco3);
            paqueteEco.AgregarHijo(GPU3);
            paqueteEco.AgregarHijo(Mouse3);
            paqueteEco.AgregarHijo(Teclado3);
            paqueteEco.AgregarHijo(Moni3);


            compu.AgregarHijo(paqueteLujo);
            compu.AgregarHijo(paqueteRegu);
            compu.AgregarHijo(paqueteEco);

            Console.WriteLine($"El precio del catálogo de la {compu.Nombre} es {compu.ObtenerPrecio}");


            bool salir = false;

            while (!salir)
            {
                Console.WriteLine("\n===== MENÚ =====");
                Console.WriteLine("1. Paquete de lujo");
                Console.WriteLine("2. Paquete regular");
                Console.WriteLine("3. Paquete económico");
                Console.WriteLine("4. Salir");
                Console.Write("Selecciona una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.WriteLine("\n--- Paquete de Lujo ---");
                        Console.WriteLine($"{paqueteLujo.Nombre}");
                        Console.WriteLine($"{cpu1.Nombre}, ${cpu1.ObtenerPrecio}");
                        Console.WriteLine($"{RAM1.Nombre}, ${RAM1.ObtenerPrecio}");
                        Console.WriteLine($"{Disco1.Nombre}, ${Disco1.ObtenerPrecio}");
                        Console.WriteLine($"{GPU1.Nombre}, ${GPU1.ObtenerPrecio}");
                        Console.WriteLine($"{Mouse1.Nombre}, ${Mouse1.ObtenerPrecio}");
                        Console.WriteLine($"{Teclado1.Nombre}, ${Teclado1.ObtenerPrecio}");
                        Console.WriteLine($"{Moni1.Nombre}, ${Moni1.ObtenerPrecio}");
                        Console.WriteLine($"Total: ${paqueteLujo.ObtenerPrecio}");
                        Console.WriteLine("Presione Enter para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "2":
                        Console.WriteLine("\n--- Paquete Regular ---");
                        Console.WriteLine($"{paqueteRegu.Nombre}");
                        Console.WriteLine($"{cpu2.Nombre}, ${cpu2.ObtenerPrecio}");
                        Console.WriteLine($"{RAM2.Nombre}, ${RAM2.ObtenerPrecio}");
                        Console.WriteLine($"{Disco2.Nombre}, ${Disco2.ObtenerPrecio}");
                        Console.WriteLine($"{GPU2.Nombre}, ${GPU2.ObtenerPrecio}");
                        Console.WriteLine($"{Mouse2.Nombre}, ${Mouse2.ObtenerPrecio}");
                        Console.WriteLine($"{Teclado2.Nombre}, ${Teclado2.ObtenerPrecio}");
                        Console.WriteLine($"{Moni2.Nombre}, ${Moni2.ObtenerPrecio}");
                        Console.WriteLine($"Total: ${paqueteRegu.ObtenerPrecio}");
                        Console.WriteLine("Presione Enter para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                        break;

                    case "3":
                        Console.WriteLine("\n--- Paquete Económico ---");
                        Console.WriteLine($"{paqueteEco.Nombre}");
                        Console.WriteLine($"{cpu3.Nombre}, ${cpu3.ObtenerPrecio}");
                        Console.WriteLine($"{RAM3.Nombre}, ${RAM3.ObtenerPrecio}");
                        Console.WriteLine($"{Disco3.Nombre}, ${Disco3.ObtenerPrecio}");
                        Console.WriteLine($"{GPU3.Nombre}, ${GPU3.ObtenerPrecio}");
                        Console.WriteLine($"{Mouse3.Nombre}, ${Mouse3.ObtenerPrecio}");
                        Console.WriteLine($"{Teclado3.Nombre}, ${Teclado3.ObtenerPrecio}");
                        Console.WriteLine($"{Moni3.Nombre}, ${Moni3.ObtenerPrecio}");
                        Console.WriteLine($"Total: ${paqueteEco.ObtenerPrecio}");
                        Console.WriteLine("Presione Enter para continuar...");
                        Console.ReadLine();
                        Console.Clear();
                        Console.WriteLine($"Total: ${paqueteEco.ObtenerPrecio}");
                        break;

                    case "4":
                        salir = true;
                        Console.WriteLine("Saliendo del programa...");
                        break;

                    default:
                        Console.WriteLine("Opción no válida, intenta de nuevo.");
                        break;
                }
            }



        }
    }
}
