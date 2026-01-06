using System.ComponentModel.DataAnnotations;

namespace ClinicManagementSystem.Custom
{
    public class RequiredIfAttribute : ValidationAttribute
    {
        private readonly string _dependentProperty;
        private readonly string _targetValue;

        public RequiredIfAttribute(string dependentProperty, string targetValue)
        {
            _dependentProperty = dependentProperty;
            _targetValue = targetValue;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var containerType = validationContext.ObjectInstance.GetType();
            var field = containerType.GetProperty(_dependentProperty);
            var dependentValue = field?.GetValue(validationContext.ObjectInstance)?.ToString();

            if (dependentValue == _targetValue && string.IsNullOrWhiteSpace(value?.ToString()))
            {
                return new ValidationResult(ErrorMessage ?? $"{validationContext.DisplayName} is required.");
            }

            return ValidationResult.Success;
        }
    }
}
