using Infrastructure.DtoModels.DtoAuth;
using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using WebApiProject.Helpers;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using Infrastructure.ManagmentFiles;
using Infrastructure.DtoModels.DtoUser;
using Infrastructure.DtoModels.DtoPublic;
using Infrastructure.Helpers;
using System.IO;
using Infrastructure.SettingsClass;
using Infrastructure.DtoModels.DtoEmail;
using System;
using WebApiProject.Services.UsernameGeneratorService;
using Infrastructure.Services.IManagerServices;
using Infrastructure.DtoModels.DtoRegistry;
namespace WebApiProject.Services.ServicesAuth
{
  

    public class AuthServices : IAuthServices
    {
        private readonly UserManager<ModelUser> _userManager;
        private readonly IManagerFiles _managerFiles;
        private readonly IUsernameGenerator _usernameGenerator;
        private readonly IRegistryServices _registryServices;
        private readonly JWT _jwt;
        private readonly AppSettings _settings;
        private readonly ILogger<AuthServices> _logger;

        private const string EmailAlreadyRegistered = "Email is already register";
        private const string UserNameAlreadyRegistered = "UserName is already register";
        private const string InvalidCredentials = "Email or password is incorrect!";
        private const string UserNotActive = "The User Not Actived!";
        private const string EmailNotConfirmed = "The Email Is Not Confirmed!";
        private const string InvalidToken = "Invalid Token";
        private const string InactiveToken = "Inactive Token";
        private const string MessageRegistered = "مرحبا با اخي العزيز في عائلة منصة اثراء نتمنى لك تجربة ممتعة";
        private const string TitleRegistered = "انشاء حساب جديد";
        
        private const string TitleLogined = "تسجيل دخول ";
        private const string MessageLogined = "السلام عليكم لقد قدمتة بعمل تسجيل دخول جديد في الموقع , اذا لم تسجل دخول في الموقع خلل هذا التاريخ يجب التوصل مع الدعم الفني للموقع شكراء";

        public AuthServices(
            UserManager<ModelUser> userManager,
            IOptions<JWT> jwtOptions,
            IManagerFiles managerFiles,
            IOptions<AppSettings> appSettings,
            IUsernameGenerator usernameGenerator,
            IRegistryServices registryServices,
            ILogger<AuthServices> logger)

        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _managerFiles = managerFiles ?? throw new ArgumentNullException(nameof(managerFiles));
            _usernameGenerator = usernameGenerator ?? throw new ArgumentNullException(nameof(usernameGenerator));
            _registryServices = registryServices ?? throw new ArgumentNullException(nameof(registryServices));
            _jwt = jwtOptions?.Value ?? throw new ArgumentNullException(nameof(jwtOptions));
            _settings = appSettings?.Value ?? throw new ArgumentNullException(nameof(appSettings));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #region Public API

        public async Task<IResultProcessing<ResultDataCreateUser>> RegisterAsync(DtoCreateNewUser model, string path,bool isAdmin)
        {
            var result = new ResultProcessing<ResultDataCreateUser>();

            // 1. Validate and prepare username/email
            var checkMsg = await ValidateRegisterInputAsync(model);
            if (!string.IsNullOrEmpty(checkMsg))
            {
                result.Message = checkMsg;
                return result;
            }

            // 2. Create user object
            var user = BuildUserFromDto(model);

            // 3. If image provided validate and set fileName
            string? nameFile = null;
            if (model.Image != null)
            {
                nameFile = GenerateFileName(model.Image.FileName);
                user.UrlImage = nameFile;

                var imageValidation = await ValidateAndCheckImageAsync(model.Image);
                if (!string.IsNullOrEmpty(imageValidation))
                {
                    result.Message = imageValidation;
                    return result;
                }
            }

            // chache is admin

            if (isAdmin)
                user.EmailConfirmed = true;


            // 4. Create user with identity
            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                result.Message = string.Join(", ", createResult.Errors.Select(e => e.Description));
                return result;
            }

            // 5. Upload image if exists
            if (!string.IsNullOrEmpty(nameFile))
            {
                try
                {
                    await _managerFiles.UploadFile(nameFile, model.Image!, path);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "UploadFile failed for user {UserId}", user.Id);
                    // Optionally rollback user creation or mark image failed
                    result.Message = "Image upload failed.";
                    return result;
                }
            }

            // 6. Assign default role
            await _userManager.AddToRoleAsync(user, "User");

            // 7. Generate email confirmation token
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);

            result.Data = new ResultDataCreateUser
            {
                token = token,
                UserName = user.UserName,
                Email = user.Email,
                Id = user.Id
            };
           await _registryServices.ProcessingCreateNewRegistrUser(new CreateNewRegistryDto { UserId=user.Id,Title=TitleRegistered,Details=MessageRegistered});
            result.IsSccess = true;
            result.Message = string.Empty;
            return result;
        }

        public async Task<DtoAuthModel> CreateNewTokenAsync(DtoCreateNewToken model)
        {
            var authModel = new DtoAuthModel();

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user is null || !await _userManager.CheckPasswordAsync(user, model.Password))
            {
                authModel.Message = InvalidCredentials;
                return authModel;
            }

            if (!user.MyIsActive)
            {
                authModel.Message = UserNotActive;
                return authModel;
            }

            if (!user.EmailConfirmed)
            {
                authModel.Message = EmailNotConfirmed;
                return authModel;
            }
            await _registryServices.ProcessingCreateNewRegistrUser(new CreateNewRegistryDto { UserId = user.Id, Title = TitleLogined, Details = MessageLogined });


            return await BuildAuthModelForUserAsync(user);
        }

        public async Task<DtoAuthModel> RefreshTokenAsync(string refreshToken)
        {
            var authModel = new DtoAuthModel();

            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == refreshToken));
            if (user == null)
            {
                authModel.Message = InvalidToken;
                return authModel;
            }

            if (!user.MyIsActive)
            {
                authModel.Message = UserNotActive;
                return authModel;
            }

            var token = user.RefreshTokens.Single(t => t.Token == refreshToken);
            if (!token.IsActive)
            {
                authModel.Message = InactiveToken;
                return authModel;
            }

            // Revoke old, add new
            token.RevokedOn = DateTime.UtcNow;
            var newRefresh = GenerateRefreshToken();
            user.RefreshTokens.Add(newRefresh);
            await _userManager.UpdateAsync(user);

            // Build auth response
            var jwtSecurityToken = await CreateTokenAsync(user);
            var rolesList = await _userManager.GetRolesAsync(user);

            authModel.IsAuth = true;
            authModel.UserName = user.UserName;
            authModel.Email = user.Email;
            authModel.Message = "Sccess refresh token ";
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.ExpireOn = jwtSecurityToken.ValidTo;
            authModel.Roles = rolesList.ToList();
            authModel.RefreshToken = newRefresh.Token;
            authModel.RefreshTokenExpireOn = newRefresh.ExpiresOn;
            authModel.FirstName = user.FirstName;
            authModel.LastName = user.LastName;
            authModel.UrlImage = user.UrlImage;
            authModel.Id = user.Id;

            return authModel;
        }

        public async Task<bool> RevokeTokenAsync(string token)
        {
            var user = await _userManager.Users.SingleOrDefaultAsync(u => u.RefreshTokens.Any(t => t.Token == token));
            if (user == null) return false;

            var tok = user.RefreshTokens.Single(t => t.Token == token);
            if (!tok.IsActive) return false;

            tok.RevokedOn = DateTime.UtcNow;
            await _userManager.UpdateAsync(user);
            return true;
        }

        public async Task<DtoAuthModel> ProcessingLoginOrRegisterBYGoogleAsync(GoogleLoginModelDto model)
        {
            var result = new DtoAuthModel();

            var checkUser = await _userManager.FindByEmailAsync(model.Email);
            if (checkUser == null)
            {
                // register
                model.UserName = await _usernameGenerator.GenerateUniqueUserNameAsync(model.FirstName);
                var user = new ModelUser
                {
                    UserName = model.UserName,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    DateCreated = DateTime.UtcNow,
                    MyIsActive = true,
                    EmailConfirmed = true
                };

                var createResult = await _userManager.CreateAsync(user);
                if (!createResult.Succeeded)
                {
                    result.Message = string.Join(", ", createResult.Errors.Select(e => e.Description));
                    return result;
                }

                checkUser = user;
                await _userManager.AddToRoleAsync(user, "User");
                await _userManager.AddLoginAsync(user, new UserLoginInfo("Google", model.Subject, "Google"));
                result.Message = "Sccess registr ";
                await _registryServices.ProcessingCreateNewRegistrUser(new CreateNewRegistryDto { UserId = user.Id, Title = TitleRegistered, Details = MessageRegistered });


            }
            else
            {
                // login
                if (!checkUser.MyIsActive)
                {
                    result.Message = UserNotActive;
                    return result;
                }
                if (!checkUser.EmailConfirmed)
                {
                    result.Message = EmailNotConfirmed;
                    return result;
                }

                var logins = await _userManager.GetLoginsAsync(checkUser);
                if (!logins.Any(l => l.LoginProvider == "Google"))
                {
                    await _userManager.AddLoginAsync(checkUser, new UserLoginInfo("Google", model.Subject, "Google"));
                }

                result.Message = "Sccess Login ";
                await _registryServices.ProcessingCreateNewRegistrUser(new CreateNewRegistryDto { UserId = checkUser.Id, Title = TitleLogined, Details = MessageLogined });

            }

            // produce tokens & response
            return await BuildAuthModelForUserAsync(checkUser);
        }

        public async Task<string> ProcessingConfirmEmail(string userId, string token)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(token)) return "Invalid Token";

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return "User Is Not Found";

            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                return string.Join(", ", result.Errors.Select(e => e.Description));
            }

            return string.Empty;
        }

        #endregion

        #region Private helpers (small & testable)

        private async Task<string> ValidateRegisterInputAsync(DtoCreateNewUser model)
        {
            if (string.IsNullOrEmpty(model.UserName))
            {
               // check email uniqueness
                if (await _userManager.FindByEmailAsync(model.Email) is not null)
                {
                    return EmailAlreadyRegistered;
                }

                model.UserName = await _usernameGenerator.GenerateUniqueUserNameAsync(model.FirstName);
            }
            else
            {
                var check = await CheckEmailAndUserNameAlreadyRegisterAsync(model.Email, model.UserName);
                if (!string.IsNullOrEmpty(check)) return check;
            }

            return string.Empty;
        }

        private ModelUser BuildUserFromDto(DtoCreateNewUser model)
        {
            return new ModelUser
            {
                UserName = model.UserName,
                Email = model.Email,
                FirstName = model.FirstName,
                LastName = model.LastName,
                PhoneNumber = model.Phone,
                Details = model.Details,
                DateCreated = DateTime.UtcNow,
                MyIsActive = true,
                EmailConfirmed = false
            };
        }

        private string GenerateFileName(string originalName)
        {
            return $"{DateTime.UtcNow:yyyyMMddHHmmssff}_{Path.GetFileName(originalName)}";
        }

        private async Task<string> ValidateAndCheckImageAsync(IFormFile image)
        {
            if (!await _managerFiles.CheckFileIsImage(image))
                return "File is not a valid image.";

            if (!await _managerFiles.CheckFileMaxSizeMB(image, _settings.Sizes.SizeImage))
                return $"File size exceeds {_settings.Sizes.SizeImage}MB.";

            return string.Empty;
        }

        private async Task<JwtSecurityToken> CreateTokenAsync(ModelUser user)
        {
            // claims
            var userClaims = await _userManager.GetClaimsAsync(user);
            var claims = new List<Claim>
        {
            new Claim(ClaimTypes.Name, user.UserName!),
            new Claim(ClaimTypes.NameIdentifier, user.Id),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

            var roles = await _userManager.GetRolesAsync(user);
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));
            claims.AddRange(userClaims);

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_jwt.DurationInDays),
                signingCredentials: creds
            );

            return token;
        }

        private async Task<DtoAuthModel> BuildAuthModelForUserAsync(ModelUser user)
        {
            var authModel = new DtoAuthModel();

            var jwtSecurityToken = await CreateTokenAsync(user);
            var rolesList = await _userManager.GetRolesAsync(user);

            authModel.IsAuth = true;
            authModel.UserName = user.UserName;
            authModel.Email = user.Email;
            authModel.Message = "Sccess Login ";
            authModel.Token = new JwtSecurityTokenHandler().WriteToken(jwtSecurityToken);
            authModel.ExpireOn = jwtSecurityToken.ValidTo;
            authModel.Roles = rolesList.ToList();
            authModel.FirstName = user.FirstName;
            authModel.LastName = user.LastName;
            authModel.UrlImage = user.UrlImage;
            authModel.Id = user.Id;

            // refresh token logic
            var active = user.RefreshTokens.FirstOrDefault(t => t.IsActive);
            if (active != null)
            {
                authModel.RefreshToken = active.Token;
                authModel.RefreshTokenExpireOn = active.ExpiresOn;
            }
            else
            {
                var refreshToken = GenerateRefreshToken();
                authModel.RefreshToken = refreshToken.Token;
                authModel.RefreshTokenExpireOn = refreshToken.ExpiresOn;
                user.RefreshTokens.Add(refreshToken);
                await _userManager.UpdateAsync(user);
            }

            return authModel;
        }

        private async Task<string?> CheckEmailAndUserNameAlreadyRegisterAsync(string email, string userName)
        {
            if (await _userManager.FindByEmailAsync(email) is not null) return EmailAlreadyRegistered;
            if (await _userManager.FindByNameAsync(userName) is not null) return UserNameAlreadyRegistered;
            return string.Empty;
        }

        private RefreshToken GenerateRefreshToken()
        {
            var randomNumber = new byte[32];
            using var generator = RandomNumberGenerator.Create();
            generator.GetBytes(randomNumber);

            return new RefreshToken
            {
                Token = Convert.ToBase64String(randomNumber),
                DateCreatedOn = DateTime.UtcNow,
                ExpiresOn = DateTime.UtcNow.AddDays(_jwt.RefreshTokenDurationInDays),
            };
        }

        #endregion
    }


    public class ResultDataCreateUser
    {
        public string UserName { get; set; }
        public string Id { get; set; }
        public string Email { get; set; }
        public string token { get; set; }
    }

    }

