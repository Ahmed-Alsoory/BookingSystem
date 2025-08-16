using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection;

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class EndDateGreaterThanStartDateAttribute : ValidationAttribute
{
    private readonly string _startDatePropertyName;

    public EndDateGreaterThanStartDateAttribute(string startDatePropertyName)
    {
        _startDatePropertyName = startDatePropertyName;
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext? validationContext)
    {
        if (value is DateTime endDate)
        {
            PropertyInfo? startDateProperty = validationContext?.ObjectType?.GetProperty(_startDatePropertyName);

            if (startDateProperty == null)
            {
                return new ValidationResult($"Unknown property: {_startDatePropertyName}.");
            }

            DateTime? startDate = (DateTime?)startDateProperty.GetValue(validationContext?.ObjectInstance);

            if (startDate.HasValue && endDate > startDate.Value)
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext?.DisplayName} must be greater than {startDateProperty.Name}.");
            }
        }
        return new ValidationResult("Invalid date format.");
    }
}