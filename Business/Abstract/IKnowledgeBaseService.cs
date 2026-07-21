using System.Collections.Generic;
using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface IKnowledgeBaseService
    {
        IDataResult<List<KnowledgeBase>> GetAll();
        IDataResult<KnowledgeBase> GetById(int id);
        IDataResult<List<KnowledgeBase>> GetByCategoryId(int categoryId); // Kategoriye göre makaleleri getirmek için
        IResult Add(KnowledgeBase knowledgeBase);
        IResult Update(KnowledgeBase knowledgeBase);
        IResult Delete(KnowledgeBase knowledgeBase);
    }
}