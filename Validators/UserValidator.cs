using UserManagementAPI.Models;

namespace UserManagementAPI.Validators
{
    public static class UserValidator
    {
        public static bool IsValid(User user)
        {
            return !string.IsNullOrWhiteSpace(user.Name)
                && !string.IsNullOrWhiteSpace(user.Email)
                && user.Email.Contains("@");
        }
    }
}