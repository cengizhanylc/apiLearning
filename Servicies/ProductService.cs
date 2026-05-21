using System.Globalization;
using Microsoft.EntityFrameworkCore;
using webApi.models;
using webApi.Models;
using webApi.Repository;
using AutoMapper;

namespace webApi.Servicies
{
    public class ProductService : IProductService
    {
        private readonly IgenericRepository<Product> _repository;
        private readonly IMapper _mapper;

        public ProductService(IgenericRepository<Product> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<ProductDto>> GetAllProductsAsync()
        {
            IEnumerable<Product> products = await _repository.GetAllAsync();
            var productList = _mapper.Map<List<ProductDto>>(products);
            return productList;
        }

        public async Task<Result<ProductDto>> GetPagedFilteredSortedAsync(int page, int pageSize, string? sortBy, string? search)
        {
            var query = await _repository.GetAllAsQueryableAsync();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(p => p.Name.Contains(search));
            }

            query = ApplySorting(query, sortBy);

            var totalCount = await query.CountAsync();
            var data = await query.Skip((page - 1) * pageSize).Take(pageSize).AsNoTracking().ToListAsync();

            var dtoData = data.Select(p => new ProductDto
            {
                Id = p.Id,
                Name = p.Name,
                Price = p.Price,
                Stock = p.Stock
            });

            return new Result<ProductDto>(dtoData, totalCount, page, pageSize);

        }

        public async Task<ProductDto?> GetProductByIdAsync(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            var productDto = _mapper.Map<ProductDto>(product);
            return productDto;
        }

        public async Task AddProductAsync(ProductSaveDto product)
        {
            //Product newProduct = new Product
            //{
            //    Name = product.Name,
            //    Price = product.Price,
            //    Stock = product.Stock
            //};
            var productEntity = _mapper.Map<Product>(product);
            await _repository.AddAsync(productEntity);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateProductAsync(int id, ProductSaveDto product)
        {
            var currentProduct = await _repository.GetByIdAsync(id);
            if (currentProduct != null)
            {
                //currentProduct.Name = product.Name;
                //currentProduct.Price = product.Price;
                //currentProduct.Stock = product.Stock;

                var updatedProduct = _mapper.Map<Product>(product);

                _repository.Update(currentProduct);
                await _repository.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Product not found");
            }
        }

        public async Task DeleteProductAsync(int id)
        {
            var currentProduct = await _repository.GetByIdAsync(id);
            if (currentProduct != null)
            {
                _repository.Delete(currentProduct);
                await _repository.SaveChangesAsync();
            }
            else
            {
                throw new Exception("Product not found");
            }
        }

        private IQueryable<Product> ApplySorting(IQueryable<Product> query, string? sortBy)
        {
            if(string.IsNullOrEmpty(sortBy))
                return query.OrderBy(p => p.Id);

            TextInfo textInfo = CultureInfo.InvariantCulture.TextInfo;
             sortBy = textInfo.ToTitleCase(sortBy.ToLower());    

            bool descending = sortBy.StartsWith("-");
            string property = descending ? sortBy.Substring(1) : sortBy;

            return descending
                ? query.OrderByDescending(p => EF.Property<object>(p, property))
                : query.OrderBy(p => EF.Property<object>(p, property));
        }
    }
}