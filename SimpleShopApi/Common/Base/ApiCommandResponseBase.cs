namespace SimpleShopApi.Common.Base
{
    public class ApiCommandResponseBase<TData>
    {
        public bool IsSuccess { get; set; }
        public TData Data { get; set; }
        public string[] Errors { get; set; } = [];

    }
}
