using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Categories;

public static class ListCategories
{
    #region Request
    public sealed record Request;
    #endregion

    #region Handler
    public sealed class Handler(
        ICategoryRepository categoryRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<List<CategoryModel>>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation, then fetch
            // all categories and map them to response models. Each step
            // short-circuits to errors, and the logging taps run on
            // exactly one track.
            var result = await ValidateRequest(request)
                .ThenAsync(_ => categoryRepository.GetAllAsync(cancellationToken));

            return result
                .Then(categories => categories.Select(CategoryModel.FromDomain).ToList())
                .ThenDo(categories => logger.LogCategoryListSuccess(categories.Count))
                .ElseDo(errors => logger.LogCategoryListFailure(errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request) =>
            Result.Success;
        #endregion
    }
    #endregion
}