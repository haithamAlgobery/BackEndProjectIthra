namespace WebApiProject.Services.UsernameGeneratorService
{
    public interface IUsernameGenerator
    {
        public Task<string> GenerateUniqueUserNameAsync(string firstName);
    }
}
