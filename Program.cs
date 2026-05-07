using BankSystem;
using BankSystem.Services;

class Program
{
    public static void Main(string[] args)
    {
        BankDbContext context = new BankDbContext();
        MenuService menu = new MenuService();

        menu.Start();
    }
}