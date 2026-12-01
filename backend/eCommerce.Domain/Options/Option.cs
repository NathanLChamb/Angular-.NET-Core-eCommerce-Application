namespace eCommerce.Domain.Options
{
    public class Option
    {
        private readonly List<OptionValue> _values = [];
        public int Id { get; private set; }
        public string Name { get; private set; }
        public IReadOnlyCollection<OptionValue> Values => _values;

        public Option(string name)
        {
            var verifiedName = VerifyName(name);
            Name = verifiedName;
        }
        internal Option(int id, string name)
        {
            Id = id;
            var verifiedName = VerifyName(name);
            Name = verifiedName;
        }

        public void Rename(string name)
        {
            var verifiedName = VerifyName(name);
            Name = verifiedName;
        }
        public void AddValues(IEnumerable<string> values)
        {
            foreach (var value in values)
            {
                AddValue(new OptionValue(value));
            }
        }
        public void AddValue(OptionValue value)
        {
            if (_values.Any(v => string.Equals(v.Value, value.Value, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(
                    $"Option value {value.Value} already belongs to this option");

            _values.Add(value);
        }
        public void RemoveValue(OptionValue value)
        {
            _values.Remove(value);
        }

        public void UpdateValues(List<(int? id, string value)> values)
        {
            var valueIdsList = values
                .Where(v => v.id.HasValue)
                .Select(v => v.id!.Value)
                .ToHashSet();

            foreach (var existing in _values.ToList())
            {
                if (!valueIdsList.Contains(existing.Id))
                    RemoveValue(existing);
            }

            foreach (var (id, value) in values)
            {
                if (!id.HasValue)
                {
                    AddValue(new OptionValue(value));
                    continue;
                }

                RenameValue(id.Value, value);
            }
        }
        public void RenameValue(int valueId, string name)
        {
            var value = _values.FirstOrDefault(v => v.Id == valueId)
                ?? throw new InvalidOperationException(
                    $"Value ID {valueId} does not belong to this option");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Value name cannot be empty", nameof(name));

            var trimmedValue = name.Trim();

            if (_values.Any(v => v != value &&
                string.Equals(v.Value, trimmedValue, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException(
                    $"Value {trimmedValue} already belongs to this option");

            value.Rename(trimmedValue);
        }

        private static string VerifyName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException(
                    "Option name cannot be empty", nameof(name));

            return name.Trim();
        }
    }
}