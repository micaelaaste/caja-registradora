
// ETAPA 1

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
            totalProductos += productPrice2; // Acumula el precio del producto al total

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
decimal discountAmount = 0;

if (totalProductos > 50000)
{
    discountAmount = totalProductos * (decimal)percentage1;
    newTotal = totalProductos - discountAmount;
    Console.WriteLine("Se aplicará un descuento del 10%");
    Console.WriteLine($"Subtotal: ${totalProductos}");
    Console.WriteLine($"Descuento: ${discountAmount}");
    Console.WriteLine($"Total a pagar: ${newTotal}");
    Console.ReadLine();
}
 else if (totalProductos > 20000) {

    discountAmount = totalProductos * (decimal)percentage2;
    newTotal = totalProductos - discountAmount;
    Console.WriteLine("Se aplicará un descuento del 5%");
    Console.WriteLine($"Subtotal: ${totalProductos}");
    Console.WriteLine($"Descuento: ${discountAmount}");
    Console.WriteLine($"Total a pagar: ${newTotal}");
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
decimal cashDiscount = 0;
decimal totalWithCharge = 0;
decimal total;


do {
    Console.WriteLine("Seleccione el metodo de pago: 1. Efectivo  2. Debito  3. Credito");
    paymentOption = int.Parse(Console.ReadLine());

    switch (paymentOption)
    {
        case 1:

            cashDiscount = newTotal * (decimal)percentage1;
            total = newTotal - cashDiscount;
            Console.WriteLine("Se aplica un 10% de descuento por pago en efectivo.");
            Console.WriteLine($"Total: ${total}");
            validOption = true;
            Console.ReadLine();
            break;

        case 2:
            total = newTotal;
            Console.WriteLine("No se aplica ningún descuento por pago con tarjeta de débito.");
            Console.WriteLine($"Total: ${total}");
            validOption = true;
            Console.ReadLine();
            break;

        case 3:
            totalWithCharge = newTotal * (decimal)charge;
            total = newTotal + totalWithCharge;
            Console.WriteLine("Se aplica un 15% de recargo por pago con tarjeta de crédito.");
            Console.WriteLine($"Total: ${total}");
            validOption = true;
            Console.ReadLine();
            break;
        default:

            total = 0;
            Console.WriteLine("Opción inválida. Intente de nuevo.");
            validOption = false;
            Console.ReadLine();
            break;
    }
} while (!validOption);

// ETAPA 6

for (int i = 0; i < 10; i++)
{
    Console.Write("=");
}
Console.WriteLine();

Console.WriteLine($"{CommerceName}");
Console.WriteLine($"Cajero: {cashierName}");
Console.WriteLine($"Productos: {cantidadProductos}");
Console.WriteLine($"Subtotal: {totalProductos}");
if (discountAmount > 0 || cashDiscount > 0)
{
    decimal descuentoTotal = discountAmount + cashDiscount;
    Console.WriteLine($"Descuento: ${descuentoTotal}");
}
if (totalWithCharge > 0)
{
    Console.WriteLine($"Recargo: {totalWithCharge}");
}
Console.WriteLine($"TOTAL: ${total}");

Console.ReadLine();