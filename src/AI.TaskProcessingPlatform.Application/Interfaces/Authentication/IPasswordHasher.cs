namespace AI.TaskProcessingPlatform.Application.Interfaces.Authentication;

public interface IPasswordHasher
{
    string HashPassword(string password);

    bool VerifyPassword(string hashedPassword, string providedPassword);
}
