using Data.Model;
using Repository.Interface;
using Service.Interface;
using Service.Model;
using System.Net.NetworkInformation;
using System.Net.Sockets;

namespace API.ZKTeco;

public class ZKTecoAttendanceSyncService : IZKTecoAttendanceSyncService
{
    private readonly ILogger<ZKTecoAttendanceSyncService> _logger;
    private readonly IHRMChamCongLichSuService _HRMChamCongLichSuService;
    private readonly IHRMMayChamCongRepository _HRMMayChamCongRepository;
    private readonly IHRMMayChamCongTienTrinhRepository _HRMMayChamCongTienTrinhRepository;

    private static readonly System.Collections.Concurrent.ConcurrentDictionary<long, SemaphoreSlim> _deviceLocks = new();

    public ZKTecoAttendanceSyncService(
        ILogger<ZKTecoAttendanceSyncService> logger,
        IHRMChamCongLichSuService HRMChamCongLichSuService,
        IHRMMayChamCongRepository HRMMayChamCongRepository,
        IHRMMayChamCongTienTrinhRepository HRMMayChamCongTienTrinhRepository)
    {
        _logger = logger;
        _HRMChamCongLichSuService = HRMChamCongLichSuService;
        _HRMMayChamCongRepository = HRMMayChamCongRepository;
        _HRMMayChamCongTienTrinhRepository = HRMMayChamCongTienTrinhRepository;
    }

    // Đồng bộ dữ liệu chấm công từ toàn bộ máy active về HRMChamCongLichSu
    // trong khoảng [dateBegin, dateEnd]. Trả về chuỗi tóm tắt cho mỗi máy.
    public virtual async Task<string> SyncAsync(
        DateTime dateBegin,
        DateTime dateEnd,
        long? companyId = null,
        string? companyName = null,
        Data.Model.BaseModel? auditModel = null,
        CancellationToken cancellationToken = default)
    {
        var notes = new List<string>();
        var backgroundServiceIp = GetLocalIPv4Address();

        var listMay = _HRMMayChamCongRepository
            .GetByCondition(o => o.Active == true
                && (!companyId.HasValue || o.CompanyID == companyId.Value)
                && (string.IsNullOrWhiteSpace(companyName)
                    || o.CompanyName == companyName))
            .ToList();

        foreach (var may in listMay)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            var ip = (may.Description ?? string.Empty).Trim();
            int.TryParse(may.Note, out var port);
            if (port <= 0)
                port = 4370;

            if (string.IsNullOrWhiteSpace(ip))
            {
                var missingIpProgress = new HRMMayChamCongTienTrinh
                {
                    Date = DateTime.Now,
                    DateBegin = dateBegin,
                    DateEnd = dateEnd,
                    Name = may.Name,
                    Display = may.Display,
                    CompanyID = may.CompanyID,
                    CompanyName = may.CompanyName,
                    CreateUserID = auditModel?.UpdateUserID,
                    UpdateUserID = auditModel?.UpdateUserID,
                    CreateUserCode = auditModel?.UpdateUserCode,
                    CreateUserName = auditModel?.UpdateUserName,
                    UpdateUserCode = auditModel?.UpdateUserCode,
                    UpdateUserName = auditModel?.UpdateUserName,
                    IPMay = ip,
                    Address = backgroundServiceIp,
                    Status = "Failed",
                    Description = "IP máy chấm công rỗng."
                };
                await _HRMMayChamCongTienTrinhRepository.AddAsync(missingIpProgress);
                notes.Add($"{may.Name ?? "(không tên)"}: IP rỗng, bỏ qua.");
                continue;
            }

            _logger.LogInformation(
                "Starting device sync. Device: {DeviceName}, Display: {Display}, DeviceIp: {DeviceIp}, Port: {Port}, HostIp: {HostIp}.",
                may.Name,
                may.Display,
                ip,
                port,
                backgroundServiceIp);

            var deviceLock = _deviceLocks.GetOrAdd(may.ID, _ => new SemaphoreSlim(1, 1));
            if (!await deviceLock.WaitAsync(0, cancellationToken))
            {
                _logger.LogWarning(
                    "Device sync skipped because it is locked. Device: {DeviceName}, DeviceIp: {DeviceIp}, Port: {Port}.",
                    may.Name,
                    ip,
                    port);
                notes.Add($"{may.Name ?? ip}: đang được đồng bộ bởi tiến trình khác, bỏ qua.");
                continue;
            }

            HRMMayChamCongTienTrinh? progress = null;
            try
            {
                progress = new HRMMayChamCongTienTrinh
                {
                    Date = DateTime.Now,
                    DateBegin = dateBegin,
                    DateEnd = dateEnd,
                    Name = may.Name,
                    Display = may.Display,
                    CompanyID = may.CompanyID,
                    CompanyName = may.CompanyName,
                    CreateUserID = auditModel?.UpdateUserID,
                    UpdateUserID = auditModel?.UpdateUserID,
                    CreateUserCode = auditModel?.UpdateUserCode,
                    CreateUserName = auditModel?.UpdateUserName,
                    UpdateUserCode = auditModel?.UpdateUserCode,
                    UpdateUserName = auditModel?.UpdateUserName,
                    IPMay = ip,
                    Address = backgroundServiceIp,
                    Status = "Running",
                    Description = $"Đang kết nối máy {ip}:{port}."
                };
                await _HRMMayChamCongTienTrinhRepository.AddAsync(progress);

                var readStartedAt = DateTime.Now;
                _logger.LogInformation(
                    "Reading device {DeviceName} {DeviceIp}:{Port}. Range: {DateBegin} - {DateEnd}.",
                    may.Name,
                    ip,
                    port,
                    dateBegin,
                    dateEnd);

                var logs = API.ZKTeco.ZKTecoReader.ReadAttendanceLogsByDate(
                    ip, port, 1, dateBegin, dateEnd, out var message);

                _logger.LogInformation(
                    "Device read finished. Device: {DeviceName}, DeviceIp: {DeviceIp}, LogCount: {LogCount}, Duration: {Duration}, Message: {Message}.",
                    may.Name,
                    ip,
                    logs.Count,
                    DateTime.Now - readStartedAt,
                    message);

                if (logs.Count == 0)
                {
                    progress.Status = "Success";
                    progress.Description = message;
                    notes.Add($"{may.Name ?? ip}: {message}");
                    continue;
                }

                var items = logs.Select(log => new HRMChamCongLichSu
                {
                    MembershipCode = log.EnrollNumber,
                    Date = log.Time,
                    Name = ip,
                    CompanyID = may.CompanyID,
                    CompanyName = may.CompanyName
                }).ToList();

                var sync = await _HRMChamCongLichSuService.SyncZKTecoLogsAsync(items);
                var successMessage = $"{message} insert={sync.Inserted}, update={sync.Updated}, skip={sync.Skipped}.";
                progress.Status = "Success";
                progress.Description = successMessage;
                notes.Add($"{may.Name ?? ip}: {successMessage}");
                _logger.LogInformation(
                    "Device sync completed. Device: {DeviceName}, DeviceIp: {DeviceIp}, Inserted: {Inserted}, Updated: {Updated}, Skipped: {Skipped}.",
                    may.Name,
                    ip,
                    sync.Inserted,
                    sync.Updated,
                    sync.Skipped);
            }
            catch (Exception ex)
            {
                var errorMessage = $"Lỗi đồng bộ máy {ip}:{port}: {ex.Message}";
                if (progress != null)
                {
                    progress.Status = "Failed";
                    progress.Description = errorMessage;
                }
                notes.Add($"{may.Name ?? ip}: {errorMessage}");
                _logger.LogError(
                    ex,
                    "Device sync failed. Device: {DeviceName}, DeviceIp: {DeviceIp}, Port: {Port}.",
                    may.Name,
                    ip,
                    port);
            }
            finally
            {
                if (progress != null && progress.ID > 0)
                {
                    progress.UpdateDate = DateTime.Now;
                    await _HRMMayChamCongTienTrinhRepository.UpdateAsync(progress);
                }
                deviceLock.Release();
            }
        }

        return string.Join(" | ", notes);
    }

    private static string? GetLocalIPv4Address()
    {
        try
        {
            return NetworkInterface.GetAllNetworkInterfaces()
                .Where(networkInterface => networkInterface.OperationalStatus == OperationalStatus.Up)
                .SelectMany(networkInterface => networkInterface.GetIPProperties().UnicastAddresses)
                .Where(address => address.Address.AddressFamily == AddressFamily.InterNetwork
                    && !System.Net.IPAddress.IsLoopback(address.Address))
                .Select(address => address.Address.ToString())
                .FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }
}
