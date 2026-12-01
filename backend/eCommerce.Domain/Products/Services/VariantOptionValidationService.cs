using eCommerce.Domain.Options;
using eCommerce.Domain.Products.ProductVariants;

namespace eCommerce.Domain.Products.Services
{
    public static class VariantOptionValidationService
    {
        public static void ValidateAllVariantOptions(
            Product product,
            IEnumerable<ProductVariant> variants,
            IEnumerable<Option> options)
        {
            ArgumentNullException.ThrowIfNull(product);
            ArgumentNullException.ThrowIfNull(variants);
            ArgumentNullException.ThrowIfNull(options);

            var variantList = variants.ToList();
            var optionList = options.ToList();

            if (optionList.Select(o => o.Id).Distinct().Count() != optionList.Count)
                throw new InvalidOperationException(
                    "Duplicate options were provided.");


            foreach (var variant in variantList)
            {
                ValidateVariantOptions(
                    product,
                    variant,
                    optionList);
            }
        }
        public static void ValidateVariantOptions(
            Product product,
            ProductVariant variant,
            IEnumerable<Option> options)
        {
            ArgumentNullException.ThrowIfNull(product);
            ArgumentNullException.ThrowIfNull(variant);
            ArgumentNullException.ThrowIfNull(options);

            var optionList = options.ToList();

            if (!product.OptionIds.ToHashSet()
                .SetEquals(optionList.Select(o => o.Id)))
            {
                throw new InvalidOperationException(
                    "Options do not match the product options.");
            }

            var selectedValueIds = variant.OptionValueIds.ToList();

            if (selectedValueIds.Count != selectedValueIds.Distinct().Count())
            {
                throw new InvalidOperationException(
                    "Variant contains duplicate option values.");
            }

            var selectedValueIdSet = selectedValueIds.ToHashSet();

            foreach (var option in optionList)
            {
                var matchingValues = option.Values
                    .Count(v => selectedValueIdSet.Contains(v.Id));

                if (matchingValues != 1)
                {
                    throw new InvalidOperationException(
                        $"Variant must contain exactly one value for option {option.Id}.");
                }
            }

            var validValueIds = optionList
                .SelectMany(o => o.Values)
                .Select(v => v.Id)
                .ToHashSet();

            if (selectedValueIdSet.Any(id => !validValueIds.Contains(id)))
            {
                throw new InvalidOperationException(
                    "Variant contains an option value that does not belong to the product options.");
            }
        }

        public static void ValidateVariantOptionRemoval(
            Product product,
            int optionId,
            IEnumerable<Option> options)
        {
            ArgumentNullException.ThrowIfNull(product);
            ArgumentNullException.ThrowIfNull(options);

            if (!product.OptionIds.Contains(optionId))
                throw new InvalidOperationException(
                    $"Option {optionId} does not belong to this product.");

            var option = options.FirstOrDefault(o => o.Id == optionId)
                ?? throw new InvalidOperationException(
                    $"Option {optionId} could not be found.");

            var optionValueIds = option.Values
                .Select(v => v.Id)
                .ToHashSet();

            var isOptionInUse = product.Variants.Any(variant =>
                variant.OptionValueIds.Any(id => optionValueIds.Contains(id)));

            if (isOptionInUse)
                throw new InvalidOperationException(
                    $"Cannot remove option {optionId} because one or more product variants use its values.");
        }

        public static void ValidateOptionsReplacement(
            Product product,
            IEnumerable<int> newOptionIds,
            IEnumerable<Option> currentOptions)
        {
            ArgumentNullException.ThrowIfNull(product);
            ArgumentNullException.ThrowIfNull(newOptionIds);
            ArgumentNullException.ThrowIfNull(currentOptions);

            var newIds = newOptionIds.ToHashSet();
            var currentOptionList = currentOptions.ToList();

            var removedOptionIds = product.OptionIds
                .Except(newIds)
                .ToHashSet();

            foreach (var optionId in removedOptionIds)
            {
                ValidateVariantOptionRemoval(
                    product,
                    optionId,
                    currentOptionList);
            }
        }
    }
}
