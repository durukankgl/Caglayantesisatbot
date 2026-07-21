namespace Core.Utilities.Results
{
    public class ErrorResult : Result
    {
        // Hem işlemin başarısız olduğunu (false) bildirip hem de hata mesajı eklemek için (Örn: "Bu kategori zaten mevcut!")
        public ErrorResult(string message) : base(false, message)
        {
        }

        // Mesajsız sadece başarısız (false) bilgisi dönmek için
        public ErrorResult() : base(false)
        {
        }
    }
}