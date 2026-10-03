using cnn_removals.application.Models;
using cnn_removals.domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Interface
{
    public interface IQuoteService
    {
        Task<OrderEntity> CreateOrderAsync(OrderRequest request);
    }
}
