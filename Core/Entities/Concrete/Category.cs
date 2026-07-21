using Core.Entities;

namespace Entities.Concrete
{
    public class Category : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; } // Örn: "Musluk/Batarya", "Petek/Isıtma"
        public bool IsActive { get; set; } = true;
    }
}