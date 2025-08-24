using ShopEaseApp.Business.Operations.User.Dtos;
using ShopEaseApp.Business.Types;
using ShopEaseApp.Data.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEaseApp.Business.Operations.User
{
    public interface IUserService
    {
        Task<ServiceMessage> UserAdd(UserAddDto dto);
        ServiceMessage<UserInfoDto> LoginUser(UserLoginDto dto);
        Task<List<UserInfoDto>> GetAllUser();
        Task<UserDto> GetUserInfo(int userId);
        Task<ServiceMessage> DeleteUser(int userId);
        Task<ServiceMessage> AdjustUserType(int userId, UserType changeBy);
        Task<ServiceMessage> UpdateUser(int userId, UserUpdateDto dto);
        Task<ServiceMessage> UpdatePassword(int userId, string oldPassword, string newPassword);
    }
}
