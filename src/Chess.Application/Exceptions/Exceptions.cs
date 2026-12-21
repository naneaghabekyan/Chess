using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chess.Application.Exceptions
{


    public class PlayerNotFoundException : Exception
    {
        public PlayerNotFoundException(string message) : base(message)
        {

        }
    }

    public class IncorrectPasswordException : Exception
    {
        public IncorrectPasswordException(string message) : base(message)
        {

        }
    }

    public class IncorrectMatchIdException : Exception
    {
        public IncorrectMatchIdException(string message) : base(message)
        {

        }
    }



    public class InvalidNickOrPasException : Exception
    {
        public InvalidNickOrPasException(string message) : base(message)
        {

        }
    }

    public class NotUniqueNickException : Exception
    {
        public NotUniqueNickException(string message) : base(message) { }

    }

    public class LongNicknameException : Exception
    {
        public LongNicknameException(string message) : base(message) { }

    }

    public class ShortPasswordException : Exception
    {
        public ShortPasswordException(string message) : base(message) { }

    }

    public class IncorrectMatchTypeException : Exception
    {
        public IncorrectMatchTypeException(string message) : base(message) { }

    }

    public class InvalidMoveException : Exception
    {
        public InvalidMoveException(string message) : base(message) { }

    }

    public class InValidRefreshTokenException : Exception
    {
        public InValidRefreshTokenException(string message) : base(message) { }

    }

}
