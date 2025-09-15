namespace Tienda
{
    public class Solucion
    {
        public static void Ejecutar()
        {
            // Arrays para productos, precios y stock
            string[] productos = { "Alfajor", "Colombina", "Bombon", "Chicle" };
            int[] precios = { 2500, 800, 600, 600 };
            int[] stock = { 10, 20, 15, 30 };

            List<string> historial = new List<string>();
            int totalCompra = 0;
            string seguirComprando;

            do
            {
                Console.Clear();
                MostrarProductos(productos, precios, stock);

                Console.Write("\nElige un producto por número: ");
                int opcion;
                if (int.TryParse(Console.ReadLine(), out opcion) && opcion >= 1 && opcion <= productos.Length)
                {
                    int index = opcion - 1;
                    Console.Write($"¿Cuántas unidades de {productos[index]} quieres? ");
                    int cantidad;
                    if (int.TryParse(Console.ReadLine(), out cantidad))
                    {
                        if (cantidad > 0 && cantidad <= stock[index])
                        {
                            int subtotal = cantidad * precios[index];
                            totalCompra += subtotal;
                            stock[index] -= cantidad;
                            historial.Add($"{productos[index]} x{cantidad} - Subtotal: ${subtotal}");
                            Console.WriteLine("Compra realizada con éxito.");
                        }
                        else
                        {
                            Console.WriteLine("No hay suficiente stock para esa cantidad.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Cantidad inválida.");
                    }
                }
                else
                {
                    Console.WriteLine("Opción no válida.");
                }

                Console.Write("\n¿Deseas seguir comprando? (s/n): ");
                seguirComprando = Console.ReadLine().ToLower();

            } while (seguirComprando == "s");

            double descuento = (totalCompra > 20000) ? 0.2 :
                               (totalCompra > 10000) ? 0.1 : 0.0;

            double totalConDescuento = totalCompra - (totalCompra * descuento);

            Console.Clear();
            MostrarTicket(historial, totalCompra, descuento, totalConDescuento);
        }

        // Métodos auxiliares
        public static void MostrarProductos(string[] productos, int[] precios, int[] stock)
        {
            Console.WriteLine("=== TIENDA DE ANA ===");
            Console.WriteLine("Productos disponibles:");
            for (int i = 0; i < productos.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {productos[i]} - ${precios[i]} (Stock: {stock[i]})");
            }
        }

        public static void MostrarTicket(List<string> historial, int totalCompra, double descuento, double totalConDescuento)
        {
            Console.WriteLine("=== TICKET DE COMPRA ===");
            foreach (string item in historial)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine($"\nTotal: ${totalCompra}");
            if (descuento > 0)
            {
                Console.WriteLine($"Descuento aplicado: {descuento * 100}%");
            }
            Console.WriteLine($"Total a pagar: ${totalConDescuento}");
            Console.WriteLine("\n¡Gracias por comprar en la tienda de Ana!");
        }
    }
}