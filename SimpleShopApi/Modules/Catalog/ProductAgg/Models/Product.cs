using SimpleShopApi.Common.Base;
using SimpleShopApi.Models.ProductPictureAgg;

namespace SimpleShopApi.Modules.Catalog.ProductAgg.Models
{
    public class Product : EntityBase<long>
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public string Keywords { get; private set; }
        public string PictureUrl { get; private set; }
        public double Price { get;private set; }

        //navigation
        public List<ProductPicture> ProductPictures { get; }

        //used by entity framework
        private Product()
        {

        }

        public Product(string name, string description, string keywords, string picture, double price)
        {
            Name = name;
            Description = description;
            Keywords = keywords;
            PictureUrl = picture;
            Price = price;
        }


        public void Edit(string name, string description, string keywords, string picture, double price)
        {
            Name = name;
            Description = description;
            Keywords = keywords;
            PictureUrl = picture;
            Price = price;
        }
    }
}
