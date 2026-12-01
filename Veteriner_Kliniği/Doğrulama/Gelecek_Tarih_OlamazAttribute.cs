using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Veteriner_Kliniği.Doğrulama;

[AttributeUsage(AttributeTargets.Property)]
public class Gelecek_Tarih_OlamazAttribute : ValidationAttribute, IClientModelValidator
{
    public Gelecek_Tarih_OlamazAttribute()
    {
        ErrorMessage = "{0} ileri bir tarih olamaz.";
    }

    public override bool IsValid(object? value)
    {
        if (value is DateTime tarih)
        {
            return tarih.Date <= DateTime.Today;
        }
        return true;
    }

    public void AddValidation(ClientModelValidationContext context)
    {
        context.Attributes.TryAdd("data-val", "true");
        context.Attributes.TryAdd("data-val-gelecektarih", FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
    }
}
