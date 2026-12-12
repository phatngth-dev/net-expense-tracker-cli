namespace ExpenseTracker.Application.Domain.Budgets;

public class Budget
{
    public int Year { get; set; } 
    public int Month { get; set; } 
    public decimal Amount { get; set; } 
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}