using Application.DTOs.Users.Requests;
using Application.DTOs.Users.Responses;
using AutoMapper;
using Domain.Entities;

namespace Application.Mappings;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<CreateUserRequest, TbUser>();
        CreateMap<TbUser, UserResponseDTO>();
    }
}
