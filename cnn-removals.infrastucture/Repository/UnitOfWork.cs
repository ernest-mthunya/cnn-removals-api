using cnn_removals.application.Interface;
using cnn_removals.domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace cnn_removals.infrastucture.Repository
{
    public class UnitOfWork : IUnitOfWork, IDisposable
    {
        private readonly ApplicationDbContext _context;
        private IRepository<UserEntity> _users;
        private IRepository<OrderEntity> _orders;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
        }

        public IRepository<UserEntity> Users
        {
            get { return _users ??= new Repository<UserEntity>(_context); }
        }

        public IRepository<OrderEntity> Orders
        {
            get { return _orders ??= new Repository<OrderEntity>(_context); }
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context?.Dispose();
        }
    }
}
