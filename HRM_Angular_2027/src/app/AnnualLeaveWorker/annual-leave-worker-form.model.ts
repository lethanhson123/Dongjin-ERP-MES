export interface AnnualLeaveWorkerPerson {
  Id: number;
  Code: string;
  Name: string;
  Department: string;
  CompanyId: number;
  Position?: string;
  Picture?: string;
  DepartmentId?: number;
  IsActive?: boolean;
  Exists?: boolean;
  CurrentCompanyId?: number | null;
  IsWorker?: boolean | null;
}

export interface AnnualLeaveWorkerLine {
  EmployeeCode: string;
  FromDate: string;
  FromTime: string;
  ToDate: string;
  ToTime: string;
  LeaveType: string;
  LeaveReason: string;
}

export interface AnnualLeaveWorkerStep {
  PersonId: number;
  Role: 'approver' | 'related';
}

export interface AnnualLeaveWorkerViewerDepartment {
  Id: number;
  Name: string;
  PersonIds: number[];
}

export interface AnnualLeaveWorkerAttachment {
  Id?: number;
  File?: File;
  Name: string;
  Size: number;
}

export interface AnnualLeaveWorkerFormData {
  Id: number;
  RequestCode: string;
  Title: string;
  CompanyId: number;
  Steps: AnnualLeaveWorkerStep[];
  Lines: AnnualLeaveWorkerLine[];
  ViewerIds: number[];
  ManualViewerIds: number[];
  ViewerDepartments: AnnualLeaveWorkerViewerDepartment[];
  Attachments: AnnualLeaveWorkerAttachment[];
}

export function FormatAnnualLeaveWorkerDate(date: Date): string {
  const month = ('0' + (date.getMonth() + 1)).slice(-2);
  const day = ('0' + date.getDate()).slice(-2);
  return `${date.getFullYear()}-${month}-${day}`;
}

export function CreateAnnualLeaveWorkerLine(today = new Date()): AnnualLeaveWorkerLine {
  const date = FormatAnnualLeaveWorkerDate(today);
  return { EmployeeCode: '', FromDate: date, FromTime: '07:00', ToDate: date, ToTime: '15:00', LeaveType: 'PN', LeaveReason: '' };
}

export function ParseAnnualLeaveWorkerDateTime(date: string, time: string): number | null {
  if (!/^\d{4}-\d{2}-\d{2}$/.test(date) || !/^([01]\d|2[0-3]):[0-5]\d$/.test(time)) return null;
  const parts = date.split('-').map(Number);
  const value = new Date(Date.UTC(parts[0], parts[1] - 1, parts[2]));
  if (value.getUTCFullYear() !== parts[0] || value.getUTCMonth() !== parts[1] - 1 || value.getUTCDate() !== parts[2]) return null;
  const hours = time.split(':').map(Number);
  return value.getTime() + (hours[0] * 60 + hours[1]) * 60000;
}

export function CalculateAnnualLeaveWorkerDays(line: AnnualLeaveWorkerLine): number | null {
  const start = ParseAnnualLeaveWorkerDateTime(line.FromDate, line.FromTime);
  const end = ParseAnnualLeaveWorkerDateTime(line.ToDate, line.ToTime);
  if (start === null || end === null || end <= start) return null;
  const minutes = (end - start) / 60000;
  const remainingMinutes = minutes % 1440;
  return Math.floor(minutes / 1440) + (remainingMinutes === 0 ? 0 : remainingMinutes <= 240 ? 0.5 : 1);
}

export function ValidateAnnualLeaveWorkerLines(
  lines: AnnualLeaveWorkerLine[], companyId: number, leaveTypes: string[],
  workers: AnnualLeaveWorkerPerson[], submit = true): string[][] {
  const errors = lines.map(line => {
    const result: string[] = [];
    const code = line.EmployeeCode.trim();
    if (!code && !submit) return result;
    const worker = workers.find(person => person.Code === code);
    if (!worker || !Number.isSafeInteger(worker.Id) || worker.Id <= 0
        || worker.CompanyId !== companyId) result.push('workerRequired');
    if (worker?.IsActive === false) result.push('workerInactive');
    if (worker?.Exists === false || worker?.IsWorker === false
        || (worker?.CurrentCompanyId != null && worker.CurrentCompanyId !== companyId)) {
      if (!result.includes('workerRequired')) result.push('workerRequired');
    }
    if (CalculateAnnualLeaveWorkerDays(line) === null) result.push('periodInvalid');
    if ((submit || !!line.LeaveType.trim()) && !leaveTypes.includes(line.LeaveType)) result.push('leaveTypeRequired');
    if (submit && !line.LeaveReason.trim()) result.push('reasonRequired');
    return result;
  });
  // Chỉ kiểm tra giao nhau trong phiếu; backend xác minh nhân sự và dữ liệu mới nhất khi lưu/gửi.
  lines.forEach((line, index) => {
    const start = ParseAnnualLeaveWorkerDateTime(line.FromDate, line.FromTime);
    const end = ParseAnnualLeaveWorkerDateTime(line.ToDate, line.ToTime);
    const code = line.EmployeeCode.trim();
    if (!code || start === null || end === null || end <= start) return;
    lines.slice(0, index).forEach((previous, previousIndex) => {
      const previousStart = ParseAnnualLeaveWorkerDateTime(previous.FromDate, previous.FromTime);
      const previousEnd = ParseAnnualLeaveWorkerDateTime(previous.ToDate, previous.ToTime);
      if (previous.EmployeeCode.trim() === code && previousStart !== null && previousEnd !== null
          && previousEnd > previousStart && start < previousEnd && end > previousStart) {
        if (!errors[index].includes('overlap')) errors[index].push('overlap');
        if (!errors[previousIndex].includes('overlap')) errors[previousIndex].push('overlap');
      }
    });
  });
  return errors;
}

export function ValidateAnnualLeaveWorkerParticipants(
  form: AnnualLeaveWorkerFormData, people: AnnualLeaveWorkerPerson[], submit: boolean): string[] {
  const errors: string[] = [];
  if (submit && !form.Steps.some(step => step.Role === 'approver')) errors.push('approverRequired');
  const stepIds = form.Steps.map(step => step.PersonId);
  if (new Set(stepIds).size !== stepIds.length) errors.push('duplicateStep');
  if (form.Steps.some(step => !['approver', 'related'].includes(step.Role))) errors.push('participantInvalid');
  if (new Set(form.ViewerIds).size !== form.ViewerIds.length) errors.push('duplicateViewer');
  const participantIds = [...stepIds, ...form.ViewerIds];
  if (participantIds.some(id => !Number.isSafeInteger(id) || id <= 0 || !people.some(person => person.Id === id))) {
    if (!errors.includes('participantInvalid')) errors.push('participantInvalid');
  }
  if (participantIds.some(id => people.some(person => person.Id === id && person.IsActive === false))) {
    errors.push('participantInactive');
  }
  if (!errors.includes('participantInvalid') && participantIds.some(id => people.some(person => person.Id === id && person.Exists === false))) {
    errors.push('participantInvalid');
  }
  return errors;
}
