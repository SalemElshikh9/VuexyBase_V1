using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Contracts.Application.Dashboard.Auth;
using VuexyBase.Application.Application.Contracts.Infrastructure.Email;
using VuexyBase.Application.Application.Contracts.Infrastructure.SMS.FourJawaly;
using VuexyBase.Application.Application.ViewModels.Auth;
using VuexyBase.Application.Application.ViewModels.User;
using VuexyBase.Application.Common.Extensions;
using VuexyBase.Application.Common.Helpers;
using VuexyBase.Application.Common.Results;
using VuexyBase.Application.Persistence;
using VuexyBase.Domain.Constants;
using VuexyBase.Domain.Entities.General;
using VuexyBase.Domain.Entities.Identities;
using VuexyBase.Domain.Enums.Identities;


namespace VuexyBase.Application.Application.Services.Dashboard.Auth
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly SignInManager<ApplicationDbUser> _signInManager;
        private readonly IConfiguration _configuration;
        private readonly UserManager<ApplicationDbUser> _userManager;
        private readonly IEmailService _emailService;
        private readonly IFourJawalyService _smsService;

        public AuthService(ApplicationDbContext db, SignInManager<ApplicationDbUser> signInManager,
            UserManager<ApplicationDbUser> userManager ,IConfiguration configuration, IEmailService emailService,
            IFourJawalyService smsService)
        {
            _db = db;
            _signInManager = signInManager;
            _configuration = configuration;
            _userManager = userManager;
            _emailService = emailService;
            _smsService = smsService;
        }

        public async Task<Result<string>> Login(LoginViewModel model)
        {
            var user = _db.Users
                          .FirstOrDefault(x => x.Email == model.email);

            if (user == null)
                return Result<string>.Fail("BadRequest");

            if (user.UserType != UserType.Admin)
                return Result<string>.Fail("RoleError");


            var result = await _signInManager.PasswordSignInAsync(user.UserName, model.password, true, lockoutOnFailure: false);


            if (!result.Succeeded)
                return Result<string>.Fail("PasswordIsNotCorrect");

            //var token = await GetToken(user.Id, user.UserType, user.UserName);
            var userInfo = await GetUserInfo(user.Id, null);

            return Result<string>.Success(user.Id.ToString().Encrypt(), "LoggedInSuccessfully");
        }

        public async Task<UserViewModel> GetUserInfo(string userId, string token)
        {
            var userInfoDto = await _db.Users
                                       .Where(x => x.Id == userId)
                                       .Select(u => new UserViewModel()
                                       {
                                           id = u.Id,
                                           name = u.User_Name,
                                           email = u.Email,
                                           phone = u.PhoneNumber,
                                           image = AppRoutes.DashboardUrl + u.ProfileImage,
                                           role = u.UserType.ToString(),
                                           token = token,
                                       }).FirstOrDefaultAsync();

            return userInfoDto;
        }



        public async Task<Result<bool>> ForgetPassword(string email)
        {
            email = email.Trim().ToLower();
            var user = await _db.Users
                                .FirstOrDefaultAsync(x => x.Email == email);
            if (user == null)
                return Result<bool>.Fail("UserNotFound");

            var otp = await GenerateCode();

            user.VerificationCode = otp.ToString();
            //user.IsCodeVerified = true;
            user.IsCodeVerified = false;

            var result = await _db.SaveChangesAsync() > 0;

            // Send Email Or SMS

            #region Send Email
            _emailService.SendEmail(new Application.DTOs.Email.EmailDto()
            {
                To = user.Email,
                Subject = "Forget Password Code",
                username = user.User_Name,
                Otp = otp,
                Template = Application.DTOs.Email.MailTemplates.ForgetPassword,
                Link = "",
            });
            #endregion
            return Result<bool>.Success(result, "CodeSentSuccessfully");
        }


        public async Task<Result<bool>> ResetPassword(string email , string newPassword)
        {
            var user = await _db.Users
                                .FirstOrDefaultAsync(x => x.Email == email);
            if (user == null)
                return Result<bool>.Fail("UserNotFound");

            if (user.IsCodeVerified)
            {
                var result = await UpdatePassword(user, newPassword);

                if (result.IsSuccess)
                {
                    user.IsCodeVerified = false;
                    await _db.SaveChangesAsync();

                    return Result<bool>.Success(true, "PasswordChangedSuccessfully");

                }
            }
           
            return Result<bool>.Fail("ErrorInSendActiveCode");
        }

        public async Task<Result<bool>> VerifyCode(string email, string code)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.Email == email);
            if (user == null)
                return Result<bool>.Fail("UserNotFound");

            if (string.IsNullOrWhiteSpace(user.VerificationCode))
                return Result<bool>.Fail("ErrorInSendActiveCode");

            if (!string.Equals(user.VerificationCode, code?.Trim(), StringComparison.Ordinal))
                return Result<bool>.Fail("ErrorInSendActiveCode");

            user.IsCodeVerified = true;
            await _db.SaveChangesAsync();

            return Result<bool>.Success(true, "CodeSentSuccessfully");
        }

        public async Task<string?> GetEmailByPhoneNumber(string phoneNumber)
        {
            var user = await _db.Users.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
            return user?.Email;
        }

        public async Task<Result<bool>> ForgetPasswordSms(string phoneNumber)
        {
            var user = await _db.Users
                                .FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
            if (user == null)
                return Result<bool>.Fail("UserNotFound");

            var otp = await GenerateCode();

            user.VerificationCode = otp.ToString();
            user.IsCodeVerified = false;

            var result = await _db.SaveChangesAsync() > 0;

            var smsText = $"Your password reset code is: {otp}";

            // Uncomment the line below When the service is ready
            //await _smsService.SendSMSAsync(new List<string> { phoneNumber }, smsText);

            return Result<bool>.Success(result, "CodeSentSuccessfully");
        }


        public async Task<(bool IsSuccess, string messageKey)> UpdatePassword(ApplicationDbUser user, string newPassword)
        {
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);

            if (!result.Succeeded)
                return (false, "ErrorChangingPassword");

            _db.Users.Update(user);
            await _db.SaveChangesAsync();
            return (true, "PasswordResetedSuccessfully");
        }

        public async Task<bool> Logout()
        {
            await _signInManager.SignOutAsync();

            return true;
        }


        public async Task<int> GenerateCode()
        {
            try
            {
                Setting GetInfoSms = await _db.Settings
                                              .FirstOrDefaultAsync();

                var code = 0;

                if (GetInfoSms != null)
                {
                    if (GetInfoSms.SenderName != "test")
                        code = NumberHelper.GenerateCode(4,false);
                }

                code = NumberHelper.GenerateCode(4, true);

                return code;
            }
            catch (Exception)
            {
                return 0;
            }
        }
    }
}
