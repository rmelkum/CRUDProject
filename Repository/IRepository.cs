using System;

namespace PersonInfoSystem.Repository;

interface ICRUD<T> where T : class
{
    void Add(T t);
    List<T> GetAll();
    T? GetById(int id);
    void Update(T t);
    void DeleteById(int id);
}