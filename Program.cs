// ETAPA 1

using System.Globalization;

const string CommerceName = "MAXI kiosco";
Console.Write("Nombre del cajero: ");
string cashierName = Console.ReadLine();
Console.WriteLine($"====={CommerceName}=====");
Console.WriteLine($"Bienvenido, {cashierName}. Caja abierta.");

// ETAPA 2

Console.Write("Nombre del producto: ");
string productName = Console.ReadLine();
Console.Write("Precio del producto: ");
decimal productPrice = decimal.Parse(Console.ReadLine());
Console.WriteLine($"Producto: {productName}, Precio: {productPrice}");
Console.ReadLine();

// ETAPA 3

int cantidadProductos = 0;
decimal totalProductos = 0;
int option;

do
{
    Console.WriteLine("Que desea hacer?: 1. Cargar producto  2. Cerrar la ventana");
    option = int.Parse(Console.ReadLine());

    switch (option)
    {
        case 1:
            Console.Write("Nombre del producto: ");
            string productName2 = Console.ReadLine();

            Console.Write("Precio del producto: ");
            decimal productPrice2 = decimal.Parse(Console.ReadLine());

            cantidadProductos++;
            totalProductos += productPrice2; // Acumulamos el precio del producto al total

            Console.WriteLine($"Producto '{productName2}' agregado.");

            break;

        case 2:
            Console.WriteLine("Cerrando la ventana...");
            Console.WriteLine($"Productos cargados hasta ahora: {cantidadProductos}");
            Console.WriteLine($"Total acumulado: ${totalProductos}");
            Console.ReadLine();
            break;

        default:
            Console.WriteLine("Opción inválida. Intente de nuevo.");
            break;
    }
} while (option != 2); //lo va a hacer mientras la opcion no sea la 2

// ETAPA 4

const double percentage1 = 0.10;
const double percentage2 = 0.05;

if (totalProductos > 500000)
{
    Console.WriteLine("Se aplicará un descuento del 10%");
    Console.WriteLine($"Subtotal: ${totalProductos}");
    Console.WriteLine($"Descuento: ${totalProductos * (decimal)percentage1}");
    Console.WriteLine($"Total a pagar: ${totalProductos - (totalProductos * (decimal)percentage1)}");
    Console.ReadLine();
}
else if (totalProductos > 20000) {
    Console.WriteLine("Se aplicará un descuento del 5%");
    Console.WriteLine($"Subtotal: ${totalProductos}");
    Console.WriteLine($"Descuento: ${totalProductos * (decimal)percentage2}");
    Console.WriteLine($"Total a pagar: ${totalProductos - (totalProductos * (decimal)percentage2)}");
    Console.ReadLine();
}
else
{
    Console.WriteLine("No se aplicará ningún descuento.");
    Console.WriteLine($"Total a pagar: ${totalProductos}");
    Console.ReadLine();
}