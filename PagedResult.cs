namespace TodoApi
{
    public record PagedResult<T>(
        List<T> Items,
        int Total,
        int Page,
        int Size
    );
}