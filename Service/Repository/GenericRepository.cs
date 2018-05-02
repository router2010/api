using CommonTypes.Page;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
//using System.Data.Entity.Validation;

namespace Verisoft.Modules.Services.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        public Verisoft.EntityLibrary.StockTrackingEntities Context { get; set; }

        public GenericRepository(Verisoft.EntityLibrary.StockTrackingEntities stockTrackingEntities)
        {
            Context = stockTrackingEntities;
        }

        public virtual List<T> GetAll()
        {
            return new List<T>(Context.Set<T>());
        }

        public virtual List<T> FindAllBy(Expression<Func<T, bool>> predicate)
        {
            return Context.Set<T>().Where(predicate).ToList();
        }

        public IPagedList<T> GetForPaging(Expression<Func<T, bool>> predicate, Expression<Func<T, int>> sortCondition, int pageIndex = 0, int pageSize = Int32.MaxValue)
        {
            return new PagedList<T>(Context.Set<T>().Where(predicate).OrderByDescending(sortCondition), pageIndex, pageSize);
        }

        public virtual T FindFirstBy(Expression<Func<T, bool>> predicate)
        {
            return Context.Set<T>().FirstOrDefault(predicate);
        }

        public virtual T Find(int id)
        {
            return Context.Set<T>().Find(id);
        }

        public virtual void Add(T entity)
        {
            try
            {
                if (entity == null)
                    throw new ArgumentNullException("entity");

                Context.Set<T>().Add(entity);
                Context.Entry(entity).State = EntityState.Added;
            }
            catch (Exception dbEx)
            {
                throw new Exception("GenericRepository Add", dbEx);
            }
        }
        public virtual void Delete(T entity)
        {
            //try
            //{
            //    if (entity == null)
            //        throw new ArgumentNullException("entity");

            //    Context.Set<T>().Remove(entity);
            //    Context.Entry(entity).State = EntityState.Deleted;
            //}
            //catch (DbEntityValidationException dbEx)
            //{
            //    throw new Exception(dbEx.DbEntityValidationExceptionToString(), dbEx);
            //}
        }

        public virtual void Delete(IQueryable<T> entities)
        {
            //try
            //{
            //    if (!entities.Any())
            //        throw new ArgumentNullException("entities");

            //    foreach (T entity in entities.ToList())
            //        Context.Set<T>().Remove(entity);
            //}
            //catch (DbEntityValidationException dbEx)
            //{
            //    throw new Exception(dbEx.DbEntityValidationExceptionToString(), dbEx);
            //}
        }

        public virtual void Edit(T entity)
        {
            try
            {
                if (entity == null)
                    throw new ArgumentNullException("entity");

                Context.Entry(entity).State = EntityState.Modified;
            }
            
            catch (Exception dbEx)
            {
                throw new Exception("GenericRepository Edit", dbEx);
            }
        } 

        public void Refresh(T entity)
        {
            if (entity == null)
                throw new ArgumentNullException("entity");

            Context.Entry(entity).Reload();
        }
         
        public void Dispose()
        {
            if (Context != null)
                Context.Dispose();
        }
    }
}