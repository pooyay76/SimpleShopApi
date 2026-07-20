using MediatR;
using SimpleShopApi.Common.Base;
using SimpleShopApi.Contracts;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Queries.GetProductsForAdmin
{

    public class GetProductsForAdminQuery :PageRequestParameters,IRequest<GetProductsForAdminQueryResponse>
    {

    }
}
