using cnn_removals.domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace cnn_removals.application.Interface
{
    public interface IUnitOfWork
    {
        IRepository<UserEntity> Users { get; }
        IRepository<OrderEntity> Orders { get; }
        Task SaveChangesAsync();
    }
}
