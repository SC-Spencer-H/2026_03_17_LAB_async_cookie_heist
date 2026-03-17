using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace App.Classes
{
    public static class CookieJar
    {
        private static object _lock = new object();
        public static int Cookies { get; private set; }

        public static void InitCookieJar()
        {
            Cookies = 10;
        }

        public static bool TakeACookie(Kid kid)
        {
            lock(_lock)
            {
                if (Cookies > 0)
                {
                    Cookies--;
                    Console.WriteLine($"{kid.Name} took a cookie. Cookies left: {Cookies}");
                    Thread.Sleep(1000);
                    return true;
                }
                else return false;
            }
        }
    }
}
