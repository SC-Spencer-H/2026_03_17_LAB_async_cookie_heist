using System;
using System.Collections.Generic;
using System.Text;

namespace App.Classes
{
    public class Kid
    {
        public string Name { get; init; }
        public int CookiesTaken { get; private set; }
        
        public Kid(string name)
        {
            Name = name; 
        }

        public async Task<int> TakeCookies()
        {
            bool success;
            while (CookieJar.Cookies > 0)
            {
                await Task.Delay(Random.Shared.Next(1000, 6000));
                success = CookieJar.TakeACookie(this);
                if (success) CookiesTaken++;
            }

            return CookiesTaken;
        }
    }
}
