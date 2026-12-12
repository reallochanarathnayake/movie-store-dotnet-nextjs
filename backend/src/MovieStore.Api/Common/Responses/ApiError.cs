namespace MovieStore.Api.Common.Responses
{
    public sealed record ApiError
    {
        public required string Code { get; init; }
        public required string Message { get; init; }
        public required string Type { get; init; }
    }
}
