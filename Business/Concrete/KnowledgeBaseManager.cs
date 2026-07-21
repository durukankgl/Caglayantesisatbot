using System.Collections.Generic;
using Business.Abstract;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;

namespace Business.Concrete
{
    public class KnowledgeBaseManager : IKnowledgeBaseService
    {
        private readonly IKnowledgeBaseDal _knowledgeBaseDal;

        public KnowledgeBaseManager(IKnowledgeBaseDal knowledgeBaseDal)
        {
            _knowledgeBaseDal = knowledgeBaseDal;
        }

        public IResult Add(KnowledgeBase knowledgeBase)
        {
            _knowledgeBaseDal.Add(knowledgeBase);
            return new SuccessResult("Bilgi tabanı makalesi başarıyla eklendi.");
        }

        public IResult Delete(KnowledgeBase knowledgeBase)
        {
            _knowledgeBaseDal.Delete(knowledgeBase);
            return new SuccessResult("Bilgi tabanı makalesi başarıyla silindi.");
        }

        public IDataResult<List<KnowledgeBase>> GetAll()
        {
            return new SuccessDataResult<List<KnowledgeBase>>(_knowledgeBaseDal.GetList(), "Tüm makaleler listelendi.");
        }

        public IDataResult<List<KnowledgeBase>> GetByCategoryId(int categoryId)
        {
            return new SuccessDataResult<List<KnowledgeBase>>(_knowledgeBaseDal.GetList(k => k.CategoryId == categoryId), "Kategoriye ait makaleler listelendi.");
        }

        public IDataResult<KnowledgeBase> GetById(int id)
        {
            return new SuccessDataResult<KnowledgeBase>(_knowledgeBaseDal.Get(k => k.Id == id));
        }

        public IResult Update(KnowledgeBase knowledgeBase)
        {
            _knowledgeBaseDal.Update(knowledgeBase);
            return new SuccessResult("Bilgi tabanı makalesi başarıyla güncellendi.");
        }
    }
}