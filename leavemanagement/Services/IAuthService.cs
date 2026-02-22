public interface IAuthService
{
    Task<string> Register(RegisterModel model);
    Task<string> Login(LoginModel model);
}
