namespace SimpleShopApi.Dtos
{
    public class ProductPictureDto
    {
        public long Id { get; set; }
        public string PictureUrl { get; set; }
        public long ProductId { get; set; }
    }
}
