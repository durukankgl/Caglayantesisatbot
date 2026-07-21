using System.Collections.Generic;
using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface IServiceRequestService
    {
        IDataResult<List<ServiceRequest>> GetAll();
        IDataResult<ServiceRequest> GetById(int id);
        IDataResult<List<ServiceRequest>> GetByStatus(string status); // "Bekliyor", "Tamamlandı" gibi durumlara göre filtrelemek için
        IResult Add(ServiceRequest serviceRequest);
        IResult Update(ServiceRequest serviceRequest);
        IResult Delete(ServiceRequest serviceRequest);
    }
}