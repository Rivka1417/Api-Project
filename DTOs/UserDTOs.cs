using System.ComponentModel.DataAnnotations;

namespace DTOs
{
    public record UserDTOResponse(int userId, string email, string firstName, string lastName);

    public record UserDtoRequest([EmailAddress]  string email, [Required] string firstName, [Required] string lastName, [Required] string password);

    public record UserDTOLogin([EmailAddress] string email, [Required] string password);

    public record UserDTOResponseLogin(int userId, string email, string firstName, string lastName,string password);


}
