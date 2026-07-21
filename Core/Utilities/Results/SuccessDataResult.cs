namespace Core.Utilities.Results
{
    public class SuccessDataResult<T> : DataResult<T>
    {
        // Hem veri, hem başarı (true), hem de mesaj dönmek için
        public SuccessDataResult(T data, string message) : base(data, true, message)
        {
        }

        // Sadece veri ve başarı (true) dönmek için (mesajsız)
        public SuccessDataResult(T data) : base(data, true)
        {
        }

        // Veri olmadan (null/default) sadece mesaj ve başarı (true) dönmek için
        public SuccessDataResult(string message) : base(default, true, message)
        {
        }

        // Hiçbir şey vermeden sadece boş veri ve başarı (true) dönmek için
        public SuccessDataResult() : base(default, true)
        {
        }
    }
}