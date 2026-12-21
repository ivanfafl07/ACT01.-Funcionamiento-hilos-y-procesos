using System;
using System.Threading;

// Ejercicio 6

// Cuenta SIN proteger (la del enunciado)
class Cuenta
{
    private int saldo;

    public Cuenta(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { return saldo; } }

    public void Ingresar(int cantidad)
    {
        saldo += cantidad;
    }

    public void Retirar(int cantidad)
    {
        saldo -= cantidad;
    }
}

// Parte A: la misma cuenta pero protegida con lock
class CuentaSegura
{
    private int saldo;
    private readonly object cerrojo = new object();

    public CuentaSegura(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { return saldo; } }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo -= cantidad;
        }
    }
}

// Parte B: Retirar espera si no hay saldo, e Ingresar avisa
class CuentaEspera
{
    private int saldo;
    private readonly object cerrojo = new object();

    public CuentaEspera(int inicial)
    {
        saldo = inicial;
    }

    public int Saldo { get { return saldo; } }

    public void Ingresar(int cantidad)
    {
        lock (cerrojo)
        {
            saldo += cantidad;
            Console.WriteLine($"  [Ingreso] +{cantidad} -> saldo {saldo}");
            Monitor.PulseAll(cerrojo);          // avisa a los hilos que esperan
        }
    }

    public void Retirar(int cantidad)
    {
        lock (cerrojo)
        {
            while (saldo < cantidad)             // while (no if): al despertar hay que volver a mirar
            {
                Console.WriteLine($"  [Retirada] quiere {cantidad}, hay {saldo}: espera...");
                Monitor.Wait(cerrojo);
            }
            saldo -= cantidad;
            Console.WriteLine($"  [Retirada] -{cantidad} -> saldo {saldo}");
        }
    }
}

class Ej6
{
    static void Main()
    {
        // Parte A: cuenta SIN proteger
        Console.WriteLine("Parte A: cuenta sin proteger");
        Cuenta c = new Cuenta(10000);
        Thread ing = new Thread(() => { for (int i = 0; i < 500000; i++) c.Ingresar(10); });
        Thread ret = new Thread(() => { for (int i = 0; i < 500000; i++) c.Retirar(10); });
        ing.Start();
        ret.Start();
        ing.Join();
        ret.Join();
        Console.WriteLine($"Saldo final: {c.Saldo} (esperado 10000)");

        // Parte A: cuenta con lock
        Console.WriteLine("Parte A: cuenta con lock");
        CuentaSegura cs = new CuentaSegura(10000);
        Thread ing2 = new Thread(() => { for (int i = 0; i < 500000; i++) cs.Ingresar(10); });
        Thread ret2 = new Thread(() => { for (int i = 0; i < 500000; i++) cs.Retirar(10); });
        ing2.Start();
        ret2.Start();
        ing2.Join();
        ret2.Join();
        Console.WriteLine($"Saldo final: {cs.Saldo} (esperado 10000)");

        // Parte B: retirar sin saldo 
        Console.WriteLine();
        Console.WriteLine("Parte B: Retirar espera si no hay saldo");
        CuentaEspera ce = new CuentaEspera(0);

        Thread retira = new Thread(() => ce.Retirar(50));
        Thread ingresa = new Thread(() =>
        {
            for (int i = 0; i < 5; i++)
            {
                ce.Ingresar(10);
                Thread.Sleep(100);
            }
        });

        retira.Start();
        ingresa.Start();
        retira.Join();
        ingresa.Join();
        Console.WriteLine($"Saldo final: {ce.Saldo} (esperado 0)");
    }
}