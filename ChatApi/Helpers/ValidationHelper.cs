using ChatApi.Helpers.Results;

namespace ChatApi.Helpers
{
    public static class ValidationHelper
    {
        public static ValidationResult ValidateMessageText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return ValidationResult.Fail("Сообщение не может быть пустым");

            if (text.Length > 2000)
                return ValidationResult.Fail("Сообщение слишком длинное (максимум 2000 символов)");

            return ValidationResult.Success();
        }
    }
}