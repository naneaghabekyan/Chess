using System.Net;

namespace Chess.Application.Exceptions
{
    public abstract class AppException : Exception
    {
        public int StatusCode { get; }
        public string Title { get; }

        protected AppException(string message, HttpStatusCode code, string title) : base(message)
        {
            StatusCode = (int)code;
            Title = title;
        }
    }
    public class PlayerNotFoundException : AppException
    {
        public PlayerNotFoundException(string message) : base(message, HttpStatusCode.NotFound, ExceptionTitles.PlayerNotFound) { }
    }

    public class IncorrectPasswordException : AppException
    {
        public IncorrectPasswordException(string message) : base(message, HttpStatusCode.Unauthorized, ExceptionTitles.IncorrectPassword) { }

    }

    public class IncorrectMatchIdException : AppException
    {
        public IncorrectMatchIdException(string message) : base(message, HttpStatusCode.BadRequest, ExceptionTitles.IncorrectMatchId) { }
        
    }

    public class NotUniqueNickException : AppException
    {
        public NotUniqueNickException(string message) : base(message, HttpStatusCode.Conflict, ExceptionTitles.NicknameExists) { }

    }

    public class IncorrectMatchTypeException : AppException
    {
        public IncorrectMatchTypeException(string message) : base(message, HttpStatusCode.BadRequest, ExceptionTitles.IncorrectMatchType) { }

    }

    public class InvalidMoveException : AppException
    {
        public InvalidMoveException(string message) : base(message, HttpStatusCode.BadRequest, ExceptionTitles.InvalidMove) { }

    }

    public class InValidRefreshTokenException : AppException
    {
        public InValidRefreshTokenException(string message) : base(message, HttpStatusCode.Unauthorized, ExceptionTitles.InvalidRefreshToken) { }

    }

}
