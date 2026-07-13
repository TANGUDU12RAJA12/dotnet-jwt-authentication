namespace AuthenticationExample.Model
{
     public class RefreshToken
        {
            public int Id { get; set; }

            public string Token { get; set; } = string.Empty;

            public DateTime Expires { get; set; }

            public DateTime Created { get; set; }

            public bool IsRevoked { get; set; }

        // New Properties

           public DateTime? RevokedAt { get; set; }

          public string? ReplacedByToken { get; set; }


           public int UserId { get; set; }

            public User User { get; set; } = null!;
        }
}
