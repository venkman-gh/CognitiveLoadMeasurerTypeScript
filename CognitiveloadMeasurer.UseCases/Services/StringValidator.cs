namespace CognitiveLoadMeasurer.UseCases.Services
{
    public static class StringValidator
    {
        public static bool IsValidString(string input)
        {
            // Check if the string is null, empty, or consists only of white-space characters
            if (string.IsNullOrWhiteSpace(input))
            {
                return false;
            }

            // Define a set of allowed characters
            var disallowedChars = new HashSet<char>(Path.GetInvalidFileNameChars());
            List<char> disallowed = new List<char>();
            foreach (char c in input)
            {
                if (disallowedChars.Contains(c))
                {
                    disallowed.Add(c);
                }
            }
            if (disallowed.Count > 0) { return false; }
            return true;
        }

    }
}
