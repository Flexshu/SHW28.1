using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using LibrarySystem.Entities;

namespace LibrarySystem.Services;

public class LibraryService
{
    private readonly object _lockObject = new();
    private readonly SemaphoreSlim _semaphore = new(3);
    private readonly Mutex _mutex = new();
    private readonly AutoResetEvent _event = new(false);

    private volatile bool _running = true;
    private int _operationCounter = 0;

    private List<Book> _books = new();

    public async Task LoadBooksAsync()
    {
        using var context = new LibraryContext();
        _books = await context.Books.ToListAsync();
    }

    public void StartTimer()
    {
        var timer = new Timer(async _ => await CheckDueDates(), null, 0, 5000);
    }

    private async Task CheckDueDates()
    {
        if (!_running) return;

        using var context = new LibraryContext();

        var overdueBooks = await context.Books
            .Where(b => !b.IsAvailable && b.DueDate < DateTime.Now)
            .ToListAsync();

        foreach (var book in overdueBooks)
        {
            book.IsAvailable = true;
            book.DueDate = null;
        }

        await context.SaveChangesAsync();
    }

    public async Task BorrowBookAsync(int bookId, int userId)
    {
        await _semaphore.WaitAsync();

        ThreadPool.QueueUserWorkItem(async _ =>
        {
            try
            {
                _mutex.WaitOne();

                using var context = new LibraryContext();
                var book = await context.Books.FindAsync(bookId);
                var user = await context.Users.FindAsync(userId);

                if (book == null || user == null || !book.IsAvailable)
                {
                    _mutex.ReleaseMutex();
                    return;
                }

                lock (_lockObject)
                {
                    book.IsAvailable = false;
                    book.DueDate = DateTime.Now.AddDays(7);
                }

                context.LoanHistories.Add(new LoanHistory
                {
                    BookId = bookId,
                    UserId = userId,
                    BorrowDate = DateTime.Now
                });

                await context.SaveChangesAsync();

                Interlocked.Increment(ref _operationCounter);
                _event.Set();
            }
            finally
            {
                _mutex.ReleaseMutex();
                _semaphore.Release();
            }
        });
    }

    public async Task ReturnBookAsync(int bookId, int userId)
    {
        await _semaphore.WaitAsync();

        ThreadPool.QueueUserWorkItem(async _ =>
        {
            try
            {
                using var context = new LibraryContext();

                Monitor.Enter(_lockObject);

                var book = await context.Books.FindAsync(bookId);
                var loan = await context.LoanHistories
                    .Where(l => l.BookId == bookId && l.UserId == userId && l.ReturnDate == null)
                    .FirstOrDefaultAsync();

                if (book == null || loan == null)
                {
                    Monitor.Exit(_lockObject);
                    return;
                }

                book.IsAvailable = true;
                book.DueDate = null;
                loan.ReturnDate = DateTime.Now;

                await context.SaveChangesAsync();

                Interlocked.Increment(ref _operationCounter);
                _event.Set();

                Monitor.Exit(_lockObject);
            }
            finally
            {
                _semaphore.Release();
            }
        });
    }

    public void Stop()
    {
        _running = false;
    }
}