using FluentValidation.Results;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ProductCatalog.Api.Validation;

/// <summary>
/// Helpers that bridge FluentValidation with ASP.NET Core model state.
/// </summary>
public static class ValidationResultExtensions
{
    /// <summary>
    /// Copies all validation errors to the given <see cref="ModelStateDictionary"/>,
    /// so they can be returned as a standard <c>ValidationProblemDetails</c> response.
    /// </summary>
    /// <param name="result">FluentValidation result.</param>
    /// <param name="modelState">Target model state.</param>
    public static void AddToModelState(this ValidationResult result, ModelStateDictionary modelState)
    {
        ArgumentNullException.ThrowIfNull(result);
        ArgumentNullException.ThrowIfNull(modelState);

        foreach (var error in result.Errors)
        {
            modelState.AddModelError(error.PropertyName, error.ErrorMessage);
        }
    }
}
