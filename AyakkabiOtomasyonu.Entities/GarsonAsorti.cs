namespace AyakkabiOtomasyonu.Entities
{
    public class GarsonAsorti : Asorti
    {
        public GarsonAsorti() : base("Garson")
        {
        }

        public override string NumaraDagilimi()
        {
            return "36-1 37-2 38-2 39-2 40-1";
        }

        public override string TamAdOlustur(string modelAdi)
        {
            return modelAdi + " 2";
        }
    }
}
