namespace ExpenseTracker.Application.Domain.Expenses;

public class Expense(Guid id, string description, decimal amount, DateTime date, string category)
{
    public Guid Id { get; set; } = id;
    public string Description { get; set; } = description;
    public decimal Amount { get; set; } = amount;
    public DateTime Date { get; set; } = date;
    public string Category { get; set; } = category;
}