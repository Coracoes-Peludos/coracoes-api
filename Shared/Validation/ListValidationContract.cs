namespace CoracoesPeludos.Shared.Validation
{
    public partial class ValidationContract
    {
        public ValidationContract IsIn(string value, string[] validValues, string property, string message)
        {
            if (!validValues.Contains(value))
            {
                AddNotification(property, message);
            }

            return this;
        }
    }
}
