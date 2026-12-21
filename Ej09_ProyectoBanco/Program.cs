using System;
using System.Threading;

// Ejercicio 9
class Program
{
    static void Main()
    {
        Banco banco = new Banco();
        BufferTransacciones buffer = new BufferTransacciones(10);

        // Un lector (productor) y tres trabajadores (consumidores)
        Lector lector = new Lector(buffer);
        Thread hiloLector = new Thread(lector.Run);

        Trabajador[] trabajadores = new Trabajador[3];
        Thread[] hilos = new Thread[3];
        for (int i = 0; i < 3; i++)
        {
            trabajadores[i] = new Trabajador(buffer, banco);
            hilos[i] = new Thread(trabajadores[i].Run);
        }

        // Lanzamos todos los hilos
        hiloLector.Start();
        for (int i = 0; i < 3; i++)
            hilos[i].Start();

        // Esperamos a que acaben todos
        hiloLector.Join();
        for (int i = 0; i < 3; i++)
            hilos[i].Join();

        // Mostramos el resultado
        Console.WriteLine("Saldos finales:");
        for (int i = 0; i < 5; i++)
            Console.WriteLine($"  Cuenta {i}: {banco.SaldoDe(i)} euros");

        // Autocomprobacion 1: la suma de saldos tiene que ser 5000
        int total = banco.SaldoTotal();
        if (total == 5000)
            Console.WriteLine($"Suma de saldos: {total} (debe ser 5000)  -> OK");
        else
            Console.WriteLine($"Suma de saldos: {total} (debe ser 5000)  -> ERROR");

        // Autocomprobacion 2: aplicadas + rechazadas tiene que ser 200
        int suma = banco.Aplicadas() + banco.Rechazadas();
        if (suma == 200)
            Console.WriteLine($"Aplicadas: {banco.Aplicadas()}  Rechazadas: {banco.Rechazadas()}  Suma: {suma} (debe ser 200)  -> OK");
        else
            Console.WriteLine($"Aplicadas: {banco.Aplicadas()}  Rechazadas: {banco.Rechazadas()}  Suma: {suma} (debe ser 200)  -> ERROR");

        for (int i = 0; i < 3; i++)
            Console.WriteLine($"  Trabajador {i} ha procesado {trabajadores[i].Procesadas} transferencias");
    }
}