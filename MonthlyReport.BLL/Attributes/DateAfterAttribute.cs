using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using MonthlyReport.DAL.Resources;
using System.ComponentModel.DataAnnotations;

namespace MonthlyReport.BLL.Attributes
{
    public class DateGreaterThanAttribute : ValidationAttribute
    {
        private readonly string comparisonProperty;

        public DateGreaterThanAttribute(string comparisonProperty)
        {
            this.comparisonProperty = comparisonProperty;
            ErrorMessage = "GreaterThan";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var currentValue = (DateTimeOffset?)value;
            var comparisonPropertyInfo = validationContext.ObjectType.GetProperty(comparisonProperty);

            if (comparisonPropertyInfo is null)
            {
                return new ValidationResult($"Unknown property: {comparisonProperty}");
            }

            var comparisonValue = (DateTimeOffset?)comparisonPropertyInfo.GetValue(validationContext.ObjectInstance);

            if (currentValue.HasValue && comparisonValue.HasValue && currentValue <= comparisonValue)
            {
                var stringLocalizer = validationContext.GetRequiredService<IStringLocalizer<SharedResource>>();
                var currentPropertyName = validationContext.MemberName
                    ?? throw new InvalidOperationException("The validated member name is not available.");
                var currentValueName = stringLocalizer[currentPropertyName];
                var comparisonPropertyName = stringLocalizer[comparisonProperty];
                var errorMessage = string.Format(stringLocalizer[ErrorMessage!], currentValueName, comparisonPropertyName);

                return new ValidationResult(errorMessage, [currentPropertyName]);
            }

            return ValidationResult.Success;
        }
    }
}
