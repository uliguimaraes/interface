using System;
using System.Security.Cryptography.X509Certificates;

public class Morcego : Mamifero, IVoar

{
    public void Voar ()
    {
        Console.WriteLine("Morcego voando");
    }
}