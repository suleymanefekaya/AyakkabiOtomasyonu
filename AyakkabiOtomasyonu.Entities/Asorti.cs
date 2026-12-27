namespace AyakkabiOtomasyonu.Entities
{
    public abstract class Asorti
    {
        public string Ad { get; }

        protected Asorti(string ad)
        {
            Ad = ad;
        }

        public abstract string NumaraDagilimi();

        public virtual string TamAdOlustur(string modelAdi)
        {
            return modelAdi;
        }
    }
}
