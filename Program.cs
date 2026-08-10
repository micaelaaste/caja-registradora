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
decimal newTotal;

if (totalProductos > 500000)
{
    newTotal = totalProductos - (totalProductos * (decimal)percentage1);
    Console.WriteLine("Se aplicará un descuento del 10%");
    Console.WriteLine($"Subtotal: ${totalProductos}");
    Console.WriteLine($"Descuento: ${totalProductos * (decimal)percentage1}");
    Console.WriteLine($"Total a pagar: ${totalProductos - (totalProductos * (decimal)percentage1)}");
    Console.ReadLine();
}
else if (totalProductos > 20000) {

    newTotal = totalProductos - (totalProductos * (decimal)percentage2);
    Console.WriteLine("Se aplicará un descuento del 5%");
    Console.WriteLine($"Subtotal: ${totalProductos}");
    Console.WriteLine($"Descuento: ${totalProductos * (decimal)percentage2}");
    Console.WriteLine($"Total a pagar: ${totalProductos - (totalProductos * (decimal)percentage2)}");
    Console.ReadLine();
}
else
{
    newTotal = totalProductos;
    Console.WriteLine("No se aplicará ningún descuento.");
    Console.WriteLine($"Total a pagar: ${totalProductos}");
    Console.ReadLine();
}

// ETAPA 5

bool validOption;
int paymentOption;
double charge = 0.15;

do {
    Console.WriteLine("Seleccione el metodo de pago: 1. Efectivo  2. Debito  3. Credito");
    paymentOption = int.Parse(Console.ReadLine());

    switch (paymentOption)
    {
        case 1:
            Console.WriteLine("Se aplica un 10% de descuento por pago en efectivo.");
            Console.WriteLine($"Total: ${newTotal - (newTotal * (decimal)percentage1)}");
            validOption = true;
            Console.ReadLine();
            break;

        case 2:
            Console.WriteLine("No se aplica ningún descuento por pago con tarjeta de débito.");
            Console.WriteLine($"Total: ${newTotal}");
            validOption = true;
            Console.ReadLine();
            break;

        case 3:
            Console.WriteLine("Se aplica un 15% de recargo por pago con tarjeta de crédito.");
            Console.WriteLine($"Total: ${newTotal + (newTotal * (decimal)charge)}");
            validOption = true;
            Console.ReadLine();
            break;
        default:
            Console.WriteLine("Opción inválida. Intente de nuevo.");
            validOption = false;
            Console.ReadLine();
            break;
    }
} while (!validOption);