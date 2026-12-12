namespace ExpenseTracker.Application.Domain.Categories;

public static class CategoryConstraint
{
    #region Name
    public static class Name
    {
        #region Length
        public static class Length
        {
            public const int Min = 1;
            public const int Max = 50;
        }
        #endregion
    }
    #endregion
}