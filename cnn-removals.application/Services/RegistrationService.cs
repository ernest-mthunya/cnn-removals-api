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
        private readonly IPasswordHasher _passwordHasher;

        public RegistrationService(IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
        {
            _unitOfWork = unitOfWork;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserEntity> RegisterAsync(UserRequest request)
        {
            // Check if username already exists
            var users = await _unitOfWork.Users.GetAllAsync();
            if (users.Any(u => u.Username == request.Username))
                throw new InvalidOperationException("Username already exists");

            var userEntity = new UserEntity
            {
                City = request.City ?? "Cape Town",
                CreatedAt = DateTime.UtcNow,
                FirstName = request.FirstName,
                LastName = request.LastName,
                MobileNumber = request.MobileNumber,
                Password = _passwordHasher.Hash(request.Password),
                Province = request.Province ?? "Western Cape",
                Username = request.Username
            };

            await _unitOfWork.Users.AddAsync(userEntity);
            await _unitOfWork.SaveChangesAsync();

            return userEntity;
        }
    }
}
