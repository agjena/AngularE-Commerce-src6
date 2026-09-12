using API.Core.DbModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace API.Core.Specifications
{
    public class ProductWithFiltersForCountSpecification : BaseSpecification<Product>
    {
        public ProductWithFiltersForCountSpecification(ProductSpecParams productSpecParams)
            : base(p =>
                (string.IsNullOrEmpty(productSpecParams.Search) || p.Name.ToLower().Contains(productSpecParams.Search)) &&
                (!productSpecParams.BrandId.HasValue || p.ProductBrandId == productSpecParams.BrandId.Value) &&
                (!productSpecParams.TypeId.HasValue || p.ProductTypeId == productSpecParams.TypeId.Value))
        {
            
        }
    }
}
