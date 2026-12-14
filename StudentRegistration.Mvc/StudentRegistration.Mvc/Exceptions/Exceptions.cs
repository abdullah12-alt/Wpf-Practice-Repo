namespace StudentRegistration.Mvc.Exceptions
{
    public class NotFoundException (string message) : Exception(message) { }
    public class ConflictException : Exception
    {
        public string FieldName { get; }
        public ConflictException(string fieldName, string message) : base(message)
        {
            FieldName = fieldName;
        }
    }
}