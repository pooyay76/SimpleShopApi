using SimpleShopApi.Common.Base;

namespace SimpleShopApi.Models.ProductDiscountAgg
{
    public class ProductDiscount:EntityBase<long>
    {
        public long ProductId { get; private set; }

        public bool IsActive { get; private set; } = false;


        // between 0 and 100
        public int DiscountPercentage { get; private set; } = 0;    


        public DateTime StartDateTime { get; private set; }
        public DateTime EndDateTime { get; private set; }


        private ProductDiscount()
        {
            
        }

        public ProductDiscount(long productId, bool isActive, int discountPercentage, DateTime startDateTime, DateTime endDateTime)
        {
            ProductId = productId;
            IsActive = isActive;
            DiscountPercentage = discountPercentage;
            StartDateTime = startDateTime;
            EndDateTime = endDateTime;
        }


    }
}
