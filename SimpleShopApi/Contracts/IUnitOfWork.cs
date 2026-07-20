namespace SimpleShopApi.Contracts
{
    public interface IUnitOfWork
    {
        Task CommitAsync();
    }
}
