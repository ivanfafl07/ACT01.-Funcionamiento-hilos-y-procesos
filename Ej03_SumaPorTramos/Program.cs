using System;
using System.Threading;

// Ejercicio 3
class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;          // tramo [ini, fin)
    public long Resultado { get; private set; }

    public Sumador(int[] datos, int ini, int fin)
    {
        this.datos = datos;
        this.ini = ini;
        this.fin = fin;
    }

    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++)
            suma += datos[i];
        Resultado = suma;
    }
}

class Ej3
{
    static void Sumar(int numHilos, bool usarJoin, int cuantos)
    {
        // Array con 1, 2,etc   (en el enunciado 1000)
        int[] datos = new int[cuantos];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = i + 1;

        int tramo = datos.Length / numHilos;     // 1000 / 4 = 250  (1000 / 8 = 125)

        Sumador[] sumadores = new Sumador[numHilos];
        Thread[] hilos = new Thread[numHilos];

        for (int k = 0; k < numHilos; k++)
        {
            int ini = k * tramo;
            int fin = ini + tramo;               // el tramo es [ini, fin)
            sumadores[k] = new Sumador(datos, ini, fin);
            hilos[k] = new Thread(sumadores[k].Run);
        }

        foreach (Thread h in hilos)
            h.Start();

        if (usarJoin)
        {
            foreach (Thread h in hilos)
                h.Join();                        // esperamos a que acaben
        }

        long total = 0;
        foreach (Sumador s in sumadores)
            total += s.Resultado;

        long esperado = (long)cuantos * (cuantos + 1) / 2;
        Console.WriteLine($"{numHilos} hilos, Join = {usarJoin}, n = {cuantos}: total = {total} (esperado {esperado})");
    }

    static void Main()
    {
        Sumar(4, true, 1000);        // version correcta
        Sumar(4, false, 1000);       // pregunta 1: sin Join (con tan pocos datos los hilos acaban enseguida)
        Sumar(4, false, 50000000);   // pregunta 1: sin Join con MUCHOS datos: aqui se ve el fallo
        Sumar(8, true, 1000);        // pregunta 2: 8 hilos
    }
}