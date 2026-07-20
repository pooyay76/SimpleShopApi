namespace SimpleShopApi.Common.Base
{
    public abstract class EntityBase<TKey>
    {
        public TKey Id { get;protected set; }
        public bool IsDeleted { get;private set; }
        public DateTime CreationDateTime { get; private set; } = new();
        public EntityBase()
        {
        }
        public void Delete()
        {
            IsDeleted = true;
        }
        public void Restore()
        {
            IsDeleted = false;
        }
    }
}
