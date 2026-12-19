var precios = new List<decimal> { 150, 800, 320, 1200, 450 };

// Consulta LINQ con expresión lambda. Language Integrated Query (LINQ).
// Lenguaje de consulta integrado en C# para trabajar con colecciones de datos

// Expression Lambda
// 1. Lambda Expression
// 2. Statement Lambda

//  ToList() si necesitas materializar los resultados en una lista inmediatamente 
var preciosFiltradosMethodSyntax = precios
    .Where(p => p > 300)
    .OrderByDescending(p => p)
    .ToList();

// Mostrar resultados
Console.WriteLine("Precios filtrados (Method Syntax):");
foreach (var precio in preciosFiltradosMethodSyntax)
{
    Console.WriteLine(precio);
}

// preciosFiltradosQuerySyntax es una consulta LINQ diferida que se ejecuta hasta que se recorre con un foreach
// o se llama a un método de materialización como ToList().
var preciosFiltradosQuerySyntax = from p in precios
                                  where p > 300
                                  orderby p descending
                                  select p;


Console.WriteLine("Precios filtrados (Query Syntax):");
foreach (var precio in preciosFiltradosQuerySyntax)
{
    Console.WriteLine(precio);
}
