using parser.Enums;

namespace parser.Exceptions
{
    internal class MalformedFileException : Exception
    {
        public FileErrorType Type;
        public MalformedFileException() : base() { }
        public MalformedFileException(string message) : base(message) { }
        public MalformedFileException(FileErrorType errorType) { Type = errorType; }
    }
}
