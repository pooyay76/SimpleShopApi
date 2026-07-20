using SimpleShopApi.Contracts;

namespace SimpleShopApi.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ShopContext shopContext;

        public UnitOfWork(ShopContext shopContext)
        {
            this.shopContext = shopContext;
        }

        public async Task CommitAsync()
        {
            await shopContext.SaveChangesAsync();
        }
    }
}
