public interface IAuthRepository
{
    Task<User> GetUserByEmail(string email);
    Task Register(User user);
    Task<User?> GetUserByIdAsync(int userId); // ✅ naya add kiya
}
