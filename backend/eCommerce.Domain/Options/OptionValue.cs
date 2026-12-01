namespace eCommerce.Domain.Options
{
    public class OptionValue
    {
        public int Id { get; private set; }
        public string Value { get; private set; }
        public OptionValueStatus Status { get; private set; }
        public OptionValue(string value)
        {
            var verifiedName = VerifyName(value);
            Value = verifiedName;
        }
        internal OptionValue(int id, string value)
        {
            Id = id;
            var verifiedName = VerifyName(value);
            Value = verifiedName;
        }

        internal void Rename(string name)
        {
            var verifiedName = VerifyName(name);
            Value = verifiedName;
        }

        private static string VerifyName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Value name cannot be empty", nameof(name));

            return name.Trim();
        }
    }
}
