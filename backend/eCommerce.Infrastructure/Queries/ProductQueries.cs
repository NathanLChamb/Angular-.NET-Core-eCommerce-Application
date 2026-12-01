using eCommerce.Application.Features.Categories.DTOs;
using eCommerce.Application.Features.Options.DTOs;
using eCommerce.Application.Features.Products.DTOs;
using eCommerce.Application.Features.Products.Filters;
using eCommerce.Application.Interfaces.Queries;
using eCommerce.Application.Shared;
using eCommerce.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace eCommerce.Infrastructure.Queries
{
    public class ProductQueries(
        eCommerceContext context) 
        : IProductQueries
    {
        private readonly eCommerceContext _context = context;

        public async Task<PagedResult<ProductResponse>> GetPagedAsync(
            ProductSearchFilter filter,
            CancellationToken ct)
        {
            var query = _context.Products
                .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(p =>
                    p.Name.Value.Contains(filter.Search));
            }

            if (filter.CategoryIds.Count > 0)
            {
                query = query.Where(p =>
                    p.CategoryIds.Any(id =>
                        filter.CategoryIds.Contains(id)));
            }

            if (filter.OptionIds.Count > 0)
            {
                query = query.Where(p =>
                    filter.OptionIds.All(optionId =>
                        p.OptionIds.Contains(optionId)));
            }

            if (filter.OptionValueIds.Count > 0)
            {
                query = query.Where(p =>
                    p.Variants.Any(v =>
                        filter.OptionValueIds.All(valueId =>
                            v.OptionValueIds.Contains(valueId))));
            }

            if (filter.MinPrice.HasValue)
            {
                query = query.Where(p =>
                    p.Variants.Any(v =>
                        v.Price.Amount >= filter.MinPrice.Value));
            }

            if (filter.MaxPrice.HasValue)
            {
                query = query.Where(p =>
                    p.Variants.Any(v =>
                        v.Price.Amount <= filter.MaxPrice.Value));
            }

            query = filter.Sort switch
            {
                ProductSort.PriceAscending => query.OrderBy(
                    p => p.Variants.Min(v => v.Price.Amount)),

                ProductSort.PriceDescending => query.OrderByDescending(
                    p => p.Variants.Max(v => v.Price.Amount)),

                _ => query.OrderBy(p => p.Id)
            };

            var totalCount = await query.CountAsync(ct);

            var products = await query
                .Skip((filter.PageNumber - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(p => new
                {
                    Id = p.Id,
                    Name = p.Name.Value,
                    Description = p.Description.Value,
                    CategoryIds = p.CategoryIds.ToList(),
                    OptionIds = p.OptionIds.ToList(),
                    Variants = p.Variants.Select(pv => new
                    {
                        Id = pv.Id,
                        Sku = pv.Sku.Value,
                        Price = pv.Price.Amount,
                        StockQuantity = pv.StockQuantity.Value,
                        OptionValueIds = pv.OptionValueIds.ToList(),
                        Pictures = pv.Pictures.Select(pic => new
                        {
                            Role = pic.Role,
                            Location = pic.Location.ToString()
                        }).ToList()
                    }).ToList()
                })
                .ToListAsync(ct);

            var categoryIds = products
                .SelectMany(p => p.CategoryIds)
                .Distinct()
                .ToList();

            var optionIds = products
                .SelectMany(p => p.OptionIds)
                .Distinct()
                .ToList();

            var optionValueIds = products
                .SelectMany(p => p.Variants)
                .SelectMany(v => v.OptionValueIds)
                .Distinct()
                .ToList();

            var categories = await _context.Categories
                .AsNoTracking()
                .Where(c => categoryIds.Contains(c.Id))
                .Select(c => new CategoryResponse
                {
                    Id = c.Id,
                    Name = c.Name
                })
                .ToListAsync(ct);

            var options = await _context.Options
                .AsNoTracking()
                .Where(o => optionIds.Contains(o.Id))
                .Select(o => new OptionResponse
                {
                    Id = o.Id,
                    Name = o.Name
                })
                .ToListAsync(ct);

            var optionValues = await _context.OptionValues
                .AsNoTracking()
                .Where(ov => optionValueIds.Contains(ov.Id))
                .Select(ov => new OptionValueResponse
                {
                    Id = ov.Id,
                    Value = ov.Value
                })
                .ToListAsync(ct);

            var categoryLookup = categories.ToDictionary(c => c.Id);
            var optionLookup = options.ToDictionary(o => o.Id);
            var optionValueLookup = optionValues.ToDictionary(ov => ov.Id);

            var items = products.Select(p => new ProductResponse
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,

                Categories = p.CategoryIds
                    .Where(id => categoryLookup.ContainsKey(id))
                    .Select(id => categoryLookup[id])
                    .ToList(),

                Options = p.OptionIds
                    .Where(id => optionLookup.ContainsKey(id))
                    .Select(id => optionLookup[id])
                    .ToList(),

                ProductVariants = p.Variants.Select(v =>
                    new ProductVariantResponse
                    {
                        Id = v.Id,
                        Sku = v.Sku,
                        Price = v.Price,
                        StockQuantity = v.StockQuantity,

                        OptionValues = v.OptionValueIds
                            .Where(id => optionValueLookup.ContainsKey(id))
                            .Select(id => optionValueLookup[id])
                            .ToList(),

                        Pictures = v.Pictures.Select(pic =>
                            new PictureResponse
                            {
                                Role = pic.Role,
                                Location = pic.Location
                            }).ToList()
                    }).ToList()
            }).ToList();

            return new PagedResult<ProductResponse>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = filter.PageNumber,
                PageSize = filter.PageSize
            };
        }

        public async Task<ProductResponse?> GetByIdAsync(
            int id, 
            CancellationToken ct)
        {
            var product = await _context.Products
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new
                {
                    Id = p.Id,
                    Name = p.Name.Value,
                    Description = p.Description.Value,
                    CategoryIds = p.CategoryIds.ToList(),
                    OptionIds = p.OptionIds.ToList(),
                    Variants = p.Variants.Select(pv => new
                    {
                        Id = pv.Id,
                        Sku = pv.Sku.Value,
                        Price = pv.Price.Amount,
                        StockQuantity = pv.StockQuantity.Value,
                        OptionValueIds = pv.OptionValueIds.ToList(),
                        Pictures = pv.Pictures.Select(p => new
                        {
                            Role = p.Role,
                            Location = p.Location.ToString()
                        }).ToList()
                    }).ToList()
                })
                .FirstOrDefaultAsync(ct);

            if (product == null) return null;

            var categories = await _context.Categories
               .AsNoTracking()
               .Where(c => product.CategoryIds.Contains(c.Id))
               .Select(c => new CategoryResponse
               {
                   Id = c.Id,
                   Name = c.Name
               })
               .ToListAsync(ct);

            var options = await _context.Options
                .AsNoTracking()
                .Where(o => product.OptionIds.Contains(o.Id))
                .Select(o => new OptionResponse
                {
                    Id = o.Id,
                    Name = o.Name,
                    OptionValues = o.Values.Select(ov => new OptionValueResponse
                    {
                        Id = ov.Id,
                        Value = ov.Value
                    })
                    .ToList()
                })
                .ToListAsync(ct);

            var optionValueIds = product.Variants
                .SelectMany(v => v.OptionValueIds)
                .Distinct()
                .ToList();

            var optionValues = await _context.OptionValues
                .AsNoTracking()
                .Where(ov => optionValueIds.Contains(ov.Id))
                .Select(ov => new OptionValueResponse
                {
                    Id = ov.Id,
                    Value = ov.Value
                })
                .ToListAsync(ct);

            var categoryLookup = categories.ToDictionary(c => c.Id);
            var optionLookup = options.ToDictionary(o => o.Id);
            var optionValueLookup = optionValues.ToDictionary(ov => ov.Id);

            return new ProductResponse
            {
                Id = product.Id,
                Name = product.Name,
                Description = product.Description,

                Categories = product.CategoryIds
                    .Where(id => categoryLookup.ContainsKey(id))
                    .Select(id => categoryLookup[id])
                    .ToList(),

                Options = product.OptionIds
                    .Where(id => optionLookup.ContainsKey(id))
                    .Select(id => optionLookup[id])
                    .ToList(),

                ProductVariants = product.Variants.Select(v =>
                    new ProductVariantResponse
                    {
                        Id = v.Id,
                        Sku = v.Sku,
                        Price = v.Price,
                        StockQuantity = v.StockQuantity,

                        OptionValues = v.OptionValueIds
                            .Where(id => optionValueLookup.ContainsKey(id))
                            .Select(id => optionValueLookup[id])
                            .ToList(),

                        Pictures = v.Pictures.Select(pic =>
                            new PictureResponse
                            {
                                Role = pic.Role,
                                Location = pic.Location
                            }).ToList()
                    }).ToList()
            };
        }

        public async Task<VariantDetailsResponse?> GetVariantDetailsAsync(
            int productVariantId, 
            CancellationToken ct)
        {
            return await _context.Products
                .SelectMany(p => p.Variants.Where(v => v.Id == productVariantId),
                    (p, v) => new VariantDetailsResponse
                    {
                        ProductVariantId = v.Id,
                        ProductName = p.Name.Value,
                        Sku = v.Sku.Value,
                        ImageUrl = v.Pictures.Select(pic => pic.Location.ToString()).FirstOrDefault(),
                        UnitPrice = v.Price.Amount
                    })
                    .SingleOrDefaultAsync(ct);
        }
    }
}

