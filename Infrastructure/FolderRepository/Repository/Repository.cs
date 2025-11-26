using Infrastructure.Data;
using Infrastructure.FolderRepository.IRepository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.FolderRepository.Repository
{
    public class Repository<T> : IRepository<T> where T : class
    {
        public Repository(MyAppDBContext context)
        {
            _context = context;
        }


        public MyAppDBContext _context { get; }


        public T Add(T entity)
        {
            try
            {
                _context.Add(entity);

                return entity;
            }
            catch (Exception ex)
            {


                return entity;
            }
        }

        public bool Delete(object id)
        {
            try
            {

                var item = GetById(id);

                if (item != null)
                {
                    _context.Set<T>().Remove(item);

                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;

            }
        }


        public List<T> GetAll()
        {
            try
            {
                return _context.Set<T>().ToList();
            }
            catch (Exception ex)
            {
                {
                    return null;
                }

            }
        }


        public T GetById(object id)
        {
            try
            {
                return _context.Set<T>().Find(id);
            }
            catch (Exception ex)
            {

                return null;
            }
        }


        public bool Update(T entity)
        {
            try
            {
                _context.Set<T>().Update(entity);

                return true;
            }
            catch (Exception ex)
            {

                return false;

            }
        }





        public async Task<T> AddAsync(T entity)
        {
            try
            {
                _context.Add(entity);

                return entity;
            }
            catch (Exception ex)
            {


                return entity;
            }
        }

        public async Task<bool> DeleteAsync(object id)
        {
            try
            {

                var item = await GetByIdAsync(id);

                if (item != null)
                {
                    _context.Set<T>().Remove(item);

                    return true;
                }
                else
                {
                    return false;
                }


            }
            catch (Exception ex)
            {
                return false;

            }
        }


        public async Task<List<T>> GetAllAsync()
        {
            try
            {
                return _context.Set<T>().ToList();
            }
            catch (Exception ex)
            {
                {
                    return null;
                }

            }
        }


        public async Task<T?> GetByIdAsync(object id)
        {
            try
            {
                return await _context.Set<T>().FindAsync(id);
            }
            catch (Exception ex)
            {

                return null;
            }
        }


        public async Task<bool> UpdateAsync(T entity)
        {
            try
            {
                _context.Set<T>().Update(entity);

                return true;
            }
            catch (Exception ex)
            {

                return false;

            }
        }
        public async Task<T> GetRowDefault()
        {
            try
            {
                return await _context.Set<T>().FirstOrDefaultAsync();
            }
            catch (Exception ex) { return null; }
        }

        public async Task commandAsync()
        {
          await _context.SaveChangesAsync();
        }

    }
}
