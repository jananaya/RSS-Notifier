using MediatR;
using Co.Edu.Unimagdalena.RSS.Application.Users.Contracts;
using Co.Edu.Unimagdalena.RSS.Domain.Users.Exceptions;

namespace Co.Edu.Unimagdalena.RSS.Application.Users.Commands.LoginUser
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommand, LoginResultDto>
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly ITokenProvider _tokenProvider;

        public LoginUserCommandHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            ITokenProvider tokenProvider)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _tokenProvider = tokenProvider;
        }

        public async Task<LoginResultDto> Handle(LoginUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email, cancellationToken);
            if (user == null || !_passwordHasher.VerifyHash(request.Password, user.PasswordHash))
            {
                throw new InvalidCredentialsException();
            }

            var token = _tokenProvider.IssueToken(user);

            return new LoginResultDto(user.UserId, user.Email, token);
        }
    }
}
