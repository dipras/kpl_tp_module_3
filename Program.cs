using System;

class Program
{
    static void Main(string[] args)
    {
        // TABLE DRIVEN
        KodePos kode = new KodePos();

        Console.WriteLine("Batununggal : " + kode.getKodePos("Batununggal"));
        Console.WriteLine("Kujangsari : " + kode.getKodePos("Kujangsari"));

        Console.WriteLine();

        // STATE BASED
        DoorMachine pintu = new DoorMachine();

        pintu.BukaPintu();
        pintu.KunciPintu();
    }
}