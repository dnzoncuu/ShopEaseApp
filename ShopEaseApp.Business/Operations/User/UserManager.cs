using Microsoft.EntityFrameworkCore;
using ShopEaseApp.Business.DataProtection;
using ShopEaseApp.Business.Operations.User.Dtos;
using ShopEaseApp.Business.Types;
using ShopEaseApp.Data.Entities;
using ShopEaseApp.Data.Enums;
using ShopEaseApp.Data.Repositories;
using ShopEaseApp.Data.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Business.Operations.User
{
    public class UserManager : IUserService
    {
        private readonly IRepository<UserEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IDataProtection _proteciton;
        public UserManager(IRepository<UserEntity> repository,IUnitOfWork unitOfWork, IDataProtection proteciton)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
            _proteciton = proteciton;
        }

        public async Task<ServiceMessage> AdjustUserType(int userId, UserType changeBy)
        {
            var user= _repository.GetById(userId);
            if (user == null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Kullanıcı bulunamadı"
                };
            }
            user.UserType=changeBy;
            _repository.Update(user);
             await _unitOfWork.SaveChangesAsync();
    
            return new ServiceMessage
            {
                IsSuccess = true,
                Message = "Kullanıcı rolü başarıyla güncellendi"
            };
        }

        public async Task<ServiceMessage> DeleteUser(int userId)
        {
            var user = _repository.GetById(userId);
            if (user == null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Kullanıcı Bulunamadı"
                };
            }
             _repository.Delete(user);
          
             await _unitOfWork.SaveChangesAsync();
            
            return new ServiceMessage
            {
                IsSuccess = true,
                Message = "Kullanıcı başarılı şekilde silindi"
            };
        }

        public async Task<List<UserInfoDto>> GetAllUser()
        {
            var users= await _repository.GetAll()
                .Select(x=> new UserInfoDto
                {
                    Id = x.Id,
                    email = x.Email,
                    firstName = x.FirstName,
                    lastName = x.LastName,
                    userType = x.UserType,
                }).ToListAsync();
            
            return users;
        }

        public async Task<UserDto> GetUserInfo(int userId)
        {
            var user = await _repository.GetAll(x => x.Id == userId)
                .Select(x => new UserDto
                {
                    email = x.Email,
                    firstName = x.FirstName,
                    lastName = x.LastName,
                    userType = x.UserType,
                }).FirstOrDefaultAsync();

            return user;
        }

        public ServiceMessage<UserInfoDto> LoginUser(UserLoginDto dto)
        {
            var userntity = _repository.Get(x => x.Email.ToLower() == dto.Email.ToLower());
            if(userntity is null)
            {
                return new ServiceMessage<UserInfoDto>
                {
                    IsSuccess = false,
                    Message="Kullanıcı bulunamadı"
                };
            }
            var unProtect = _proteciton.UnProtect(userntity.Password);
            if (unProtect == dto.Password)
            {
                return new ServiceMessage<UserInfoDto>
                {
                    IsSuccess = true,
                    Data = new UserInfoDto
                    {
                        Id = userntity.Id,
                        firstName = userntity.FirstName,
                        lastName = userntity.LastName,
                        email = userntity.Email,
                        userType = userntity.UserType
                    }
                };
            }
            else
            {
                return new ServiceMessage<UserInfoDto>
                {
                    IsSuccess = false,
                    Message = "Kullanıcı dı veya şifre hatalı"
                };
            }

        }

        public async Task<ServiceMessage> UpdatePassword(int userId, string oldPassword, string newPassword)
        {
            if (string.IsNullOrEmpty(oldPassword) || string.IsNullOrEmpty(newPassword))
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Eski veya yeni parola boş olamaz"
                };
            }

            var user = _repository.GetById(userId);
            if (user == null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Kullanıcı bulunamadı"
                };
            }

            var decryptedPassword = _proteciton.UnProtect(user.Password);

            if (decryptedPassword != oldPassword)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Eski parola hatalı"
                };
            }

            if (oldPassword == newPassword)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Yeni parola, eski paroladan farklı olmalıdır"
                };
            }

            user.Password = _proteciton.Protect(newPassword);
            _repository.Update(user);
            await _unitOfWork.SaveChangesAsync();

            return new ServiceMessage
            {
                IsSuccess = true,
                Message = "Parola başarılı şekilde güncellendi"
            };
        }


        public async Task<ServiceMessage> UpdateUser(int userId, UserUpdateDto dto)
        {
            var emailExists = _repository.Any(x => x.Email == dto.Email && x.Id != userId);
            if (emailExists)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Bu e-posta adresi başka bir kullanıcı tarafından kullanılıyor"
                };
            }
            var user= _repository.GetById(userId);
            if (user == null)
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Kullanıcı bulunamadı"
                };
            }

            user.Email = dto.Email;
            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.PhoneNumber = dto.PhoneNumber;
            _repository.Update(user);

             await _unitOfWork.SaveChangesAsync();
            return new ServiceMessage
            {
                IsSuccess = true,
                Message="Kullanıcı bilgileri başarıyla güncellendi"
            };

        }

        public async Task<ServiceMessage> UserAdd(UserAddDto dto)
        {
           var hasMail=_repository.GetAll(x=>x.Email.ToLower() == dto.Email.ToLower());
            if (hasMail.Any())
            {
                return new ServiceMessage
                {
                    IsSuccess = false,
                    Message = "Bu mail adresi zaten kayıtlı"
                };
            }
            var userEntity = new UserEntity
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                Password =_proteciton.Protect(dto.Password)
            };

            _repository.Add(userEntity);
            await _unitOfWork.SaveChangesAsync();
            
            return new ServiceMessage
            {
                IsSuccess = true,
                Message = "Kayıt işlemi Başarıyla Gerçekleşti"
            };
        }
    }
}
