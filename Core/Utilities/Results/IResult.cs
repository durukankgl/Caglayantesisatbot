namespace Core.Utilities.Results
{
    // Sadece işlem sonucu ve mesaj döndürmek istediğimiz yerlerde (Örn: "Ürün başarıyla eklendi") kullanacağız.
    public interface IResult
    {
        bool Success { get; }
        string Message { get; }
    }
}