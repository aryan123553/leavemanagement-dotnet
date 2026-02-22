public class AuthService : IAuthService
{
    private readonly IAuthRepository _repo;
    private readonly JwtHelper _jwt;

    public AuthService(IAuthRepository repo, JwtHelper jwt)
    {
        _repo = repo;
        _jwt = jwt;
    }

    // ✅ REGISTER
    public async Task<string> Register(RegisterModel model)
    {
        var existingUser = await _repo.GetUserByEmail(model.Email);

        if (existingUser != null)
        {
            return "User already exists";   // ❌ No Exception
        }

        var user = new User
        {
            Name = model.Name,
            Email = model.Email,
            PasswordHash = PasswordHasher.Hash(model.Password)
        };

        await _repo.Register(user);

        return "Registered Successfully";
    }

    // ✅ LOGIN
    public async Task<string?> Login(LoginModel model)
    {
        var user = await _repo.GetUserByEmail(model.Email);

        if (user == null)
        {
            return null;  // ❌ No Exception
        }

        var hashedPassword = PasswordHasher.Hash(model.Password);

        if (user.PasswordHash != hashedPassword)
        {
            return null;  // ❌ No Exception
        }

        return _jwt.GenerateToken(user);
    }
}
