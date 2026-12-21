// Hilo que saca transferencias del buffer y las pasa al banco.
class Trabajador
{
    private BufferTransacciones buffer;
    private Banco banco;
    public int Procesadas;

    public Trabajador(BufferTransacciones buffer, Banco banco)
    {
        this.buffer = buffer;
        this.banco = banco;
    }

    public void Run()
    {
        bool seguir = true;
        while (seguir)
        {
            Transaccion t = buffer.Extraer();
            if (t.EsFin())
            {
                seguir = false;        // ha llegado el aviso de fin: el hilo termina solo
            }
            else
            {
                banco.Transferir(t);
                Procesadas++;
            }
        }
    }
}