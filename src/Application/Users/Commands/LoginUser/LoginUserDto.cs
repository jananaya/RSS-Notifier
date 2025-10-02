namespace Co.Edu.Unimagdalena.RSS.Application.Users.Commands.LoginUser
{
    public record LoginResultDto(Guid UserId, string Email, string AccessToken);
}
