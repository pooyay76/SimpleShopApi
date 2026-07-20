namespace SimpleShopApi.Commands.InventoryAgg
{
    public class IncreaseProductQuantityCommand
    {
        public long ProductId { get; set; }
        public string Message { get; set; }
        public int Quantity { get; set; }
    }
}
