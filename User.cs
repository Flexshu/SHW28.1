using System.Collections.Generic;

namespace LibrarySystem.Entities;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public List<LoanHistory> LoanHistories { get; set; } = new();
}