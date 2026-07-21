using Core.DataAccess;
using Entities.Concrete;

namespace DataAccess.Abstract
{
    public interface ICategoryDal : IEntityRepository<Category>
    {
        // İleride sadece bu tabloya özel bir SQL sorgusu gerekirse buraya yazacağız.
    }
}