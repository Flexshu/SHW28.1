using System;
using System.Threading.Tasks;
using LibrarySystem.Services;

namespace LibrarySystem;

class Program
{
    static async Task Main()
    {
        var service = new LibraryService();

        await service.LoadBooksAsync();
        service.StartTimer();

        await service.BorrowBookAsync(1, 1);
        await service.BorrowBookAsync(2, 1);

        await Task.Delay(3000);

        await service.ReturnBookAsync(1, 1);

        Console.ReadLine();
        service.Stop();
    }
}