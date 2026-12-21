// Guarda el saldo.
// El lock lo pone el Banco, porque es el Banco quien necesita que
// "sacar de una cuenta y meter en otra" sea una sola operacion.
class CuentaBancaria
{
    public int Saldo;

    public CuentaBancaria(int inicial)
    {
        Saldo = inicial;
    }

    public void Ingreso(int cant)
    {
        Saldo += cant;
    }

    public void Reintegro(int cant)
    {
        Saldo -= cant;
    }
}