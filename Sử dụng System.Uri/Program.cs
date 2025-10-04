using System;
using System.Linq;

namespace UriAnalyzer
{
    class Program
    {
        public static void ShowUriInfo(string url)
        {
            Uri uri = new Uri(url);
            Console.WriteLine(url);
            Console.WriteLine($"Scheme   : {uri.Scheme}");
            Console.WriteLine($"Host     : {uri.Host}");
            Console.WriteLine($"Port     : {uri.Port}");
            Console.WriteLine($"Fragment : {uri.Fragment}");
            Console.WriteLine($"Query    : {uri.Query}");
            Console.WriteLine($"Path     : {uri.LocalPath}");
            foreach (var seg in uri.Segments)
            {
                Console.WriteLine($"           {seg}");
            }
        }

        static void Main(string[] args)
        {
            string url = "https://vnexpress.net/kinh-doanh/chung-khoan";
            ShowUriInfo(url);
            Console.ReadLine();
        }
    }
}