namespace SimpleShopApi.Dtos
{
    public class InventoryDto
    {
        public long Id { get; set; }
        public long ProductId { get; set; }
        public int Quantity { get; set; }
    }
}
