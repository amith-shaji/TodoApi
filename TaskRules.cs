namespace TodoApi
{
    public static class TaskRules
    {
        public static string? ValidateTitle(string? title)
        {
            if (string.IsNullOrWhiteSpace(title)) return "Title must not be empty";
            if (title.Length > 100) return "Title must be less than or equal to 100 characters";
            return null;
        }

    }
}
