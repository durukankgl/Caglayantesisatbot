namespace Core.Utilities.Results
{
    public class ErrorDataResult<T> : DataResult<T>
    {
        // Hata durumunda hem bir veri (veya null), hem başarısızlık (false), hem de hata mesajı dönmek için
        public ErrorDataResult(T data, string message) : base(data, false, message)
        {
        }

        // Sadece veri ve başarısızlık (false) dönmek için
        public ErrorDataResult(T data) : base(data, false)
        {
        }

        // Veri olmadan sadece hata mesajı ve başarısızlık (false) dönmek için
        public ErrorDataResult(string message) : base(default, false, message)
        {
        }

        // Hiçbir şey vermeden sadece boş veri ve başarısızlık (false) dönmek için
        public ErrorDataResult() : base(default, false)
        {
        }
    }
}