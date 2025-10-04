using System;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;

namespace InternetConnectionChecker
{
    class TestServer
    {
        static bool CheckInternetConnection()
        {
            try
            {
                Ping myPing = new Ping();
                String host = "google.com";
                byte[] buffer = new byte[32];
                int timeout = 1000;
                PingOptions pingOptions = new PingOptions();
                PingReply reply = myPing.Send(host, timeout, buffer, pingOptions);
                return (reply.Status == IPStatus.Success);
            }
            catch (Exception)
            {
                return false;
            }
        }

            static void Main(string[] args)
        {
            if (CheckInternetConnection())
            {
                Console.WriteLine(" Connected to the internet");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine(" Not connected to the internet!");
                Console.ReadLine();
            }
        }
    }
}