
using App.Classes;

internal class Program
{
    static async Task Main()
    {
        CookieJar.InitCookieJar();

        List<Kid> Kids = new List<Kid>() { new Kid("Jim"), new Kid("Harry"), new Kid("Sally"), new Kid("Mildred") };
        List<Task<int>> Tasks = Kids.Select(k => k.TakeCookies()).ToList(); 

        await Task.WhenAll(Tasks);
        Kid winner = Kids.OrderByDescending(k => k.CookiesTaken).ToList()[0];
        Console.WriteLine($"{winner.Name} took the most cookies: {winner.CookiesTaken}");
    }
}