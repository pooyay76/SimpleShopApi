using SimpleShopApi.Common.Base;

namespace SimpleShopApi.Models.InventoryAgg
{
    public class InventoryOperation : EntityBase<long>
    {
        public long? OrderItemId { get; set; }
        public long InventoryId { get; set; }
        public string Message { get; set; }
        public int Quantity { get; set; }
        public string OperatorName { get; set; }
        public long OperatorId { get; set; }
        public bool IsPurchaseOperation { get; set; }

    }
}
