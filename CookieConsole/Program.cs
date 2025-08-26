using System.Net;

namespace CookieConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Cookie c = new Cookie("Cookie", "Chocolate Chip");
            Console.WriteLine(c.ToString());
        }
    }
}
