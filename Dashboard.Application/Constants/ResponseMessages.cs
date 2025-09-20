namespace Dashboard.Application.Constants;

public static class ResponseMessages
{
    // Success Messages
    public static class Success
    {
        public const string CreatedSuccessfully = "Created successfully";
        public const string RetrievedSuccessfully = "Retrieved successfully";
        public const string UpdatedSuccessfully = "Updated successfully";
        public const string DeletedSuccessfully = "Deleted successfully";
        public const string SavedSuccessfully = "Saved successfully";
        public const string ProcessedSuccessfully = "Processed successfully";
        public const string OperationCompleted = "Operation completed successfully";
    }

    // Error Messages
    public static class Error
    {
        public const string NotFound = "Resource not found";
        public const string InvalidRequest = "Invalid request";
        public const string ValidationFailed = "Validation failed";
        public const string Unauthorized = "Unauthorized access";
        public const string Forbidden = "Access forbidden";
        public const string InternalServerError = "Internal server error occurred";
        public const string DatabaseError = "Database operation failed";
        public const string FileNotFound = "File not found";
        public const string InvalidStep = "Invalid step provided";
        public const string NoDataProvided = "No data provided";
        public const string OperationFailed = "Operation failed";
    }

    // Specific Entity Messages
    public static class Agreement
    {
        public const string CreatedSuccessfully = "Agreement created successfully";
        public const string RetrievedSuccessfully = "Agreement retrieved successfully";
        public const string NotFound = "Agreement not found";
        public const string InvalidStep = "Invalid step. Step must be between 1 and 7";
        public const string CreateError = "An error occurred while creating the agreement";
        public const string RetrieveError = "An error occurred while retrieving the agreement";
        public const string ListRetrievedSuccessfully = "Agreements retrieved successfully";
        public const string ListRetrieveError = "An error occurred while retrieving agreements";
    }

    public static class Attachment
    {
        public const string SavedSuccessfully = "Attachments saved successfully";
        public const string RetrievedSuccessfully = "Attachment retrieved successfully";
        public const string ListRetrievedSuccessfully = "Attachments retrieved successfully";
        public const string DownloadPreparedSuccessfully = "Attachment download data retrieved successfully";
        public const string NotFound = "Attachment not found";
        public const string FileNotFound = "Attachment file not found on disk";
        public const string NoAttachmentsProvided = "No attachments provided";
        public const string SaveError = "An error occurred while saving attachments";
        public const string RetrieveError = "An error occurred while retrieving the attachment";
        public const string ListRetrieveError = "An error occurred while retrieving attachments";
        public const string DownloadError = "An error occurred while preparing attachment for download";
    }

    public static class Lookup
    {
        public const string RetrievedSuccessfully = "Lookups retrieved successfully";
        public const string NotFound = "Lookup not found";
        public const string RetrieveError = "An error occurred while retrieving lookups";
    }

    public static class User
    {
        public const string AuthenticatedSuccessfully = "User authenticated successfully";
        public const string RegisteredSuccessfully = "User registered successfully";
        public const string EmailConfirmedSuccessfully = "Email confirmed successfully";
        public const string PasswordResetSuccessfully = "Password reset successfully";
        public const string PasswordResetEmailSent = "Password reset email sent successfully";
        public const string NotFound = "User not found";
        public const string InvalidCredentials = "Invalid credentials";
        public const string EmailAlreadyExists = "Email already exists";
        public const string UsernameAlreadyExists = "Username already exists";
        public const string InvalidToken = "Invalid or expired token";
        public const string AuthenticationError = "An error occurred during authentication";
        public const string RegistrationError = "An error occurred during registration";
        public const string EmailConfirmationError = "An error occurred during email confirmation";
        public const string PasswordResetError = "An error occurred during password reset";
    }

    // Generic Messages
    public static class Generic
    {
        public const string Success = "Operation completed successfully";
        public const string Error = "An error occurred while processing the request";
        public const string ValidationError = "Validation failed";
        public const string NotFound = "Resource not found";
        public const string Unauthorized = "Unauthorized access";
        public const string Forbidden = "Access forbidden";
        public const string BadRequest = "Bad request";
        public const string InternalError = "Internal server error";
    }
}
