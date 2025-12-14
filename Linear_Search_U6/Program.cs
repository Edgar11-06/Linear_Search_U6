using System;

class BusquedaLineal
{
    static void Main()
    {
        int[] datos = new int[10];
        Random rnd = new Random();

        for (int i = 0; i < datos.Length; i++)
            datos[i] = rnd.Next(1, 100);

        int buscar = datos[5]; // valor a buscar

        int posicion = -1;
        for (int i = 0; i < datos.Length; i++)
        {
            if (datos[i] == buscar)
            {
                posicion = i;
                break;
            }
        }

        Console.WriteLine("Arreglo:");
        foreach (int n in datos)
            Console.Write(n + " ");

        Console.WriteLine("\nElemento a buscar: " + buscar);

        if (posicion != -1)
            Console.WriteLine("Elemento encontrado en la posición: " + posicion);
        else
            Console.WriteLine("Elemento no encontrado");
    }
}

