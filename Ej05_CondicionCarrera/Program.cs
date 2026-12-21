using System;
using System.Threading;

// Ejercicio 5
// 4 hilos suman 1 a un contador 100000 veces cada uno. Esperado: 400000.

// VERSION 0: sin proteger (tiene el fallo)
class Contador
{
    public int Valor;
    public void Incrementar()
    {
        Valor++;     // son 3 pasos: leer, sumar, escribir
    }
}

// VERSION 1: con lock sobre un objeto privado
class ContadorLock
{
    public int Valor;
    private readonly object cerrojo = new object();

    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}

// VERSION 2: con Interlocked (Valor es un campo, no una propiedad)
class ContadorInterlocked
{
    public int Valor;

    public void Incrementar()
    {
        Interlocked.Increment(ref Valor);
    }
}

class Ej5
{
    const int HILOS = 4, VUELTAS = 100000;

    static void Main()
    {
        Console.WriteLine($"Esperado: {HILOS * VUELTAS}");

        // Version 0: sin proteger
        Contador c0 = new Contador();
        Thread[] t0 = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t0[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    c0.Incrementar();
            });
            t0[i].Start();
        }
        foreach (Thread h in t0)
            h.Join();
        Console.WriteLine($"Sin proteger:     {c0.Valor}");

        // Version 1: con lock 
        ContadorLock c1 = new ContadorLock();
        Thread[] t1 = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t1[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    c1.Incrementar();
            });
            t1[i].Start();
        }
        foreach (Thread h in t1)
            h.Join();
        Console.WriteLine($"Con lock:         {c1.Valor}");

        // Version 2: con Interlocked 
        ContadorInterlocked c2 = new ContadorInterlocked();
        Thread[] t2 = new Thread[HILOS];
        for (int i = 0; i < HILOS; i++)
        {
            t2[i] = new Thread(() =>
            {
                for (int j = 0; j < VUELTAS; j++)
                    c2.Incrementar();
            });
            t2[i].Start();
        }
        foreach (Thread h in t2)
            h.Join();
        Console.WriteLine($"Con Interlocked:  {c2.Valor}");
    }
}
