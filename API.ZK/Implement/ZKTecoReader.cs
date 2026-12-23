using API.ZkemKeeper.Model;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using zkemkeeper;

namespace API.ZKTeco
{
    public static class ZKTecoReader
    {
        public static List<ZKTecoLog> ReadLogs(string ip, int port, int machineNumber, DateTime dateBegin, DateTime dateEnd, out string message)
        {
            var result = new List<ZKTecoLog>();
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(ip))
            {
                message = "IP rỗng.";
                return result;
            }

            CZKEM axCZKEM = null;
            bool connected = false;
            try
            {
                axCZKEM = new CZKEM();
                connected = axCZKEM.Connect_Net(ip, port);
                if (!connected)
                {
                    message = $"Không kết nối được máy {ip}:{port}.";
                    return result;
                }

                if (!axCZKEM.ReadGeneralLogData(machineNumber))
                {
                    message = $"Không đọc được log từ máy {ip}:{port} (máy có thể trống).";
                    return result;
                }


                var begin = dateBegin.Date;
                var end = dateEnd.Date.AddDays(1).AddSeconds(-1);

                string enrollNumber = string.Empty;
                int verifyMode = 0, inOutMode = 0, workCode = 0;
                int year = 0, month = 0, day = 0, hour = 0, minute = 0, second = 0;

                while (axCZKEM.SSR_GetGeneralLogData(machineNumber, out enrollNumber, out verifyMode,
                           out inOutMode, out year, out month, out day, out hour, out minute, out second, ref workCode))
                {
                    CollectIfInRange(result, enrollNumber, year, month, day, hour, minute, second, begin, end);
                }

                message = $"Máy {ip}:{port} đọc được {result.Count} bản ghi trong khoảng lọc.";
            }
            catch (Exception ex)
            {
                message = $"Lỗi đọc máy {ip}:{port}: {ex.Message}";
            }
            finally
            {
                try { if (connected && axCZKEM != null) axCZKEM.Disconnect(); } catch { }
                try { if (axCZKEM != null) Marshal.ReleaseComObject(axCZKEM); } catch { }
            }

            return result;
        }

        private static void CollectIfInRange(List<ZKTecoLog> result, string enrollNumber,
            int year, int month, int day, int hour, int minute, int second,
            DateTime begin, DateTime end)
        {
            DateTime time;
            try
            {
                time = new DateTime(year, month, day, hour, minute, second);
            }
            catch
            {
                return; 
            }

            if (time < begin || time > end)
                return;

            var code = (enrollNumber ?? string.Empty).Trim();
            if (string.IsNullOrEmpty(code))
                return;

            result.Add(new ZKTecoLog { EnrollNumber = code, Time = time });
        }


        public static List<ZKTecoLog> ReadAttendanceLogsByDate(string ip, int port, int machineNumber, DateTime dateBegin, DateTime dateEnd, out string message)
        {
            var result = new List<ZKTecoLog>();
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(ip))
            {
                message = "IP rỗng.";
                return result;
            }

            CZKEM axCZKEM = null;
            bool connected = false;
            try
            {
                axCZKEM = new CZKEM();
                connected = axCZKEM.Connect_Net(ip, port);
                if (!connected)
                {
                    int errorCode = 0;
                    try { axCZKEM.GetLastError(ref errorCode); } catch { }
                    message = $"Không kết nối được máy {ip}:{port}. SDK error: {errorCode}.";
                    return result;
                }

                if (!axCZKEM.ReadGeneralLogData(machineNumber))
                {
                    int errorCode = 0;
                    try { axCZKEM.GetLastError(ref errorCode); } catch { }
                    message = $"ReadGeneralLogData thất bại tại {ip}:{port}. SDK error: {errorCode}.";
                    return result;
                }

                var begin = dateBegin.Date;
                var end = dateEnd.Date.AddDays(1).AddSeconds(-1);

                string enrollNumber = string.Empty;
                int verifyMode = 0, inOutMode = 0, workCode = 0;
                int year = 0, month = 0, day = 0, hour = 0, minute = 0, second = 0;

                var totalRead = 0;
                while (axCZKEM.SSR_GetGeneralLogData(machineNumber, out enrollNumber, out verifyMode,
                           out inOutMode, out year, out month, out day, out hour, out minute, out second, ref workCode))
                {
                    totalRead++;

                    DateTime time;
                    try
                    {
                        time = new DateTime(year, month, day, hour, minute, second);
                    }
                    catch
                    {
                        continue;
                    }

                    // KHÔNG dùng break: thiết bị này trả log theo thứ tự không đảm bảo tăng dần
                    // (thường mới nhất trước), break sớm sẽ bỏ sót/mất toàn bộ dữ liệu.
                    if (time < begin || time > end)
                        continue;

                    var code = (enrollNumber ?? string.Empty).Trim();
                    if (string.IsNullOrEmpty(code))
                        continue;

                    result.Add(new ZKTecoLog { EnrollNumber = code, Time = time });
                }

                message = $"Máy {ip}:{port}: đọc tổng cộng {totalRead} log, sau lọc ngày còn {result.Count} log.";
            }
            catch (Exception ex)
            {
                message = $"Lỗi đọc máy {ip}:{port}: {ex.Message}";
            }
            finally
            {
                try { if (connected && axCZKEM != null) axCZKEM.EnableDevice(machineNumber, true); } catch { }
                try { if (connected && axCZKEM != null) axCZKEM.Disconnect(); } catch { }
                try { if (axCZKEM != null) Marshal.ReleaseComObject(axCZKEM); } catch { }
            }

            return result;
        }
    }
}
