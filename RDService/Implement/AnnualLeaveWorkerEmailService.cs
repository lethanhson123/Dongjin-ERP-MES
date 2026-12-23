using Microsoft.Extensions.Configuration;
using System.Net;

namespace RDService.Implement;

public class AnnualLeaveWorkerEmailService : IAnnualLeaveWorkerEmailService
{
    private readonly IConfiguration _configuration;
    private readonly IEmailService _emailService;

    public AnnualLeaveWorkerEmailService(IConfiguration configuration, IEmailService emailService)
    {
        _configuration = configuration;
        _emailService = emailService;
    }

    public Task SendApprovalRequestEmailAsync(string toEmail, string toName, string requestCode,
        string title, string requesterName, int approvalRequestId, string language = "vn")
    {
        var template = language?.Trim().ToLowerInvariant() switch
        {
            "en" => English,
            "kr" or "ko" => Korean,
            _ => Vietnamese
        };
        var externalLinks = BuildLinks("AppSettings:RadUrl", approvalRequestId, template.ExternalAccess,
            template.ViewDetail, template.ViewList, template.LinkNote, "#0d6efd");
        var internalLinks = BuildLinks("AppSettings:RadUrlInternal", approvalRequestId, template.InternalAccess,
            template.ViewDetailInternal, template.ViewListInternal, template.LinkNote, "#20c997");

        if (externalLinks.Length == 0 && internalLinks.Length == 0)
            throw new InvalidOperationException("Chưa cấu hình URL RAD để mở phiếu từ email.");

        var content = $"""
                <html><body style="font-family:'Segoe UI',Arial,sans-serif">
                  <div style="max-width:600px;margin:0 auto;padding:20px">
                    <div style="background:#0d6efd;color:white;padding:20px;text-align:center;border-radius:8px 8px 0 0">
                      <h2>{template.Header}</h2>
                    </div>
                    <div style="padding:20px;background:#f9f9f9">
                      <p>{template.Greeting} <strong>{WebUtility.HtmlEncode(toName)}</strong>,</p>
                      <p>{template.Body}</p>
                      <div style="margin:15px 0;padding:10px;background:white;border-radius:5px">
                        <div><strong>{template.RequestCode}:</strong> {WebUtility.HtmlEncode(requestCode)}</div>
                        <div><strong>{template.Title}:</strong> {WebUtility.HtmlEncode(title)}</div>
                        <div><strong>{template.Requester}:</strong> {WebUtility.HtmlEncode(requesterName)}</div>
                        <div><strong>{template.Time}:</strong> {DateTime.Now:dd/MM/yyyy HH:mm}</div>
                      </div>
                      {internalLinks}
                      {externalLinks}
                    </div>
                    <div style="text-align:center;padding:15px;font-size:12px;color:#666;background:#f0f0f0">
                      {template.Footer}
                    </div>
                  </div>
                </body></html>
                """;

        return _emailService.SendAsync(toEmail, template.Subject, content);
    }

    private string BuildLinks(string configurationKey, int approvalRequestId, string heading,
        string detailLabel, string listLabel, string linkNote, string color)
    {
        var baseUrl = _configuration[configurationKey]?.Trim().TrimEnd('/');
        if (string.IsNullOrEmpty(baseUrl)) return string.Empty;
        if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out var uri) || uri.Scheme is not ("http" or "https"))
            throw new InvalidOperationException($"URL trong {configurationKey} không hợp lệ.");

        var detailUrl = WebUtility.HtmlEncode($"{baseUrl}/AnnualLeaveWorker/Detail/{approvalRequestId}");
        var listUrl = WebUtility.HtmlEncode($"{baseUrl}/AnnualLeaveWorker/Index");
        return $"""
            <div style="text-align:center;margin-bottom:10px">
              <p style="color:{color}"><strong>{heading}</strong></p>
              <a href="{detailUrl}" style="display:inline-block;background:{color};color:white;padding:12px 24px;text-decoration:none;border-radius:5px">{detailLabel}</a>
              <a href="{listUrl}" style="display:inline-block;background:#6c757d;color:white;padding:12px 24px;text-decoration:none;border-radius:5px">{listLabel}</a>
              <p style="font-size:12px;color:#888"><i>{linkNote}: {detailUrl}</i></p>
            </div>
            """;
    }

    private sealed record EmailTemplate(string Subject, string Header, string Greeting, string Body,
        string RequestCode, string Title, string Requester, string Time, string InternalAccess, string ExternalAccess,
        string ViewDetail, string ViewDetailInternal, string ViewList, string ViewListInternal, string Footer, string LinkNote);

    private static readonly EmailTemplate Vietnamese = new(
        "[PHÊ DUYỆT] Yêu cầu mới", "YÊU CẦU PHÊ DUYỆT MỚI", "Kính gửi", "Bạn có một yêu cầu phê duyệt mới cần xử lý:",
        "Mã yêu cầu", "Tiêu đề", "Người tạo", "Thời gian", "Truy cập nội bộ", "Truy cập bên ngoài",
        "Xem chi tiết", "Xem chi tiết (Nội bộ)", "Xem danh sách", "Xem danh sách (Nội bộ)",
        "Đây là email tự động từ hệ thống phê duyệt. Vui lòng không phản hồi lại email này.",
        "Nếu nút không hoạt động, vui lòng sao chép link sau vào trình duyệt");

    private static readonly EmailTemplate English = new(
        "[APPROVAL] New request", "NEW APPROVAL REQUEST", "Dear", "You have a new approval request to process:",
        "Request Code", "Title", "Requester", "Time", "Internal Access", "External Access",
        "View Details", "View Details (Internal)", "View List", "View List (Internal)",
        "This is an automated email from the approval system. Please do not reply to this email.",
        "If the button doesn't work, please copy the link below into your browser");

    private static readonly EmailTemplate Korean = new(
        "[승인] 새 요청", "새 승인 요청", "존경하는", "처리해야 할 새 승인 요청이 있습니다:",
        "요청 코드", "제목", "요청자", "시간", "내부 접근", "외부 접근",
        "자세히 보기", "자세히 보기 (내부)", "목록 보기", "목록 보기 (내부)",
        "이것은 승인 시스템에서 자동으로 발송된 이메일입니다. 이 이메일에 회신하지 마십시오.",
        "버튼이 작동하지 않으면 아래 링크를 브라우저에 복사하세요");
}
