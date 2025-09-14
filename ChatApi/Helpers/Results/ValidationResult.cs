namespace ChatApi.Helpers.Results
{
    public class ValidationResult
    {
        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        public static ValidationResult Success() => new() { IsValid = true };
        public static ValidationResult Fail(string error) => new() { IsValid = false, ErrorMessage = error };
    }
}
