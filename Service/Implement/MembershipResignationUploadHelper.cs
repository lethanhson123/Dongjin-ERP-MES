using Data.Model;

namespace Service.Implement
{
    public static class MembershipResignationUploadHelper
    {
        public static string? TrimText(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }

    }
}
