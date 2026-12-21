using System;
using System.Threading;

// Ejercicio 1
class Saludo
{
    private readonly string nombre;
    
    public Saludo(string nombre)
    {
        this.nombre = nombre;
    }

    // Escribe tres lineas con una pausa de 100 ms entre cada una de las lineas qeu aparecen
    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

class Ej1
{
    static void Main()
    {
        // Llamar a Run() directamente NO crea ningun hilo nuevo:
        // se ejecuta en el hilo de Main, uno detras de otro.
        Console.WriteLine("Version original (Run directo)");
        Saludo a = new Saludo("Ana");
        Saludo b = new Saludo("Beto");
        a.Run();
        b.Run();
        Console.WriteLine("Fin de Main");

        Console.WriteLine();
        Console.WriteLine("Version con hilos (Start + Join)");
        Saludo ana = new Saludo("Ana");
        Saludo beto = new Saludo("Beto");

        Thread hiloAna = new Thread(ana.Run);    // creamos el hilo
        Thread hiloBeto = new Thread(beto.Run);

        hiloAna.Start();                         // ahora si trabajan a la vez
        hiloBeto.Start();

        hiloAna.Join();                          // Main espera a que acaben
        hiloBeto.Join();

        Console.WriteLine("Fin de Main");        // ahora siempre sale el ultimo
    }
}
