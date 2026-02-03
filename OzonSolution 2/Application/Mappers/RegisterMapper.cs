using Mapster;
using Ozon.Dtos.Requests;
using Ozon.Models;
using System.Diagnostics.Eventing.Reader;
using Ozon.Dtos.Responses;

namespace Ozon.Mappers
{
    public class RegisterMapper : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<User, UserResponseDto>();
            config.NewConfig<UserResponseDto, User>();
            
            config.NewConfig<User, UserRequestsDto>();
            config.NewConfig<UserRequestsDto, User>();

      
        }
    }
}
