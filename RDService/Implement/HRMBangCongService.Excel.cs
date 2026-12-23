namespace RDService.Implement
{
    public sealed partial class HRMBangCongService
    {
        private const int ExcelEmployeeBatchSize = 100;
        private const int FirstExcelDayColumn = 10;

        public async Task<byte[]?> ExportExcelAsync(HRMBangCongReportFilter filter, long membershipID, bool showDetails)
        {
            if (!await HasCompanyAccessAsync(filter.CompanyID, membershipID))
                return null;

            var period = filter.Period!;
            var month = DateOnly.ParseExact(period + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);
            var dayCount = showDetails ? DateTime.DaysInMonth(month.Year, month.Month) : 0;
            var company = await _companyRepository.GetByIDAsync(filter.CompanyID);
            var companyLabel = string.IsNullOrEmpty(company?.Code) ? company?.Name : company.Code;
            var employees = await SelectReportEmployees(GetOrderedReportEmployees(filter)).ToListAsync();

            using var package = new ExcelPackage();
            var sheet = package.Workbook.Worksheets.Add("Bảng công");
            WriteExcelHeaders(sheet, month, dayCount, filter.Language);
            var firstDataRow = showDetails ? 3 : 2;
            sheet.View.FreezePanes(firstDataRow, 1);

            var rowIndex = firstDataRow;
            foreach (var batch in employees.Chunk(ExcelEmployeeBatchSize))
            {
                var (rows, _) = await BuildReportRowsAsync(
                    filter.CompanyID, period, filter.Language, batch, includeDetailDays: false);
                foreach (var (employee, _) in rows)
                {
                    WriteExcelRow(sheet, rowIndex, rowIndex - firstDataRow + 1, employee, companyLabel, dayCount);
                    rowIndex++;
                }
            }

            return package.GetAsByteArray();
        }

        private static void WriteExcelHeaders(ExcelWorksheet sheet, DateOnly month, int dayCount, string? language)
        {
            var departmentLabel = language?.Trim().ToLowerInvariant() switch
            {
                "en" => "DEPARTMENT",
                "kr" or "ko" => "부서",
                _ => "BỘ PHẬN"
            };
            var headers = new[]
            {
                "STT", "CTY", "MÃ NHÂN VIÊN", "TÊN NHÂN VIÊN", departmentLabel, "NGÀY VÀO",
                "Phép năm sử dụng trong tháng", "Phép điều chỉnh trong tháng", $"Phép năm còn lại tháng {month.Month}"
            };
            var widths = new[] { 7, 10, 16, 28, 28, 13, 16, 16, 16 };
            var headerRows = dayCount > 0 ? 2 : 1;
            for (var index = 0; index < headers.Length; index++)
            {
                WriteExcelHeader(sheet, index + 1, headerRows, headers[index], widths[index]);
            }

            var weekdays = new[] { "CN", "T2", "T3", "T4", "T5", "T6", "T7" };
            for (var day = 1; day <= dayCount; day++)
            {
                var column = FirstExcelDayColumn + (day - 1) * 2;
                var weekday = month.AddDays(day - 1).DayOfWeek;
                sheet.Cells[1, column, 1, column + 1].Merge = true;
                sheet.Cells[1, column].Value = $"{day:00} {weekdays[(int)weekday]}";
                sheet.Cells[2, column].Value = "NC";
                sheet.Cells[2, column + 1].Value = "TC";
                sheet.Column(column).Width = 10;
                sheet.Column(column + 1).Width = 7;
            }

            var firstTotalColumn = FirstExcelDayColumn + dayCount * 2;
            WriteExcelHeader(sheet, firstTotalColumn, headerRows, "Ngày công thực tế", 15);
            WriteExcelHeader(sheet, firstTotalColumn + 1, headerRows, "Đi trễ về sớm (H)", 15);

            var header = sheet.Cells[1, 1, headerRows, firstTotalColumn + 1];
            header.Style.Font.Bold = true;
            header.Style.WrapText = true;
            header.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
            header.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
            sheet.Row(1).Height = dayCount > 0 ? 24 : 44;
            if (dayCount > 0)
                sheet.Row(2).Height = 24;
        }

        private static void WriteExcelHeader(ExcelWorksheet sheet, int column, int headerRows, string label, int width)
        {
            if (headerRows == 2)
                sheet.Cells[1, column, 2, column].Merge = true;

            sheet.Cells[1, column].Value = label;
            sheet.Column(column).Width = width;
        }

        private static void WriteExcelRow(
            ExcelWorksheet sheet, int row, int index, HRMBangCongReportRow employee, string? companyLabel, int dayCount)
        {
            sheet.Cells[row, 1].Value = index;
            sheet.Cells[row, 2].Value = companyLabel;
            sheet.Cells[row, 3].Value = employee.EmployeeCode;
            sheet.Cells[row, 4].Value = employee.EmployeeName;
            sheet.Cells[row, 5].Value = employee.LocalizedDepartmentName ?? employee.Department;
            sheet.Cells[row, 6].Value = employee.StartDate?.ToDateTime(TimeOnly.MinValue);
            sheet.Cells[row, 6].Style.Numberformat.Format = "dd/mm/yyyy";
            sheet.Cells[row, 7].Value = -employee.UsedLeaveDays;
            sheet.Cells[row, 8].Value = employee.MonthlyLeaveChangeDays;
            sheet.Cells[row, 9].Value = employee.LeaveRemaining;

            if (dayCount > 0)
            {
                foreach (var day in employee.WorkedDays)
                    sheet.Cells[row, FirstExcelDayColumn + (day - 1) * 2].Value = "-";

                foreach (var day in employee.AttendanceDays)
                {
                    var cell = sheet.Cells[row, FirstExcelDayColumn + (day.Day - 1) * 2];
                    if (decimal.TryParse(day.Mark, NumberStyles.Number, CultureInfo.InvariantCulture, out var hours))
                        cell.Value = hours;
                    else
                        cell.Value = day.Mark;
                }

                foreach (var day in employee.OvertimeDays)
                    sheet.Cells[row, FirstExcelDayColumn + (day.Day - 1) * 2 + 1].Value = day.Hours;

                foreach (var day in employee.LeaveDays.ToLookup(leave => leave.Day))
                    sheet.Cells[row, FirstExcelDayColumn + (day.Key - 1) * 2].Value =
                        string.Join(" ", day.Select(leave => leave.Code));
            }

            var firstTotalColumn = FirstExcelDayColumn + dayCount * 2;
            sheet.Cells[row, firstTotalColumn].Value = employee.ActualWorkdays;
            sheet.Cells[row, firstTotalColumn + 1].Value = employee.LateEarlyHours;
            sheet.Cells[row, 7, row, firstTotalColumn + 1].Style.Numberformat.Format = "#,##0.0";
            sheet.Cells[row, 8].Style.Numberformat.Format = "+#,##0.0;-#,##0.0;0.0";
        }
    }
}
