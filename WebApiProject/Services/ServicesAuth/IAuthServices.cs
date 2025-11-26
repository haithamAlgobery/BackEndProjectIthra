using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.DtoModels.DtoUser;

namespace WebApiProject.Services.ServicesAuth
{
    public interface IAuthServices
    {
        public Task<IResultProcessing<ResultDataCreateUser>> RegisterAsync(DtoCreateNewUser model, string Path,bool isAdmin);
        public Task<DtoAuthModel> CreateNewTokenAsync(DtoCreateNewToken model);

        public Task<DtoAuthModel > RefreshTokenAsync(string refreshToken);
    
        public  Task<bool> RevokeTokenAsync(string Token);

        Task<string> ProcessingConfirmEmail(string useriId, string token);
        Task<DtoAuthModel> ProcessingLoginOrRegisterBYGoogleAsync(GoogleLoginModelDto model);
    }
}
