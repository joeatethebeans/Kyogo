namespace Kyogo.Application.Authentication;

public enum RegisterResultState
{
    UsernameTaken,
    EmailInUse,
    PrivacyNoticeNotAccepted,
    Success
}