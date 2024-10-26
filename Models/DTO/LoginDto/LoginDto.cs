namespace FRONTEND_QuickAppHero.Models.DTO;

public record LoginDto(string Mail, string Mdp);

// public class LoginDto
// {
//     public LoginDto(string mail, string mdp)
//     {
//         Mail = mail;
//         Mdp = mdp;
//     }
//     public string Mail { get; init; }
//     public string Mdp { get; init; }
// }

// var persoA = new LoginDto("Liri","123")
// persoA.Mail = "DONI" Interdit => init