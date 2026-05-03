using System;

namespace NexusChat.Models;

public sealed class User
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Bio { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string AvatarColorStart { get; set; } = "#7B61FF";
    public string AvatarColorEnd { get; set; } = "#00D4FF";
    public bool IsOnline { get; set; }
    public DateTime LastSeen { get; set; } = DateTime.Now;
    public string Password { get; set; } = string.Empty;

    public string FullName => string.IsNullOrWhiteSpace(LastName) ? FirstName : $"{FirstName} {LastName}";

    public string Initials
    {
        get
        {
            var first = !string.IsNullOrWhiteSpace(FirstName) ? char.ToUpper(FirstName[0]).ToString() : string.Empty;
            var last = !string.IsNullOrWhiteSpace(LastName) ? char.ToUpper(LastName[0]).ToString() : string.Empty;
            var initials = first + last;
            return string.IsNullOrEmpty(initials) ? "?" : initials;
        }
    }
}
