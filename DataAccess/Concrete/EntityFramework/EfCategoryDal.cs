using Core.DataAccess.EntityFramework;
using DataAccess.Abstract;
using Entities.Concrete;

namespace DataAccess.Concrete.EntityFramework
{
    // EfEntityRepositoryBase sayesinde ekleme, silme, güncelleme kodlarını yazmıyoruz; hazır geliyor!
    public class EfCategoryDal : EfEntityRepositoryBase<Category, CaglayanTesisatContext>, ICategoryDal
    {
    }
}