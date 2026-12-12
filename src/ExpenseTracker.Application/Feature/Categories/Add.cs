using ErrorOr;

using ExpenseTracker.Application.Domain.Categories;
using ExpenseTracker.Application.Feature.Common;

using Microsoft.Extensions.Logging;

namespace ExpenseTracker.Application.Feature.Categories;

public static class AddCategory
{
    #region Request
    public sealed class Request
    {
        public string Name { get; set; } = string.Empty;
    }
    #endregion

    #region Handler
    public sealed class Handler(
        ICategoryRepository categoryRepository,
        ILogger<Handler> logger
        )
    {
        #region HandleAsync
        public async Task<ErrorOr<CategoryModel>> HandleAsync(
            Request request,
            CancellationToken cancellationToken = default)
        {
            // Railway: ValidateRequest owns field validation,
            // CategoryMethod.Add is business logic only, then persist
            // and map to the response model. Then/ThenAsync
            // short-circuit to errors, and the logging taps run on
            // exactly one track.
            var addedResult = await ValidateRequest(request)
                .Then(_ => CategoryMethod.Add(0, request.Name.Trim()))
                .ThenAsync(category => categoryRepository.AddAsync(category, cancellationToken));

            return addedResult
                .Then(CategoryModel.FromDomain)
                .ThenDo(category => logger.LogCategoryCreationSuccess(category.Id, category.Name))
                .ElseDo(errors => logger.LogCategoryCreationFailure(errors.FormatErrors()));
        }

        #endregion
        #region Validation
        public static ErrorOr<Success> ValidateRequest(Request request) =>
            CategoryValidation.ValidateName(request.Name);
        #endregion
    }
    #endregion
}