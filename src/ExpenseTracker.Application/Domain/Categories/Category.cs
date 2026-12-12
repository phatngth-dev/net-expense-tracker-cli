namespace ExpenseTracker.Application.Domain.Categories;

public class Category
{
    #region Properties
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    #endregion
}