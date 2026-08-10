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
