namespace Core.Utilities.Results
{
    public class SuccessResult : Result
    {
        // Hem başarılı olduğunu (true) bildirip hem de mesaj eklemek için (Örn: "Kayıt başarıyla oluşturuldu")
        public SuccessResult(string message) : base(true, message)
        {
        }

        // Mesajsız sadece başarılı (true) bilgisi dönmek için
        public SuccessResult() : base(true)
        {
        }
    }
}