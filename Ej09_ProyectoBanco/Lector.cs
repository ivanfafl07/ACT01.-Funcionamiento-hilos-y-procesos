using System;

// Hilo que genera 200 transferencias aleatorias y las deja en el buffer.
// Al final deja un valor de FIN por cada trabajador (3).
class Lector
{
    private BufferTransacciones buffer;

    public Lector(BufferTransacciones buffer)
    {
        this.buffer = buffer;
    }

    public void Run()
    {
        Random azar = new Random();

        for (int i = 0; i < 200; i++)
        {
            int origen = azar.Next(5);             // cuenta 0 a 4
            int destino = azar.Next(5);
            while (destino == origen)              // el destino tiene que ser distinto del origen
                destino = azar.Next(5);
            int cantidad = azar.Next(1, 601);      // entre 1 y 600

            buffer.Almacenar(new Transaccion(origen, destino, cantidad));
        }

        // Un valor de FIN para cada uno de los 3 trabajadores
        for (int i = 0; i < 3; i++)
            buffer.Almacenar(new Transaccion(-1, -1, 0));
    }
}
