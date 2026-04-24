using System;
using Core.Entities;

namespace Core.Specifications;

public class ProductSpecification:BaseSpecification<Product>
{
    public ProductSpecification(Productspecparms specparms): base
    (x=>
    (specparms.Types.Count==0 || specparms.Types.Contains(x.Type))&&(string.IsNullOrEmpty(specparms.Search) || x.Name.ToLower().Contains(specparms.Search)) 
    )

       {
        if(specparms.PageSize > 0)
        {
        ApplyPagination(specparms.PageSize*(specparms.pageIndex-1), specparms.PageSize);
        switch(specparms.Sort){
            case "priceAsc":
                AddOrderedBy(x => x.Price);
                break;
            case "priceDesc":
                AddOrderedByDesc(x => x.Price);
                break;
            default:
                AddOrderedBy(x => x.Name);
                break;
        }

    }
}
}
