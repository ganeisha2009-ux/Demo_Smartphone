ISmartPhone hpNayeon = new IPhone();

Fotografer fotografer = new Fotografer();
fotografer.Kerja(hpNayeon);

hpNayeon = new Samsung();
fotografer.Kerja(hpNayeon);


interface ISmartPhone
{
    public void AmbilFoto();

}

class IPhone : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan sensor kamera premium");
    }
} 

class Samsung : ISmartPhone
{
    public void AmbilFoto()
    {
        Console.WriteLine("Mengaktifkan fitur Beauty Camera");
    }
}

class Fotografer
{
    public void Kerja(ISmartPhone hp)
    {
        hp.AmbilFoto();
    }

}