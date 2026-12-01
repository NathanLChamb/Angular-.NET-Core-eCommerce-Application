using eCommerce.Domain.Products.ProductValueObjects;
using eCommerce.Domain.Products.ProductVariants;
using eCommerce.Domain.Products.ProductVariants.ValueObjects;

namespace eCommerce.Domain.Products
{
    public class Product
    {
        private readonly List<int> _categoryIds = [];
        private readonly List<int> _optionIds = [];
        private readonly List<ProductVariant> _variants = [];
        public int Id { get; private set; }
        public Name Name { get; private set; }
        public Description Description { get; private set; }
        public IReadOnlyCollection<int> CategoryIds => _categoryIds;
        public IReadOnlyCollection<int> OptionIds => _optionIds;
        public IReadOnlyCollection<ProductVariant> Variants => _variants;
        public Product(Name name)
        {
            Name = name;
            Description = Description.None;
        }
        internal Product(int id, Name name)
        {
            Id = id;
            Name = name;
            Description = Description.None;
        }
        private Product() { }
        
        public void Rename(Name name)
        {
            Name = name;
        }

        public void SetDescription(Description description)
        {
            Description = description;
        }
        public void RemoveDescription()
        {
            Description = Description.None;
        }

        public void AddCategories(IEnumerable<int> categoryIds)
        {
            var categoryIdList = categoryIds.Distinct().ToList();

            foreach (int categoryId in categoryIdList)
            {
                AddCategory(categoryId);
            }
        }
        public void AddCategory(int categoryId)
        {
            if (_categoryIds.Contains(categoryId))
                throw new InvalidOperationException(
                    "Category already assigned to this product");

            _categoryIds.Add(categoryId);
        }
        public void RemoveCategory(int categoryId)
        {
            _categoryIds.Remove(categoryId);
        }
        public void UpdateCategories(IEnumerable<int> categoryIds)
        {
            ArgumentNullException.ThrowIfNull(categoryIds);

            var newCategoryIds = categoryIds.ToHashSet();

            _categoryIds.Clear();

            foreach (var categoryId in newCategoryIds)
            {
                _categoryIds.Add(categoryId);
            }
        }
        public void AddOptions(IEnumerable<int> optionIds)
        {
            var optionIdList = optionIds.Distinct().ToList();

            foreach (var optionId in optionIdList)
            {
                AddOption(optionId);
            }
        }
        public void AddOption(int optionId)
        {
            if (_optionIds.Contains(optionId))
                throw new InvalidOperationException(
                    "Option already assigned to this product");

            _optionIds.Add(optionId);
        }
        public void RemoveOption(int optionId)
        {
            _optionIds.Remove(optionId);
        }
        public void UpdateOptions(IEnumerable<int> optionIds)
        {
            ArgumentNullException.ThrowIfNull(optionIds);

            var newOptionIds = optionIds.ToHashSet();

            _optionIds.Clear();

            foreach (var optionId in newOptionIds)
            {
                _optionIds.Add(optionId);
            }
        }

        public void AddVariants(IEnumerable<ProductVariant> variants)
        {
            var variantList = variants.ToList();

            foreach (var variant in variantList)
            {
                AddVariant(variant);
            }
        }
        public void AddVariant(ProductVariant variant)
        {
            ArgumentNullException.ThrowIfNull(variant);

            if (_variants.Any(v => v.Sku == variant.Sku))
                throw new InvalidOperationException(
                    $"Variant {variant.Sku} already belongs to this product.");

            if (variant.Id > 0 && _variants.Any(v => v.Id == variant.Id))
                throw new InvalidOperationException(
                    $"Variant ID {variant.Id} already belongs to this product.");

            _variants.Add(variant);
        }
        public void RemoveVariant(ProductVariant variant)
        {
            _variants.Remove(variant);
        }
        public void UpdateVariants(IEnumerable<ProductVariant> variants)
        {
            ArgumentNullException.ThrowIfNull(variants);

            var variantList = variants.ToList();

            if (variantList.Select(v => v.Sku).Distinct().Count() != variantList.Count)
                throw new InvalidOperationException(
                    "Duplicate variant SKUs are not allowed.");

            var existingIds = variantList
                .Where(v => v.Id > 0)
                .Select(v => v.Id);

            if (existingIds.Distinct().Count() != existingIds.Count())
                throw new InvalidOperationException(
                    "Duplicate variant IDs are not allowed.");

            _variants.Clear();

            foreach (var variant in variantList)
            {
                _variants.Add(variant);
            }
        }

        public void ChangeVariantSku(ProductVariant variant, Sku sku)
        {
            if (_variants.Any(v => v != variant && v.Sku == sku))
                throw new InvalidOperationException($"Variant {sku} already belongs to this product.");
            
            variant.ChangeSku(sku);
        }

        //public void RemoveVariantsNotIn(ISet<int> variantIds)
        //{
        //    _variants.RemoveAll(v => !variantIds.Contains(v.Id));
        //}
    }
}
