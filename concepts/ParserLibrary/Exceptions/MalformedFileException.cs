using ParserLibrary.Enums;

namespace ParserLibrary.Exceptions
{
    public class MalformedFileException : Exception
    {
        public FileErrorType Type;
        public MalformedFileException() : base() { }
        public MalformedFileException(string message) : base(message) { }
        public MalformedFileException(FileErrorType errorType) { Type = errorType; }
    }
}
