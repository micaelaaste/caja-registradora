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

