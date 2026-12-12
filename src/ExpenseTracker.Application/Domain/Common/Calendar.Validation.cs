using ErrorOr;

namespace ExpenseTracker.Application.Domain.Common;

public static class CalendarValidation
{
    #region Year
    public static ErrorOr<Success> ValidateYear(int? year)
    {
        if (year is null || year < CalendarConstraint.Year.Min || year > CalendarConstraint.Year.Max)
        {
            return CalendarError.Year.Invalid;
        }
        return Result.Success;
    }

    #endregion
    #region Month
    public static ErrorOr<Success> ValidateMonth(int? month)
    {
        if (month is null || month < CalendarConstraint.Month.Min || month > CalendarConstraint.Month.Max)
        {
            return CalendarError.Month.Invalid;
        }
        return Result.Success;
    }

    #endregion
    #region Day
    public static ErrorOr<Success> ValidateDay(int? day)
    {
        if (day is null || day < CalendarConstraint.Day.Min || day > CalendarConstraint.Day.Max)
        {
            return CalendarError.Day.Invalid;
        }
        return Result.Success;
    }

    #endregion
    #region Date
    public static ErrorOr<Success> ValidateDate(DateOnly? date)
    {
        return date switch
        {
            { } value when value == default =>
                CalendarError.Date.EmptyError,
            _ => Result.Success
        };
    }
    #endregion
}
