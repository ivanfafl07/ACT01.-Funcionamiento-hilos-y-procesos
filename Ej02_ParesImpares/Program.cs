using System;
using System.Threading;

// Ejercicio 2
// Los dos hilos usan el mismo metodo (Run). Solo cambian los datos con los que se crea cada objeto.
class Numeros
{
    private readonly int inicio, fin, paso, pausa;

    public Numeros(int inicio, int fin, int paso, int pausa)
    {
        this.inicio = inicio;
        this.fin = fin;
        this.paso = paso;
        this.pausa = pausa;
    }

    public void Run()
    {
        string nombre = Thread.CurrentThread.Name;
        for (int n = inicio; n <= fin; n += paso)
        {
            Console.WriteLine($"{nombre}: {n}");
            if (pausa > 0)
                Thread.Sleep(pausa);
        }
    }
}

class Ej2
{
    static void Lanzar(int limite, int pausa)
    {
        // pares: 0,2,4,etc ; impares: 1,3,5, etc
        Thread pares = new Thread(new Numeros(0, limite, 2, pausa).Run);
        Thread impares = new Thread(new Numeros(1, limite, 2, pausa).Run);
        pares.Name = "pares";
        impares.Name = "impares";

        pares.Start();
        impares.Start();

        pares.Join();
        impares.Join();
        Console.WriteLine("Fin");
    }

    static void Main()
    {
        Console.WriteLine("Parte 1: del 0 al 10 con Sleep(100)");
        Lanzar(10, 100);

        Console.WriteLine();
        Console.WriteLine("Pulsa Intro para la parte 2 (limite 1000 y SIN Sleep)");
        Console.ReadLine();

        Console.WriteLine("Parte 2: hasta 1000 sin Sleep");
        Lanzar(1000, 0);
    }
}