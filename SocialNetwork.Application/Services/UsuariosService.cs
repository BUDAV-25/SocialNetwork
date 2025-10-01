using AutoMapper;
using SocialNetwork.Application.Contracts.Entities;
using SocialNetwork.Application.Contracts.identity;
using SocialNetwork.Application.Dtos.identity;
using SocialNetwork.Application.Dtos.identity.account;
using SocialNetwork.Application.Response;
using SocialNetwork.Identity.Response;

namespace SocialNetwork.Application.Services
{
    public class UsuariosService : IUsuariosService
    {
        private readonly IAccountService account_Service;
        private readonly IMapper _mapper;

        public UsuariosService(IAccountService accountService, IMapper mapper)
        {
            account_Service = accountService;
            _mapper = mapper;
        }

        public async Task<string> ConfirmEmailAsync(string userId, string token)
        {
            return await account_Service.ConfirmAccountAsync(userId, token);
        }

        public async Task<ForgotPasswordResponse> ForgotPasswordAsync(ForgotPasswordDto forgotPasswordDto, string origin)
        {
            ForgotPasswordRequest forgotPassword = _mapper.Map<ForgotPasswordRequest>(forgotPasswordDto);
            return await account_Service.ForgotPasswordAsync(forgotPassword, origin);
        }

        public async Task<AuthenticationResponse> LoginAsync(LoginDto loginDto)
        {
            AuthenticationRequest authentication = _mapper.Map<AuthenticationRequest>(loginDto);
            AuthenticationResponse response = await account_Service.AuthenticateAsync(authentication);
            return response;
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterDto registerDto, string origin)
        {
            RegisterRequest register = _mapper.Map<RegisterRequest>(registerDto);
            RegisterResponse response = await account_Service.RegisterBasicUserAsync(register, origin);
            return response;
        }

        public async Task<ResetPasswordResponse> ResetPasswordAsync(ResetPasswordDto resetPasswordDto)
        {
            ResetPasswordRequest passwordRequest = _mapper.Map<ResetPasswordRequest>(resetPasswordDto);
            return await account_Service.ResetPasswordAsync(passwordRequest);
        }

        public async Task SignOutAsync()
        {
            await account_Service.SignOutAsync();
        }

        public async Task UploadPhotoAsync(RegisterDto registerDto)
        {
            RegisterRequest registerRequest = _mapper.Map<RegisterRequest>(registerDto);
            await account_Service.UploadPhoto(registerRequest);
        }
    }
}
