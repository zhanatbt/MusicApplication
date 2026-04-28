using System;
using System.Collections.Generic;
using System.Data.Entity;          // ← EF6
using System.Linq;
using System.Linq.Expressions;
using MusicApp.Data.Context;

namespace MusicApp.Data.Repositories
{
    public class BaseRepository<T> : IRepository<T> where T : class
    {
        protected readonly MusicDbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(MusicDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public virtual T GetById(int id) => _dbSet.Find(id);

        public virtual IEnumerable<T> GetAll() => _dbSet.ToList();

        public virtual IEnumerable<T> Find(Expression<Func<T, bool>> predicate)
            => _dbSet.Where(predicate).ToList();

        public void Add(T entity) => _dbSet.Add(entity);
        public void Update(T entity) => _context.Entry(entity).State = EntityState.Modified;
        public void Delete(T entity) => _dbSet.Remove(entity);
        public void SaveChanges() => _context.SaveChanges();
    }
}