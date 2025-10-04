using System;
using System.Net;

namespace Sử_dụng_lớp_IPHostEntry
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string hostname = " google.com.vn";

            // Check for leading spaces
            if (hostname != hostname.TrimStart())
            {
                Console.WriteLine("Warning: The hostname contains leading spaces. Trimming spaces...");
                hostname = hostname.TrimStart();
            }

            IPHostEntry hostInfo = Dns.GetHostEntry(hostname);
            Console.WriteLine(hostInfo.HostName);
            foreach (var ip in hostInfo.AddressList)
            {
                Console.WriteLine(ip);
            }
        }
    }
}
