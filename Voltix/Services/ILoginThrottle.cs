namespace Voltix.Services
{
    // 5 mouhawalat fashlane => 5 daqayiq intizar, la kell (scope + email + IP).
    // Byetsajjal hatta lal emails el gher mawjoudin, fa el jawab ma byeksheff chi.
    public interface ILoginThrottle
    {
        bool IsLockedOut(string scope, string? email, string? ip);
        void RegisterFailure(string scope, string? email, string? ip);
        void Reset(string scope, string? email, string? ip);
    }
}
