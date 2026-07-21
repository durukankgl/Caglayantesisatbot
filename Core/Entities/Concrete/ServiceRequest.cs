using Core.Entities;
using System;

namespace Entities.Concrete
{
    public class ServiceRequest : IEntity
    {
        public int Id { get; set; }
        public string CustomerName { get; set; } // Müşteri Adı Soyadı
        public string CustomerPhone { get; set; } // Telefon Numarası
        public string Address { get; set; } // Adres Bilgisi
        public string Description { get; set; } // Arıza Açıklaması
        public string Status { get; set; } = "Bekliyor"; // Bekliyor, Tamamlandı, İptal Edildi
        public DateTime CreatedDate { get; set; } = DateTime.Now; // Talebin oluşturulma tarihi
    }
} 