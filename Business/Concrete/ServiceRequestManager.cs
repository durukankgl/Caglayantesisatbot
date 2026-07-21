using System.Collections.Generic;
using Business.Abstract;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;

namespace Business.Concrete
{
    public class ServiceRequestManager : IServiceRequestService
    {
        private readonly IServiceRequestDal _serviceRequestDal;

        public ServiceRequestManager(IServiceRequestDal serviceRequestDal)
        {
            _serviceRequestDal = serviceRequestDal;
        }

        public IResult Add(ServiceRequest serviceRequest)
        {
            _serviceRequestDal.Add(serviceRequest);
            return new SuccessResult("Arıza talebiniz başarıyla alındı. En kısa sürede dönüş sağlanacaktır.");
        }

        public IResult Delete(ServiceRequest serviceRequest)
        {
            _serviceRequestDal.Delete(serviceRequest);
            return new SuccessResult("Arıza talebi sistemden silindi.");
        }

        public IDataResult<List<ServiceRequest>> GetAll()
        {
            return new SuccessDataResult<List<ServiceRequest>>(_serviceRequestDal.GetList(), "Tüm arıza talepleri listelendi.");
        }

        public IDataResult<ServiceRequest> GetById(int id)
        {
            return new SuccessDataResult<ServiceRequest>(_serviceRequestDal.Get(s => s.Id == id));
        }

        public IDataResult<List<ServiceRequest>> GetByStatus(string status)
        {
            return new SuccessDataResult<List<ServiceRequest>>(_serviceRequestDal.GetList(s => s.Status == status), $"'{status}' durumundaki talepler listelendi.");
        }

        public IResult Update(ServiceRequest serviceRequest)
        {
            _serviceRequestDal.Update(serviceRequest);
            return new SuccessResult("Arıza talebi güncellendi.");
        }
    }
}