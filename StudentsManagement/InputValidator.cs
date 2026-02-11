namespace StudentsManagement
{
    /// <summary>
    /// Utility class for input validation
    /// </summary>
    public static class InputValidator
    {
        // Validate and parse a double value
        public static Result ValidateDouble(string input, double min, double max)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    return new Result(false, "Input cannot be empty");
                }

                if (!double.TryParse(input, out double value))
                {
                    return new Result(false, "Invalid number format");
                }

                if (value < min || value > max)
                {
                    return new Result(false, $"Value must be between {min} and {max}");
                }

                return new Result(true, "Valid input", value);
            }
            catch (Exception ex)
            {
                return new Result(false, $"Validation error: {ex.Message}");
            }
        }

        // Validate string is not empty
        public static Result ValidateString(string input, string fieldName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    return new Result(false, $"{fieldName} cannot be empty");
                }

                return new Result(true, "Valid input", input.Trim());
            }
            catch (Exception ex)
            {
                return new Result(false, $"Validation error: {ex.Message}");
            }
        }

        // Validate integer choice within range
        public static Result ValidateChoice(string input, int min, int max)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(input))
                {
                    return new Result(false, "Input cannot be empty");
                }

                if (!int.TryParse(input, out int value))
                {
                    return new Result(false, "Invalid number format");
                }

                if (value < min || value > max)
                {
                    return new Result(false, $"Choice must be between {min} and {max}");
                }

                return new Result(true, "Valid input", value);
            }
            catch (Exception ex)
            {
                return new Result(false, $"Validation error: {ex.Message}");
            }
        }
    }
}
