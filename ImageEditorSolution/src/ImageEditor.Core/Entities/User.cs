namespace ImageEditor.Core.Entities
{
    public class User
    {
        public int Id { get; set; }
        // Виправляємо warnings, додаючи значення за замовчуванням
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}