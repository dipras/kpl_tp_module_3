using System;

class Program
{
    static void Main(string[] args)
    {
        KodePos kode = new KodePos();

        Console.WriteLine("Batununggal : " + kode.getKodePos("Batununggal"));
        Console.WriteLine("Kujangsari : " + kode.getKodePos("Kujangsari"));
        Console.WriteLine("Mengger : " + kode.getKodePos("Mengger"));
    }
}