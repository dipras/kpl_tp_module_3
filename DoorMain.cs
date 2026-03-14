using System;

enum StatePintu
{
    TERKUNCI,
    TERBUKA
}

class DoorMachine
{
    private StatePintu state;

    public DoorMachine()
    {
        state = StatePintu.TERKUNCI;
        Console.WriteLine("Pintu terkunci");
    }

    public void BukaPintu()
    {
        if (state == StatePintu.TERKUNCI)
        {
            state = StatePintu.TERBUKA;
            Console.WriteLine("Pintu tidak terkunci");
        }
    }

    public void KunciPintu()
    {
        if (state == StatePintu.TERBUKA)
        {
            state = StatePintu.TERKUNCI;
            Console.WriteLine("Pintu terkunci");
        }
    }
}