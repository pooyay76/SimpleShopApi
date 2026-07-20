#nullable enable
namespace SimpleShopApi.Common.Base
{
    public class ApiQueryResponseBase<TData>
    {
        public TData? Data { get; private set; }
        public int TotalItemsCount { get; private set; }
        public int PageSize { get; private set; }
        public int TotalPagesCount { get;private set; }
        public bool IsSuccess { get; private set; } = true;
        public string[] Errors { get; private set; } = [];

        public void Failed(string message)
        {
            IsSuccess = false;
            Errors.Append(message);
        }
        public void Failed(string[] messages)
        {
            IsSuccess = false;
            foreach (var message in messages)
            {
                Errors.Append(message);
            }
        }
        public void Success(TData data,int totalItems,int pageSize)
        {
            TotalItemsCount = totalItems;
            PageSize = pageSize;
            TotalPagesCount = TotalPagesCount % PageSize == 0 ? TotalPagesCount / PageSize : TotalPagesCount / PageSize + 1;

        }

    }
}
