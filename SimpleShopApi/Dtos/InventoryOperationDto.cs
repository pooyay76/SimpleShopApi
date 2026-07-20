namespace SimpleShopApi.Dtos
{
    public class InventoryOperationDto
    {
        public long Id { get; set; }
        public long OrderItemId { get; set; }
        public long InventoryId { get; set; }
        public string Message { get; set; }
        public int Quantity { get; set; }
        public string OperatorName { get; set; }
        public long OperatorId { get; set; }
        public bool IsPurchaseOperation { get; set; }

    }
}
