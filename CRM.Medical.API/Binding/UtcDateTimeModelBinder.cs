using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CRM.Medical.API.Binding;

/// <summary>Reads dates in query strings and forms as UTC.</summary>
internal sealed class UtcDateTimeModelBinder(IModelBinder inner) : IModelBinder
{
    public async Task BindModelAsync(ModelBindingContext bindingContext)
    {
        await inner.BindModelAsync(bindingContext);
        if (bindingContext.Result is { IsModelSet: true, Model: DateTime value })
            bindingContext.Result = ModelBindingResult.Success(UtcDateTime.Normalize(value));
    }
}
