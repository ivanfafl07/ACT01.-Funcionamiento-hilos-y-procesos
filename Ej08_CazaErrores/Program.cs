using System;
using System.Threading;

// Ejercicio 8

// Clase Hilo "de los apuntes": escribe tres lineas con pausa
class Hilo
{
    private readonly string nombre;
    public Hilo(string nombre) { this.nombre = nombre; }
    public void Run()
    {
        for (int i = 1; i <= 3; i++)
        {
            Console.WriteLine($"{nombre}: {i}");
            Thread.Sleep(100);
        }
    }
}

// Sumador del ejercicio 3
class Sumador
{
    private readonly int[] datos;
    private readonly int ini, fin;
    public long Resultado { get; private set; }
    public Sumador(int[] datos, int ini, int fin) { this.datos = datos; this.ini = ini; this.fin = fin; }
    public void Run()
    {
        long suma = 0;
        for (int i = ini; i < fin; i++) suma += datos[i];
        Resultado = suma;
    }
}

// C corregido: while en lugar de if
class CuentaC
{
    private int saldo;
    private readonly object cerrojo = new object();

    public int Saldo { get { lock (cerrojo) { return saldo; } } }

    public void Ingresar(int c)
    {
        lock (cerrojo)
        {
            saldo += c;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Retirar(int c)
    {
        lock (cerrojo)
        {
            while (saldo < c)               // ERROR ORIGINAL: aqui habia un "if"
                Monitor.Wait(cerrojo);
            saldo -= c;
        }
    }
}

// D: Avisar dentro de un lock
class AvisoD
{
    private readonly object cerrojo = new object();
    private bool listo;

    public void Avisar()
    {
        lock (cerrojo)                      // ERROR ORIGINAL: faltaba este lock
        {
            listo = true;
            Monitor.PulseAll(cerrojo);
        }
    }

    public void Esperar()
    {
        lock (cerrojo)
        {
            while (!listo)
                Monitor.Wait(cerrojo);
        }
    }
}

// E: el cerrojo es un campo compartido por todos los hilos
class ContadorE
{
    public int Valor;
    private readonly object cerrojo = new object();   // ERROR ORIGINAL: lock (new object())

    public void Incrementar()
    {
        lock (cerrojo)
        {
            Valor++;
        }
    }
}

class Ej8
{
    static void A()
    {
        Console.WriteLine("--- A ---");
        Hilo uno = new Hilo("Jamaica");
        Hilo dos = new Hilo("Fiji");
        Thread t1 = new Thread(uno.Run);     // ERROR ORIGINAL: uno.Run();  (sin hilo)
        Thread t2 = new Thread(dos.Run);
        t1.Start();
        t2.Start();
        t1.Join();
        t2.Join();
        Console.WriteLine("Los dos hilos han trabajado a la vez");
    }

    static void B()
    {
        Console.WriteLine("--- B ---");
        int[] datos = new int[5000000];
        for (int i = 0; i < datos.Length; i++)
            datos[i] = 1;
        Sumador s = new Sumador(datos, 0, datos.Length);
        Thread t = new Thread(s.Run);
        t.Start();
        t.Join();                            // ERROR ORIGINAL: faltaba el Join
        Console.WriteLine($"Suma: {s.Resultado} (esperado 5000000)");
    }

    static void C()
    {
        Console.WriteLine("--- C ---");
        CuentaC cuenta = new CuentaC();
        Thread[] retiran = new Thread[3];
        for (int i = 0; i < 3; i++)
        {
            retiran[i] = new Thread(() => cuenta.Retirar(10));
            retiran[i].Start();
        }
        for (int i = 0; i < 3; i++)
        {
            Thread.Sleep(50);
            cuenta.Ingresar(10);
        }
        foreach (Thread t in retiran)
            t.Join();
        Console.WriteLine($"Saldo final: {cuenta.Saldo} (nunca negativo, esperado 0)");
    }

    static void D()
    {
        Console.WriteLine("--- D ---");
        AvisoD a = new AvisoD();
        Thread espera = new Thread(a.Esperar);
        espera.Start();
        Thread.Sleep(100);
        a.Avisar();                          // ya no lanza SynchronizationLockException
        espera.Join();
        Console.WriteLine("Aviso recibido sin excepciones");
    }

    static void E()
    {
        Console.WriteLine("--- E ---");
        ContadorE c = new ContadorE();
        Thread[] t = new Thread[4];
        for (int i = 0; i < 4; i++)
        {
            t[i] = new Thread(() => { for (int j = 0; j < 100000; j++) c.Incrementar(); });
            t[i].Start();
        }
        foreach (Thread h in t) h.Join();
        Console.WriteLine($"Esperado: 400000  Obtenido: {c.Valor}");
    }

    static void Main()
    {
        A();
        B();
        C();
        D();
        E();
    }
}