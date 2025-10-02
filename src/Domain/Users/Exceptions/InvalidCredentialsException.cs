namespace Co.Edu.Unimagdalena.RSS.Domain.Users.Exceptions
{
    public class InvalidCredentialsException : Exception
    {
        public InvalidCredentialsException()
            : base("Invalid email or password.") { }
    }
}
