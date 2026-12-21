// Tiene 5 cuentas con 1000 euros cada una.
class Banco
{
    private CuentaBancaria[] cuentas;
    private readonly object cerrojo = new object();   // un solo cerrojo para todo el banco
    private int aplicadas;
    private int rechazadas;

    public Banco()
    {
        cuentas = new CuentaBancaria[5];
        for (int i = 0; i < 5; i++)
            cuentas[i] = new CuentaBancaria(1000);
    }

    // Esta operacion es indivisible: comprobar saldo, sacar de origen y meter en destino
    public void Transferir(Transaccion t)
    {
        lock (cerrojo)
        {
            if (cuentas[t.Origen].Saldo >= t.Cantidad)
            {
                cuentas[t.Origen].Reintegro(t.Cantidad);
                cuentas[t.Destino].Ingreso(t.Cantidad);
                aplicadas++;
            }
            else
            {
                rechazadas++;      // no hay saldo suficiente
            }
        }
    }

    public int SaldoDe(int cuenta)
    {
        return cuentas[cuenta].Saldo;
    }

    public int SaldoTotal()
    {
        int total = 0;
        for (int i = 0; i < 5; i++)
            total += cuentas[i].Saldo;
        return total;
    }

    public int Aplicadas()
    {
        return aplicadas;
    }

    public int Rechazadas()
    {
        return rechazadas;
    }
}
