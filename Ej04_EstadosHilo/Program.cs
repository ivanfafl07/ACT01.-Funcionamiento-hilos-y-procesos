using System;
using System.Threading;

// Ejercicio 4
class Ej4
{
    static void Main()
    {
        Console.WriteLine("Programa original");
        Thread t = new Thread(() => Thread.Sleep(500));
        Console.WriteLine(t.ThreadState);   // (1)
        t.Start();
        Console.WriteLine(t.ThreadState);   // (2)
        Thread.Sleep(100);
        Console.WriteLine(t.ThreadState);   // (3)
        t.Join();
        Console.WriteLine(t.ThreadState);   // (4)
        Console.WriteLine(t.IsAlive);       // (5)

        Console.WriteLine();
        Console.WriteLine("Pregunta 2: sin el Sleep(100) de Main");
        Thread t2 = new Thread(() => Thread.Sleep(500));
        t2.Start();
        Console.WriteLine(t2.ThreadState);  // (3) sin Sleep
        t2.Join();

        Console.WriteLine();
        Console.WriteLine("Pregunta 3: IsAlive antes de Start()");
        Thread t3 = new Thread(() => Thread.Sleep(500));
        Console.WriteLine(t3.IsAlive);
    }
}