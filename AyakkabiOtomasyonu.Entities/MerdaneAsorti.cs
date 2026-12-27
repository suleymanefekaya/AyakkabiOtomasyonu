namespace AyakkabiOtomasyonu.Entities
{
    public class MerdaneAsorti : Asorti
    {
        public MerdaneAsorti() : base("Merdane")
        {
        }

        public override string NumaraDagilimi()
        {
            return "40-1 41-2 42-2 43-2 44-1";
        }
    }
}
