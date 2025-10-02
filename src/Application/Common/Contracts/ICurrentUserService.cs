namespace Co.Edu.Unimagdalena.RSS.Application.Common.Contracts
{
    public interface ICurrentUserService
    {
        Guid? UserId { get; }
        string? Email { get; }
    }

}
