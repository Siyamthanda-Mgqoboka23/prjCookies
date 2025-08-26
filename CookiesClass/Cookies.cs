namespace CookiesClass
{
    public class Cookies
    {
        public string Name;
        public string Description;
        public int ExpiryDays;
        public string Flavor;


        public Cookies()
        {
            Name = "";
            Description = "";
            ExpiryDays = 7;
            Flavor = "";
        }

        public Cookies(string name, string description, int expiryDays, string flavor)
        {
            Name = name;
            Description = description;
            ExpiryDays = expiryDays;
            Flavor = flavor;
        }

        public Cookies(string name)
        {
            Name = name;
            Description = "";
            ExpiryDays = 7;
            Flavor = "";
        }

        public override string ToString()
        {
            return $"Cookie Name: {Name}, Description: {Description}, Expiry Days: {ExpiryDays}, Flavor: {Flavor}";
        }

    }
}
