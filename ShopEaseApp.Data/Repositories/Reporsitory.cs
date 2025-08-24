using Microsoft.EntityFrameworkCore;
using ShopEaseApp.Data.Context;
using ShopEaseApp.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Data.Repositories
{
    public class Reporsitory<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly ShopEaseAppDbContext _context;
        private readonly DbSet<TEntity> _dbSet;
        public Reporsitory(ShopEaseAppDbContext context)
        {
            _dbSet=context.Set<TEntity>();
            _context = context;
        }
        public void Add(TEntity entity)
        {
            entity.CreatedAt=DateTime.Now;
            _dbSet.Add(entity);
        }

        public bool Any(Expression<Func<TEntity, bool>> predicate)
        {
           return _dbSet.Any(predicate);
        }

        public void Delete(TEntity entity)
        {
            entity.IsDeleted = true;
            entity.ModifiedDate=DateTime.Now;
            _dbSet.Update(entity);
        }

        public void Delete(int id)
        {
            var entity= _dbSet.Find(id);
            Delete(entity);
        }

        public TEntity Get(Expression<Func<TEntity, bool>> predicate)//tek bir nesne dönecek ,ilk eşleşeni getirecek
        {
            return _dbSet.FirstOrDefault(predicate);
        }

        public IQueryable<TEntity> GetAll(Expression<Func<TEntity, bool>> predicate = null)
        {
            return predicate is null ? _dbSet: _dbSet.Where(predicate);
        }

        public TEntity GetById(int id)
        {
             
            return _dbSet.Find(id);
        }

        public void Update(TEntity entity)
        {
            entity.ModifiedDate = DateTime.Now;
            _dbSet.Update(entity);
        }
    }
}
