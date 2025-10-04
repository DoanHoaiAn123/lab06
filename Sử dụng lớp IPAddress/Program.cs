using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Sử_dụng_lớp_IPAddress
{
    internal class Program
    {
        static void IPAddressExample(string ips)
        {
            IPAddress ipaddress;
            if (IPAddress.TryParse(ips, out ipaddress))
            {
                Console.WriteLine($" Broadcast { IPAddress.Broadcast}");
                Console.WriteLine($" Loopback { IPAddress.Loopback}");
                Console.WriteLine($" AddressFamily { ipaddress.AddressFamily}");
                Console.WriteLine($" IP4 { ipaddress.MapToIPv4().ToString()}");
                Console.WriteLine($" IP6 { ipaddress.MapToIPv6().ToString()}");
            }
        }
        static void Main(string[] args)
        {
            string url = "192.168.1.1" ;
            IPAddressExample(url);

        }
    }
}
