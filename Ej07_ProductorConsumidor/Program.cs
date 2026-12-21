using System;
using System.Threading;

// Ejercicio 7
class Cola
{
    private readonly int[] datos;
    private int sigEnt, sigSal, ocupados;
    private readonly object cerrojo = new object();

    public Cola(int tam)
    {
        datos = new int[tam];
    }

    public void Almacenar(int x)
    {
        lock (cerrojo)
        {
            while (ocupados == datos.Length)          // cola llena: espero
                Monitor.Wait(cerrojo);
            datos[sigEnt] = x;
            sigEnt = (sigEnt + 1) % datos.Length;
            ocupados++;
            Monitor.PulseAll(cerrojo);                // (1) aviso: ya hay un dato
        }
    }

    public int Extraer()
    {
        lock (cerrojo)
        {
            while (ocupados == 0)                     // (2) cola vacia: espero
                Monitor.Wait(cerrojo);
            int x = datos[sigSal];
            sigSal = (sigSal + 1) % datos.Length;     // (3) avanzo una posicion
            ocupados--;                               // (4) hay un dato menos
            Monitor.PulseAll(cerrojo);                // aviso: ha quedado un hueco
            return x;
        }
    }
}

class Ej7
{
    static void Main()
    {
        // Para la pregunta 4 cambia el 3 por un 1
        Cola buffer = new Cola(3);
        long[] suma = new long[2];

        // Un productor genera los numeros 0 a 19
        Thread prod = new Thread(() =>
        {
            for (int v = 0; v < 20; v++)
                buffer.Almacenar(v);
        });

        // Dos consumidores sacan 10 numeros cada uno
        Thread[] cons = new Thread[2];
        for (int k = 0; k < 2; k++)
        {
            int id = k;
            cons[k] = new Thread(() =>
            {
                for (int n = 0; n < 10; n++)
                    suma[id] += buffer.Extraer();
            });
        }

        prod.Start();
        foreach (Thread c in cons)
            c.Start();

        prod.Join();
        foreach (Thread c in cons)
            c.Join();

        Console.WriteLine($"Consumidor 0: {suma[0]}  Consumidor 1: {suma[1]}  Total: {suma[0] + suma[1]}");
    }
}