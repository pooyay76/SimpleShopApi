using SimpleShopApi.Common.Base;

namespace SimpleShopApi.Modules.Catalog.ProductCategoryAgg.Models
{
    public class ProductCategory : EntityBase<long>
    {
        public string Name { get; private set; }
    }
}
