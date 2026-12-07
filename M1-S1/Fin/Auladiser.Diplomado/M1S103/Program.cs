string? segundoNombre = "Juan"; // Permite nulos explícitamente

// Operador de fusión nula (si es null, asigna el valor por defecto)
string nombreMostrar = segundoNombre ?? "Sin segundo nombre";

Console.WriteLine($"Segundo nombre: {nombreMostrar}");

// Operador condicional nulo (evita NullReferenceException)
int? longitud = segundoNombre?.Length;

Console.WriteLine($"Longitud: {longitud}");

// Operador de asignación condicional nula (asigna un valor si es null)

int edad = 10;

string mensaje = edad >= 18 ? "Eres mayor de edad" : "Eres menor de edad";

Console.WriteLine(mensaje);

if (edad >= 18)
{
    Console.WriteLine("Eres mayor de edad");
}
else
{
    Console.WriteLine("Eres menor de edad");
}