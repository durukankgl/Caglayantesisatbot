using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using Core.Entities;

namespace Core.DataAccess
{
    // T: class -> Referans tip olmalı
    // IEntity -> T ya IEntity olmalı ya da IEntity'den türeyen bir sınıf olmalı
    // new() -> new'lenebilir bir sınıf olmalı (arayüz olamaz)
    public interface IEntityRepository<T> where T : class, IEntity, new()
    {
        // Tek bir veriyi çekmek için (Örn: Id'ye göre arama)
        T Get(Expression<Func<T, bool>> filter);

        // Tüm verileri veya filtreye uyanları listelemek için
        List<T> GetList(Expression<Func<T, bool>>? filter = null);

        // Ekleme, güncelleme ve silme şablonları
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
    }
}