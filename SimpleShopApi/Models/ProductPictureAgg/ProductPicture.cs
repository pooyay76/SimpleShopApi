#nullable enable
using SimpleShopApi.Common.Base;
using SimpleShopApi.Modules.Catalog.ProductAgg.Models;

namespace SimpleShopApi.Models.ProductPictureAgg
{
    public class ProductPicture : EntityBase<long>
    {
        public string PictureUrl { get; private set; }
        public long? ProductId { get; private set; }

        //navigation
        public Product? Product { get; set; }

        public ProductPicture(string pictureUrl, long? productId=null)
        {
            PictureUrl = pictureUrl;
            ProductId = productId;
        }
        public void Edit(long? productId)
        {
            ProductId = productId;
        }
    }
}
