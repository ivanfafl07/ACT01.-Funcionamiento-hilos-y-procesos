// Datos de una transferencia: cuenta de origen, cuenta de destino y cantidad.
class Transaccion
{
    public int Origen;
    public int Destino;
    public int Cantidad;

    public Transaccion(int origen, int destino, int cantidad)
    {
        Origen = origen;
        Destino = destino;
        Cantidad = cantidad;
    }

    // Una transaccion con origen -1 es el valor especial de FIN:
    // sirve para avisar a un trabajador de que ya no quedan transferencias.
    public bool EsFin()
    {
        return Origen == -1;
    }
}