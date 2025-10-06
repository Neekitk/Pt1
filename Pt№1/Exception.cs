using System;

namespace Exceptions
{
    public class InvalidCardActionException : Exception
    {
        public InvalidCardActionException(string message) : base(message) { }
    }
}