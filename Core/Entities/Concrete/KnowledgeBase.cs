using Core.Entities;

namespace Entities.Concrete
{
    public class KnowledgeBase : IEntity
    {
        public int Id { get; set; }
        public int CategoryId { get; set; } // Hangi kategoriye ait olduğu
        public string Question { get; set; } // Örnek Soru
        public string Answer { get; set; } // Botun vereceği çözüm tavsiyesi
        public string Keywords { get; set; } // Kelime eşleşmesi için anahtar kelimeler
        public bool IsActive { get; set; } = true;

        // Kategori ilişkisi (Navigation Property)
        public Category Category { get; set; }
    }
}
