namespace Service.Model
{
    public class MembershipChangePasswordModel
    {
        public string? OldPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
        public string? IPAddress { get; set; }
    }
}
