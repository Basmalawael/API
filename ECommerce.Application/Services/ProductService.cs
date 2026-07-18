using AutoMapper;
using ECommerce.Application.Common;
using ECommerce.Application.Contracts;
using ECommerce.Application.DTOs.Product;
using ECommerce.Application.Specification;
using ECommerce.Domin.Contracts;
using ECommerce.Domin.Entities.Products;
using ECommerce.Infrastructure.Specification;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ECommerce.Application.Services
{
    public class ProductService : IProductsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand , int>().GetAllAsync(ct);

            // Table ProductBrand == BrandDto 
            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);

            return Result<IReadOnlyList<BrandDto>>.Ok(data);
        }

        public async Task<Result<PaginatedResult<ProductDto>>>GetAllProductsAsync(ProductqueryParams queryPrams, CancellationToken ct = default)
        {
            var Spec = new ProductWithBrandAndTypeSpec(queryPrams);

            var products = await _unitOfWork.GetRepository<Product , int>().GetAllAsync(Spec , ct);

            // Table Products == ProductDto 
            var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);

            var countSpec = new ProductCountSpecification(queryPrams);

            var countofAllProduct = await _unitOfWork.GetRepository<Product, int>().CountAsync(countSpec);

            var result = new PaginatedResult<ProductDto>( queryPrams.PageIndex, queryPrams.pageSize, countofAllProduct ,data );

            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }

        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType , int>().GetAllAsync(ct);

            //  ProductType === Type Dto
            var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);

            return Result<IReadOnlyList<TypeDto>>.Ok(data);
              

        }

        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var Spec = new ProductWithBrandAndTypeSpec(id);

            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(Spec, ct);
            if (product == null)
                return Result<ProductDto>.Fail(Error.NotFound("Product.NotFound" , $"Product With Id {id} NotFound"));

            return Result<ProductDto>.Ok(_mapper.Map<ProductDto>(product));
        }
    }
}
