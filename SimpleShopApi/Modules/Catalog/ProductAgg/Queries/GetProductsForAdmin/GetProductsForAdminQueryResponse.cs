using SimpleShopApi.Common.Base;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Queries.GetProductsForAdmin
{

    public class ProductForAdminQueryItemResponse
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Picture { get; set; }
    }

    public class GetProductsForAdminQueryResponse : ApiQueryResponseBase<List<ProductForAdminQueryItemResponse>>
    {

    }
}
