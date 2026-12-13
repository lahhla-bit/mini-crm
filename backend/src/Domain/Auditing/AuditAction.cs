namespace MiniCrm.Domain.Auditing;

public enum AuditAction
{
    LoginSucceeded,
    LoginFailed,
    Logout,
    ClientCreated,
    ClientUpdated,
    ClientDeleted,
    DocumentUploaded,
    DocumentDownloadRequested,
    DocumentDeleted,
}
