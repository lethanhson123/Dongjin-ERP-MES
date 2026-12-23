namespace API.ZKTeco;

public interface IZKTecoAttendanceSyncService
{
    Task<string> SyncAsync(
        DateTime dateBegin,
        DateTime dateEnd,
        long? companyId = null,
        string? companyName = null,
        Data.Model.BaseModel? auditModel = null,
        CancellationToken cancellationToken = default);
}
