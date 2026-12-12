using ErrorOr;

namespace ExpenseTracker.Application.Domain.Categories;

public static class CategoryMethod
{
    #region Add
    public static ErrorOr<Category> Add(int id, string name)
    {
        var now = DateTime.UtcNow;
        return new Category
        {
            Id = id,
            Name = name,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Update
    public static ErrorOr<Category> Update(int id, string name)
    {
        var now = DateTime.UtcNow;
        return new Category
        {
            Id = id,
            Name = name,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
    #endregion

    #region Delete
    public static ErrorOr<Deleted> Delete(int id)
    {
        return Result.Deleted;
    }
    #endregion
}