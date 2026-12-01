using eCommerce.Domain.Products.ProductVariants.ValueObjects;

namespace eCommerce.Domain.Products.ProductVariants
{
    public class ProductVariant
    {
        private readonly List<int> _optionValueIds = [];
        private readonly List<Picture> _pictures = [];
        public int Id { get; private set; }
        public uint Version { get; set; }
        public Sku Sku { get; private set; }
        public StockQuantity StockQuantity { get; private set; }
        public Price Price { get; private set; }
        public IReadOnlyCollection<int> OptionValueIds => _optionValueIds;
        public IReadOnlyList<Picture> Pictures => _pictures;

        #region Constructors
        public ProductVariant(
            Sku sku, 
            Price price, 
            StockQuantity stockQuantity,
            IEnumerable<int> optionValueIds, 
            IEnumerable<Picture>? pictures = null)
        {
            Sku = sku;
            Price = price;
            StockQuantity = stockQuantity;

            SetOptionValueIds(optionValueIds);
            SetPictures(pictures);
        }
        internal ProductVariant(
            int id,
            Sku sku,
            Price price,
            StockQuantity stockQuantity,
            IEnumerable<int> optionValueIds,
            IEnumerable<Picture>? pictures = null)
            : this(sku, price, stockQuantity, optionValueIds, pictures)
        {
            Id = id;
        }
        private ProductVariant() { }
        #endregion

        #region Option Value Management
        private void SetOptionValueIds(IEnumerable<int> optionValueIds)
        {
            var ids = optionValueIds.Distinct().ToList();

            if (ids.Any(id => id < 1))
                throw new ArgumentException(
                    "Invalid option value ID.");

            _optionValueIds.Clear();
            _optionValueIds.AddRange(ids);
        }

        #endregion

        #region Pictures Management
        private void SetPictures(IEnumerable<Picture> pictures)
        {
            _pictures.Clear();
            _pictures.AddRange(pictures);
        }
        #endregion

        #region Sku Management
        public void ChangeSku(Sku sku)
        {
            Sku = sku;
        }
        #endregion

        #region Stock Quantity Management
        public void SetStockQuantity(StockQuantity quantity)
        {
            StockQuantity = quantity;
        }
        public void IncreaseStock(StockQuantity quantity)
        {
            StockQuantity = StockQuantity.Add(quantity);
        }
        public void DecreaseStock(StockQuantity quantity)
        {
            StockQuantity = StockQuantity.Subtract(quantity);
        }
        #endregion

        #region Price Management
        public void SetPrice(Price price)
        {
            Price = price;
        }
        #endregion
    }
}
