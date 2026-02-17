using System;
using System.Collections.Generic;

namespace LibrarySystem.Entities;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public DateTime? DueDate { get; set; }

    public List<LoanHistory> LoanHistories { get; set; } = new();
}