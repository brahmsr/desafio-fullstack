namespace TemperaturaCidade.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; } = null!;
        public string PasswordHash { get; private set; } = null!;
        public DateTime CreatedAt { get; private set; }

        protected User() { } // EF Core

        public static User Create(string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("E-mail não pode ser vazio.", nameof(email));

            if (string.IsNullOrWhiteSpace(passwordHash))
                throw new ArgumentException("Hash de senha não pode ser vazio.", nameof(passwordHash));

            return new User
            {
                Id = Guid.NewGuid(),
                Email = email.ToLowerInvariant().Trim(),
                PasswordHash = passwordHash,
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
