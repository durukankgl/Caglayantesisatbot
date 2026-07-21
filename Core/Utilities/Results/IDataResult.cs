namespace Core.Utilities.Results
{
    // Hem işlem sonucunu/mesajını hem de asıl veriyi dönmek için kullanacağız.
    public interface IDataResult<T> : IResult
    {
        T Data { get; }
    }
}