using cnn_removals.application.Interface;
using cnn_removals.application.Models;
using cnn_removals.domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace cnn_removals.application.Services
{
    public class RegistrationService : IRegistrationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public RegistrationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<UserEntity> RegisterAsync(UserRequest request)
        {
            var userEntity = new UserEntity
            {
                City = request.City,
                CreatedAt = DateTime.UtcNow,
                FirstName = request.FirstName,
                LastName = request.LastName,
                MobileNumber = request.MobileNumber,
                Password = request.Password,
                Province = request.Province,
                Username = request.Username
            };

            await _unitOfWork.Users.AddAsync(userEntity);
            await _unitOfWork.SaveChangesAsync();

            return userEntity;
        }
    }
}
