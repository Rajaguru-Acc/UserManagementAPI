namespace UserManagementAPI.Data
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email)
            : base($"A user with email '{email}' already exists.") { }
    }
}
