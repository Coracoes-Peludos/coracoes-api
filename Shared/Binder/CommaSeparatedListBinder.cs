using System.Collections;
using System.Globalization;

using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CoracoesPeludos.Shared.Binder;

public class CommaSeparatedListBinder : IModelBinder
{
    public Task BindModelAsync(ModelBindingContext bindingContext)
    {
        var value = bindingContext.ValueProvider.GetValue(bindingContext.ModelName).ToString();

        if (string.IsNullOrWhiteSpace(value))
        {
            bindingContext.Result = ModelBindingResult.Success(null);
            return Task.CompletedTask;
        }

        // Tipo da lista -> List<Guid> ou List<string>, etc.
        var elementType = bindingContext.ModelType.GenericTypeArguments[0];

        // Criar uma lista do tipo correto
        var list = (IList)Activator.CreateInstance(
            typeof(List<>).MakeGenericType(elementType)
        )!;

        var values = value.Split(',', StringSplitOptions.RemoveEmptyEntries);

        foreach (var raw in values)
        {
            var trimmed = raw.Trim();

            try
            {
                var converted = elementType == typeof(Guid)
                    ? Guid.Parse(trimmed)
                    : Convert.ChangeType(trimmed, elementType, CultureInfo.InvariantCulture);

                list.Add(converted);
            }
            catch (Exception)
            {
                bindingContext.ModelState.AddModelError(
                    bindingContext.ModelName,
                    $"Erro ao converter '{trimmed}' para {elementType.Name}"
                );
                return Task.CompletedTask;
            }
        }

        bindingContext.Result = ModelBindingResult.Success(list);
        return Task.CompletedTask;
    }
}
