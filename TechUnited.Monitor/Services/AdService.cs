using System.DirectoryServices.AccountManagement;

namespace TechUnited.Monitor.Services;

public class AdService
{
    public List<UserDashboardModel> GetRegisteredUsers()
    {
        var users = new List<UserDashboardModel>();

        try
        {
            // Using your specific FQDN and Credentials for the TECHUNITED domain
            using (var context = new PrincipalContext(
                ContextType.Domain,
                "corp.TechUnited.net",
                "Administrator",
                "Se@ttle1603A"))
            {
                using (var searcher = new PrincipalSearcher(new UserPrincipal(context)))
                {
                    foreach (var result in searcher.FindAll())
                    {
                        // Ensure we only cast if the result is a UserPrincipal
                        if (result is UserPrincipal user)
                        {
                            users.Add(new UserDashboardModel
                            {
                                DisplayName = user.DisplayName ?? user.SamAccountName,
                                SamAccountName = user.SamAccountName, // Added this field
                                Email = user.EmailAddress,
                                IsLockedOut = user.IsAccountLockedOut(),
                                LastLogon = user.LastLogon
                            });
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log the error to debug if the Domain Controller is unreachable
            Console.WriteLine($"AD Connection Error: {ex.Message}");
        }

        return users;
    }
}

public class UserDashboardModel
{
    public string DisplayName { get; set; } = "";
    public string SamAccountName { get; set; } = ""; // Critical for domain tracking
    public string? Email { get; set; }
    public bool IsLockedOut { get; set; }
    public DateTime? LastLogon { get; set; }
}