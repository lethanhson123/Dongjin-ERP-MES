import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { Subscription } from 'rxjs';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { AnnualLeaveWorkerUserSelectComponent, AnnualLeaveWorkerUserSelection } from '../annual-leave-worker-user-select/annual-leave-worker-user-select.component';
import { AnnualLeaveWorkerImportComponent } from '../annual-leave-worker-import/annual-leave-worker-import.component';
import { environment } from 'src/environments/environment';
import { AnnualLeaveWorkerCompanyOption, AnnualLeaveWorkerDepartmentTreeNode, AnnualLeaveWorkerDraftResult, AnnualLeaveWorkerWorkerOption } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.model';
import { AnnualLeaveWorkerRequestService } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.service';
import { AnnualLeaveWorkerExcelRow, AnnualLeaveWorkerSaveModel } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.model';
import { SingleSelectSearchOption } from 'src/app/single-select-search/single-select-search-option.model';
import { AnnualLeaveType } from 'src/app/shared/RD/AnnualLeaveType.model';
import { LookupItemService } from 'src/app/shared/RD/LookupItem.service';
import { LanguageService } from 'src/app/shared/Language.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import {
  AnnualLeaveWorkerFormData, AnnualLeaveWorkerLine, AnnualLeaveWorkerPerson,
  CalculateAnnualLeaveWorkerDays, CreateAnnualLeaveWorkerLine,
  ValidateAnnualLeaveWorkerLines, ValidateAnnualLeaveWorkerParticipants,
} from '../annual-leave-worker-form.model';

@Component({
  selector: 'app-annual-leave-worker-form',
  templateUrl: './annual-leave-worker-form.component.html',
  styleUrls: ['../annual-leave-worker-list/annual-leave-worker.component.css', './annual-leave-worker-form.component.css'],
})
export class AnnualLeaveWorkerFormComponent implements OnInit, OnDestroy {
  Form: AnnualLeaveWorkerFormData;
  LeaveTypes: AnnualLeaveType[] = [];
  LeaveTypePickerOptions: SingleSelectSearchOption[] = [];
  IsLoadingLeaveTypes = false;
  LeaveTypeLookupError = '';
  CreatorName = '';
  CreatorAvatarUrl = 'assets/fonts/feather/user.svg';
  CreatorDepartment = '';
  Draft: AnnualLeaveWorkerDraftResult | null = null;
  CanEditDraft = false;
  IsLoadingDraft = false;
  IsDeletingDraft = false;
  IsSavingDraft = false;
  DraftProgressKey = 'savingDraft';
  IsCopyingDraft = false;
  DraftActionError = '';
  NeedsDraftReload = false;
  IsLoadingWorkerLookups = false;
  WorkerLookupError = '';
  WorkerSearchText = '';
  DraftErrorKey = '';
  DraftPeople: AnnualLeaveWorkerPerson[] = [];
  RealCompanies: AnnualLeaveWorkerCompanyOption[] = [];
  RealWorkers: AnnualLeaveWorkerWorkerOption[] = [];
  WorkerOptions: AnnualLeaveWorkerPerson[] = [];
  WorkerPickerOptions: SingleSelectSearchOption[] = [];
  CompanyOptions: AnnualLeaveWorkerCompanyOption[] = [];
  private SelectedWorkers = new Map<string, AnnualLeaveWorkerPerson>();
  DraftApprovers: { Id: number; Name: string; Department: string; Status: string }[] = [];
  SelectedOfficerPeople = new Map<number, AnnualLeaveWorkerPerson>();
  ErrorKeys: string[] = [];
  LineErrors: string[][] = [];
  MessageKey = '';
  IsUnavailable = false;
  ImportDialog: MatDialogRef<AnnualLeaveWorkerImportComponent, AnnualLeaveWorkerExcelRow[]> | null = null;
  private RouteSubscription: Subscription;
  private DraftSubscription: Subscription;
  private DraftActionSubscription: Subscription;
  private ApprovalRequestId = 0;
  private WorkerLookupSubscription: Subscription;
  private WorkerLookupTimer: number | null = null;
  private LookupRequestId = 0;
  private LeaveTypeLookupSubscription: Subscription;

  constructor(private Route: ActivatedRoute, private Router: Router, private Dialog: MatDialog,
    private AnnualLeaveWorkerRequestService: AnnualLeaveWorkerRequestService,
    private LookupItemService: LookupItemService,
    private LanguageService: LanguageService,
    private NotificationService: NotificationService) {}

  ngOnInit(): void {
    this.RouteSubscription = this.Route.paramMap.subscribe(parameters => {
      const id = parameters.get('id');
      if (this.DraftSubscription) this.DraftSubscription.unsubscribe();
      this.DraftActionSubscription?.unsubscribe();
      this.IsSavingDraft = false;
      this.IsCopyingDraft = false;
      this.IsDeletingDraft = false;
      this.NeedsDraftReload = false;
      this.DraftActionError = '';
      this.ResetImport();
      this.ApprovalRequestId = id && /^\d+$/.test(id) ? Number(id) : 0;
      if (!Number.isSafeInteger(this.ApprovalRequestId)) this.ApprovalRequestId = 0;
      this.Form = null;
      this.IsUnavailable = false;
      this.ErrorKeys = [];
      this.LineErrors = [];
      this.MessageKey = '';
      this.Draft = null;
      this.CanEditDraft = false;
      this.IsLoadingDraft = false;
      this.DraftErrorKey = '';
      this.DraftPeople = [];
      this.RealCompanies = [];
      this.RealWorkers = [];
      this.WorkerOptions = [];
      this.WorkerPickerOptions = [];
      this.SelectedWorkers.clear();
      this.WorkerSearchText = '';
      if (this.WorkerLookupTimer !== null) window.clearTimeout(this.WorkerLookupTimer);
      this.WorkerLookupTimer = null;
      this.LookupRequestId++;
      this.CompanyOptions = [];
      if (this.LeaveTypeLookupSubscription) this.LeaveTypeLookupSubscription.unsubscribe();
      this.LeaveTypes = [];
      this.LeaveTypePickerOptions = [];
      this.IsLoadingLeaveTypes = false;
      this.LeaveTypeLookupError = '';
      if (this.WorkerLookupSubscription) this.WorkerLookupSubscription.unsubscribe();
      this.IsLoadingWorkerLookups = false;
      this.WorkerLookupError = '';
      this.DraftApprovers = [];
      this.SelectedOfficerPeople.clear();
      this.CreatorName = '';
      this.CreatorAvatarUrl = 'assets/fonts/feather/user.svg';
      this.CreatorDepartment = '';
      this.LoadDraft(this.ApprovalRequestId);
    });
  }

  ngOnDestroy(): void {
    this.ResetImport();
    if (this.RouteSubscription) this.RouteSubscription.unsubscribe();
    if (this.DraftSubscription) this.DraftSubscription.unsubscribe();
    this.DraftActionSubscription?.unsubscribe();
    if (this.WorkerLookupSubscription) this.WorkerLookupSubscription.unsubscribe();
    if (this.LeaveTypeLookupSubscription) this.LeaveTypeLookupSubscription.unsubscribe();
    if (this.WorkerLookupTimer !== null) window.clearTimeout(this.WorkerLookupTimer);
  }

  private LoadDraft(id: number): void {
    if (!id || id <= 0) {
      this.IsUnavailable = true;
      this.Form = null;
      return;
    }
    if (this.DraftSubscription) this.DraftSubscription.unsubscribe();
    this.IsUnavailable = false;
    this.DraftErrorKey = '';
    this.IsLoadingDraft = true;
    this.DraftSubscription = this.AnnualLeaveWorkerRequestService.GetDraftAsync(id).subscribe(draft => {
      this.IsLoadingDraft = false;
      if (!draft || draft.ApprovalRequestId !== id) {
        this.IsUnavailable = true;
        this.Form = null;
        return;
      }
      this.Draft = draft;
      this.NeedsDraftReload = false;
      this.DraftActionError = '';
      this.CanEditDraft = draft.CanEdit === true;
      this.CreatorName = draft.CreatedByName || '';
      this.CreatorAvatarUrl = this.RadPictureUrl(draft.CreatedByAvatarUrl);
      this.CreatorDepartment = draft.CreatedByDepartmentName || '';
      this.RealCompanies = draft.CompanyId > 0
        ? [{ Id: draft.CompanyId, Code: '', Name: draft.CompanyName || '' }]
        : [];
      this.DraftPeople = draft.Details.map(detail => ({
        Id: detail.MembershipId, Code: detail.EmployeeCode, Name: detail.EmployeeName,
        Department: detail.DepartmentName || '', CompanyId: draft.CompanyId,
        Exists: detail.Exists, IsActive: detail.IsActive,
        CurrentCompanyId: detail.CurrentCompanyId, IsWorker: detail.IsWorker,
      }));
      this.SelectedWorkers.clear();
      this.DraftPeople.forEach(person => this.SelectedWorkers.set(person.Code, person));
      this.DraftApprovers = draft.Approvers.map(approver => ({
        Id: approver.ApproverId,
        Name: approver.ApproverName || approver.EmployeeCode || '',
        Department: approver.DepartmentName || '',
        Status: approver.Status || '',
      }));
      this.SelectedOfficerPeople = new Map(draft.Approvers.map(approver => [approver.ApproverId, {
        Id: approver.ApproverId, Code: approver.EmployeeCode, Name: approver.ApproverName,
        Department: approver.DepartmentName, Position: approver.Position, Picture: this.RadPictureUrl(approver.ApproverPicture), CompanyId: 0,
        DepartmentId: approver.DepartmentId, Exists: approver.Exists, IsActive: approver.IsActive,
      }]));
      (draft.Viewers || []).forEach(viewer => {
        if (this.SelectedOfficerPeople.has(viewer.ViewerId)) return;
        this.SelectedOfficerPeople.set(viewer.ViewerId, {
          Id: viewer.ViewerId, Code: viewer.EmployeeCode, Name: viewer.ViewerName,
          Department: viewer.DepartmentName, DepartmentId: viewer.DepartmentId,
          Picture: this.RadPictureUrl(viewer.Picture), CompanyId: 0,
          Exists: viewer.Exists, IsActive: viewer.IsActive,
        });
      });
      this.Form = this.MapDraftToForm(draft);
      this.RefreshWorkerOptions();
      this.UpdateLeaveTypePickerOptions();
      this.LoadLeaveTypes();
      if (this.CanEditDraft) {
        if (draft.Status === 'Draft' && this.Form.ViewerIds.length === 0) {
          this.ApplyDefaultHrDepartmentViewer(draft.CompanyId);
        }
        this.LoadWorkerLookups(draft.CompanyId);
      }
    }, error => {
      this.IsLoadingDraft = false;
      this.IsUnavailable = true;
      this.Form = null;
      this.DraftErrorKey = typeof error?.error?.Message === 'string'
        ? error.error.Message : '';
    });
  }

  RetryDraft(): void {
    if (this.IsLoadingDraft || this.IsSavingDraft || this.IsCopyingDraft || this.ImportDialog) return;
    if (this.NeedsDraftReload && this.Form && !window.confirm(
      this.LanguageService.TranslateService.instant('annual-leave-worker.form.confirmDraftReload'))) return;
    this.ResetImport();
    this.ErrorKeys = [];
    this.LineErrors = [];
    this.LoadDraft(this.ApprovalRequestId);
  }

  get CanRetryDraft(): boolean {
    return this.ApprovalRequestId > 0 && !this.IsLoadingDraft;
  }

  private MapDraftToForm(draft: AnnualLeaveWorkerDraftResult): AnnualLeaveWorkerFormData {
    const form = this.CreateForm();
    form.Id = draft.ApprovalRequestId;
    form.RequestCode = draft.RequestCode;
    form.Title = draft.Title || form.Title;
    form.CompanyId = draft.CompanyId;
    form.Attachments = (draft.Attachments || []).slice();
    form.ViewerIds = (draft.Viewers || []).map(viewer => viewer.ViewerId);
    form.ManualViewerIds = [...form.ViewerIds];
    form.Steps = draft.Approvers
      .slice().sort((a, b) => a.Sequence - b.Sequence)
      .map(approver => ({
        PersonId: approver.ApproverId,
        Role: approver.ApproverRole?.toLowerCase() === 'related' ? 'related' as const : 'approver' as const,
      }));
    form.Lines = draft.Details.length
      ? draft.Details.map(detail => ({
        EmployeeCode: detail.EmployeeCode,
        FromDate: this.FormatDraftDate(detail.FromDate),
        FromTime: this.FormatDraftTime(detail.FromTime),
        ToDate: this.FormatDraftDate(detail.ToDate),
        ToTime: this.FormatDraftTime(detail.ToTime),
        LeaveType: detail.LeaveType || '',
        LeaveReason: detail.LeaveReason || '',
      }))
      : this.CanEditDraft ? [CreateAnnualLeaveWorkerLine()] : [];
    return form;
  }

  private FormatDraftDate(value: string | null): string {
    if (!value) return '';
    const date = new Date(value);
    if (isNaN(date.getTime())) return value.substring(0, 10);
    const month = ('0' + (date.getMonth() + 1)).slice(-2);
    const day = ('0' + date.getDate()).slice(-2);
    return `${date.getFullYear()}-${month}-${day}`;
  }

  private FormatDraftTime(value: string | null): string {
    return value ? value.substring(0, 5) : '';
  }

  private CreateForm(): AnnualLeaveWorkerFormData {
    return {
      Id: 0, RequestCode: '', Title: 'Đề nghị nghỉ phép công nhân / 생산직 휴가 신청서',
      CompanyId: 0, Steps: [], Lines: [CreateAnnualLeaveWorkerLine()],
      ViewerIds: [], ManualViewerIds: [], ViewerDepartments: [], Attachments: [],
    };
  }

  private RefreshWorkerOptions(): void {
    if (!this.Form || !this.Draft) return;
    const seen = new Set<string>();
    const selectedCodes = new Set(this.Form.Lines.map(line => line.EmployeeCode).filter(Boolean));
    const workers: AnnualLeaveWorkerPerson[] = this.RealWorkers.map(person => ({
      Id: person.Id, Code: person.EmployeeCode, Name: person.Name,
      Department: person.DepartmentName || '', CompanyId: this.Form.CompanyId,
    }));
    const selectedPeople = Array.from(this.SelectedWorkers.values()).filter(person => selectedCodes.has(person.Code));
    this.WorkerOptions = [...workers, ...selectedPeople, ...this.DraftPeople]
      .filter(person => person.CompanyId === this.Form.CompanyId).filter(person => {
      if (!person.Code || seen.has(person.Code)) return false;
      seen.add(person.Code);
      return true;
    });
    this.WorkerPickerOptions = this.WorkerOptions.map(person => ({
      Value: person.Code,
      Label: `${person.Code} — ${person.Name}`,
    }));
    this.CompanyOptions = this.RealCompanies;
  }

  private LoadLeaveTypes(): void {
    if (this.LeaveTypeLookupSubscription) this.LeaveTypeLookupSubscription.unsubscribe();
    this.IsLoadingLeaveTypes = true;
    this.LeaveTypeLookupError = '';
    this.LeaveTypeLookupSubscription = this.LookupItemService
      .GetActiveLeaveTypesAsync(this.LanguageService.Language)
      .subscribe((response: any) => {
        this.IsLoadingLeaveTypes = false;
        if (response?.StatusCode != null && response.StatusCode !== 200) {
          this.LeaveTypes = [];
          this.LeaveTypePickerOptions = [];
          this.LeaveTypeLookupError = response?.Message || 'annual-leave-worker.form.leaveTypeLookupFailed';
          return;
        }

        this.LeaveTypes = (response.List || []).filter((item: AnnualLeaveType) => item?.IsActive !== false);
        this.LeaveTypeLookupError = '';
        this.UpdateLeaveTypePickerOptions();
      }, error => {
        this.IsLoadingLeaveTypes = false;
        this.LeaveTypes = [];
        this.LeaveTypePickerOptions = [];
        this.LeaveTypeLookupError = typeof error?.error?.Message === 'string'
          ? error.error.Message : 'annual-leave-worker.form.leaveTypeLookupFailed';
      });
  }

  EnsureLeaveTypesLoaded(): void {
    if (!this.LeaveTypes.length && !this.IsLoadingLeaveTypes) this.LoadLeaveTypes();
  }

  RetryLeaveTypeLookup(): void {
    this.LoadLeaveTypes();
  }

  private UpdateLeaveTypePickerOptions(): void {
    const options = this.LeaveTypes.map(item => ({
      Value: item.Code,
      Label: `${item.Code} - ${item.DisplayName || item.NameVN || item.NameEN || item.NameKR || item.Code}`,
    }));
    const selectedCodes = new Set(this.Form?.Lines.map(line => line.LeaveType).filter(Boolean) || []);
    selectedCodes.forEach(code => {
      if (options.some(option => option.Value === code)) return;
      options.push({ Value: code, Label: this.GetLeaveTypeLabel(code) });
    });
    this.LeaveTypePickerOptions = options;
  }

  GetLeaveTypeLabel(code: string): string {
    const item = this.LeaveTypes.find(type => type.Code === code);
    return item ? `${item.Code} - ${item.DisplayName || item.NameVN || item.NameEN || item.NameKR || item.Code}` : code;
  }

  LeaveTypeValueChanged(index: number, value: string | number | null): void {
    if (!this.CanEditDraft) return;
    const line = this.Form?.Lines[index];
    if (!line) return;
    line.LeaveType = value === null ? '' : String(value);
    this.LineErrors[index] = [];
  }

  GetLeaveTypeErrorMessage(): string {
    if (!this.LeaveTypeLookupError) return '';
    return this.LeaveTypeLookupError === 'annual-leave-worker.form.leaveTypeLookupFailed'
      ? this.LanguageService.TranslateService.instant(this.LeaveTypeLookupError)
      : this.LeaveTypeLookupError;
  }

  WorkerPickerValueChanged(index: number, value: string | number | null): void {
    if (!this.CanEditDraft) return;
    const line = this.Form?.Lines[index];
    if (!line) return;
    const previousCode = line.EmployeeCode;
    const selectedWorker = value === null ? null : this.WorkerOptions.find(person => person.Code === String(value));
    line.EmployeeCode = value === null ? '' : String(value);
    if (value === null) {
      if (!this.Form.Lines.some(item => item.EmployeeCode === previousCode)) this.SelectedWorkers.delete(previousCode);
    } else {
      if (selectedWorker) this.SelectedWorkers.set(selectedWorker.Code, selectedWorker);
    }
    this.LineErrors[index] = [];
  }

  WorkerPickerSearchChanged(search: string): void {
    if (!this.CanEditDraft || !this.Form) return;
    this.WorkerSearchText = search;
      this.LoadWorkersAfterTyping(this.Form?.CompanyId || null, search);
  }

  OpenWorkerPicker(): void {
    if (this.Draft && !this.IsLoadingWorkerLookups) {
      this.LoadWorkerOptions(this.Form?.CompanyId || null, this.WorkerSearchText, true);
    }
  }

  RetryWorkerLookup(): void {
    this.LoadWorkerOptions(this.Form?.CompanyId || null, this.WorkerSearchText, true);
  }

  TrackWorkerOption(index: number, person: AnnualLeaveWorkerPerson): string {
    return person.Code;
  }

  GetPerson(id: number) {
    return this.SelectedOfficerPeople.get(id);
  }

  GetPersonName(id: number): string {
    return this.DraftApprovers.find(approver => approver.Id === id)?.Name
      || this.GetPerson(id)?.Name || '';
  }

  GetPersonDepartment(id: number): string {
    return this.DraftApprovers.find(approver => approver.Id === id)?.Department
      || this.GetPerson(id)?.Department || '';
  }

  GetDepartment(code: string): string {
    return this.SelectedWorkers.get(code)?.Department
      || this.DraftPeople.find(person => person.Code === code)?.Department
      || this.RealWorkers.find(person => person.EmployeeCode === code)?.DepartmentName || '—';
  }

  GetStepStatus(id: number): string {
    return this.DraftApprovers.find(approver => approver.Id === id)?.Status || '';
  }

  private RadPictureUrl(picture: string | null | undefined): string {
    if (!picture) return 'assets/fonts/feather/user.svg';
    if (/^(https?:|data:|blob:)/i.test(picture)) return picture;
    return new URL(picture.replace(/^\/+/, ''), environment.APIHRMRootURL).toString();
  }

  GetWorkerLabel(code: string): string {
    const person = this.SelectedWorkers.get(code)
      || this.WorkerOptions.find(option => option.Code === code);
    return person ? `${person.Code} — ${person.Name}` : code;
  }

  Days(line: AnnualLeaveWorkerLine): number | string {
    const days = CalculateAnnualLeaveWorkerDays(line);
    return days === null ? '—' : days;
  }

  CompanyChanged(): void {
    if (!this.CanEditDraft || !this.Form) return;
    this.ApplyDefaultHrDepartmentViewer(this.Form.CompanyId);
    this.ResetImport();
    this.WorkerSearchText = '';
    this.SelectedWorkers.clear();
    if (this.Draft) {
      this.RealWorkers = [];
      this.LoadWorkerLookups(this.Form.CompanyId);
    }
    this.RefreshWorkerOptions();
    this.LineErrors = [];
    this.MessageKey = '';
    this.UpdateLeaveTypePickerOptions();
  }

  private ApplyDefaultHrDepartmentViewer(companyId: number): void {
    if (!this.Form || !this.CanEditDraft || this.Draft?.Status !== 'Draft' || this.Form.CompanyId !== companyId
        || this.Form.ViewerIds.length > 0) return;
    const departmentIdByCompany: Record<number, number> = { 16: 91, 17: 79 };
    const departmentId = departmentIdByCompany[companyId];
    if (!departmentId) return;
    const form = this.Form;
    this.AnnualLeaveWorkerRequestService.GetDepartmentTreeAsync().subscribe(departments => {
      if (this.Form !== form || this.Form.CompanyId !== companyId || !this.CanEditDraft
          || this.Draft?.Status !== 'Draft' || this.Form.ViewerIds.length > 0) return;
      const findDepartment = (nodes: AnnualLeaveWorkerDepartmentTreeNode[]): AnnualLeaveWorkerDepartmentTreeNode | null => {
        for (const department of nodes || []) {
          if (department.Id === departmentId) return department;
          const child = findDepartment(department.Children || []);
          if (child) return child;
        }
        return null;
      };
      const department = findDepartment(departments || []);
      if (!department) return;
      form.ViewerDepartments = [{
        Id: department.Id,
        Name: department.Name,
        PersonIds: [...new Set((department.People || []).map(person => person.Id))],
      }];
      department.People?.forEach(person => this.SelectedOfficerPeople.set(person.Id, {
        Id: person.Id,
        Code: person.EmployeeCode,
        Name: person.FullName,
        Department: person.DepartmentName || department.Name,
        DepartmentId: department.Id,
        Position: person.Position,
        Picture: this.RadPictureUrl(person.Picture),
        CompanyId: 0,
        Exists: true,
        IsActive: true,
      }));
      this.RebuildViewerIds();
    });
  }

  private LoadWorkerLookups(companyId: number | null): void {
    this.LoadWorkerOptions(companyId, '');
  }

  private LoadWorkersAfterTyping(companyId: number | null, search: string): void {
    if (this.WorkerLookupTimer !== null) window.clearTimeout(this.WorkerLookupTimer);
    if (this.WorkerLookupSubscription) this.WorkerLookupSubscription.unsubscribe();
    const requestId = ++this.LookupRequestId;
    this.IsLoadingWorkerLookups = true;
    this.WorkerLookupError = '';
    this.WorkerLookupTimer = window.setTimeout(() => {
      if (requestId !== this.LookupRequestId) return;
      this.WorkerLookupTimer = null;
      this.LoadWorkerOptions(companyId, search, true);
    }, 300);
  }

  private LoadWorkerOptions(companyId: number | null, search: string, keepSelectedWorkers = false): void {
    if (!this.CanEditDraft || !this.Form) return;
    const requestId = ++this.LookupRequestId;
    if (this.WorkerLookupSubscription) this.WorkerLookupSubscription.unsubscribe();
    if (this.WorkerLookupTimer !== null) window.clearTimeout(this.WorkerLookupTimer);
    this.WorkerLookupTimer = null;
    const requestCompanyId = companyId;
    this.IsLoadingWorkerLookups = true;
    this.WorkerLookupError = '';
    this.WorkerLookupSubscription = this.AnnualLeaveWorkerRequestService.GetWorkerLookupsAsync(companyId, search).subscribe(result => {
      if (requestId !== this.LookupRequestId) return;
      this.IsLoadingWorkerLookups = false;
      if (this.Form?.CompanyId !== requestCompanyId) return;
      if (result?.StatusCode !== 200) {
        this.RealWorkers = [];
        this.RefreshWorkerOptions();
        this.WorkerLookupError = result?.Message || this.LanguageService.TranslateService.instant('annual-leave-worker.form.workerLookupFailed');
        return;
      }
      const companies = result?.Companies || [];
      const selectedCompanyId = this.Form?.CompanyId;
      this.RealCompanies = selectedCompanyId && !companies.some(company => company.Id === selectedCompanyId)
        ? [...companies, { Id: selectedCompanyId, Code: '', Name: selectedCompanyId === this.Draft?.CompanyId ? this.Draft.CompanyName || '' : '' }]
        : companies;
      this.RealWorkers = result?.Workers || [];
      this.DraftPeople.forEach(person => {
        if (!this.SelectedWorkers.has(person.Code)) this.SelectedWorkers.set(person.Code, person);
      });
      this.RealWorkers.forEach(worker => this.SelectedWorkers.set(worker.EmployeeCode, {
        Id: worker.Id,
        Code: worker.EmployeeCode,
        Name: worker.Name,
        Department: worker.DepartmentName || '',
        CompanyId: companyId || 0,
        Exists: true, IsActive: true, CurrentCompanyId: companyId, IsWorker: true,
      }));
      this.RefreshWorkerOptions();
      if (keepSelectedWorkers) this.KeepSelectedWorkersInOptions();
    }, error => {
      if (requestId !== this.LookupRequestId) return;
      this.IsLoadingWorkerLookups = false;
      if (this.Form?.CompanyId !== requestCompanyId) return;
      this.RealWorkers = [];
      this.RefreshWorkerOptions();
      this.WorkerLookupError = typeof error?.error?.Message === 'string'
        ? error.error.Message : this.LanguageService.TranslateService.instant('annual-leave-worker.form.workerLookupFailed');
    });
  }

  private KeepSelectedWorkersInOptions(): void {
    const selectedCodes = new Set(this.Form?.Lines.map(line => line.EmployeeCode).filter(Boolean) || []);
    selectedCodes.forEach(code => {
      const person = this.SelectedWorkers.get(code);
      if (!person || this.WorkerOptions.some(option => option.Code === code)) return;
      this.WorkerOptions = [...this.WorkerOptions, person];
      this.WorkerPickerOptions = [...this.WorkerPickerOptions, {
        Value: person.Code, Label: `${person.Code} — ${person.Name}`,
      }];
    });
  }

  OpenUserSelection(): void {
    if (!this.CanEditDraft || !this.Form) return;
    const form = this.Form;
    this.Dialog.open(AnnualLeaveWorkerUserSelectComponent, {
      width: '1200px', maxWidth: '96vw', autoFocus: false,
      data: { Steps: this.Form.Steps, ViewerIds: this.Form.ViewerIds, ManualViewerIds: this.Form.ManualViewerIds,
        ViewerDepartments: this.Form.ViewerDepartments,
        People: Array.from(this.SelectedOfficerPeople.values()) },
    }).afterClosed().subscribe((selection: AnnualLeaveWorkerUserSelection | undefined) => {
      if (!selection || this.Form !== form || !this.CanEditDraft) return;
      this.Form.Steps = selection.Steps;
      this.Form.ViewerIds = selection.ViewerIds;
      this.Form.ManualViewerIds = selection.ManualViewerIds;
      this.Form.ViewerDepartments = selection.ViewerDepartments;
      this.SelectedOfficerPeople = new Map(selection.People.map(person => [person.Id, {
        ...person, Picture: this.RadPictureUrl(person.Picture),
      }]));
    });
  }

  MoveStep(index: number, direction: number): void {
    if (!this.CanEditDraft || !this.Form) return;
    const nextIndex = index + direction;
    if (nextIndex < 0 || nextIndex >= this.Form.Steps.length) return;
    const step = this.Form.Steps.splice(index, 1)[0];
    this.Form.Steps.splice(nextIndex, 0, step);
  }

  AddLine(): void {
    if (!this.CanEditDraft || !this.Form) return;
    this.Form.Lines.push(CreateAnnualLeaveWorkerLine());
    this.RefreshWorkerOptions();
    this.UpdateLeaveTypePickerOptions();
    this.LineErrors = [];
  }

  GetPersonnelWarningKeys(): string[] {
    if (!this.Form) return [];
    const warnings: string[] = [];
    const workers = this.Form.Lines.map(line => this.SelectedWorkers.get(line.EmployeeCode)).filter(Boolean);
    if (workers.some(worker => worker.IsActive === false)) warnings.push('workerInactive');
    if (workers.some(worker => worker.Exists === false || worker.IsWorker === false
        || (worker.CurrentCompanyId != null && worker.CurrentCompanyId !== this.Form.CompanyId))) warnings.push('workerRequired');
    const participantIds = [...this.Form.Steps.map(step => step.PersonId), ...this.Form.ViewerIds];
    const people = participantIds.map(id => this.SelectedOfficerPeople.get(id)).filter(Boolean);
    if (people.some(person => person.IsActive === false)) warnings.push('participantInactive');
    if (people.some(person => person.Exists === false)) warnings.push('participantInvalid');
    return warnings;
  }

  BuildSaveModel(): AnnualLeaveWorkerSaveModel {
    const viewers = new Map<number, { UserId: number; DepartmentId: number | null }>();
    this.Form.ManualViewerIds.forEach(id => viewers.set(id, {
      UserId: id, DepartmentId: this.SelectedOfficerPeople.get(id)?.DepartmentId || null,
    }));
    this.Form.ViewerDepartments.forEach(department => department.PersonIds.forEach(id => {
      if (!viewers.has(id)) viewers.set(id, { UserId: id, DepartmentId: department.Id });
    }));
    return {
      ApprovalRequestId: this.Form.Id, Title: this.Form.Title.trim(), CompanyId: this.Form.CompanyId,
      AttachmentsToRemove: (this.Draft?.Attachments || [])
        .filter(saved => !this.Form.Attachments.some(file => file.Id === saved.Id)).map(saved => saved.Id),
      Details: this.Form.Lines.map((line, index) => ({
        MembershipId: this.SelectedWorkers.get(line.EmployeeCode)?.Id || null,
        FromDate: line.FromDate || null, FromTime: line.FromTime || null,
        ToDate: line.ToDate || null, ToTime: line.ToTime || null,
        LeaveType: line.LeaveType || null, LeaveReason: line.LeaveReason || null, SortOrder: index + 1,
      })),
      Approvers: this.Form.Steps.map((step, index) => ({
        UserId: step.PersonId, Role: step.Role === 'related' ? 'Related' : 'Approver', Order: index + 1,
        DepartmentId: this.SelectedOfficerPeople.get(step.PersonId)?.DepartmentId || null,
      })),
      Viewers: Array.from(viewers.values()),
    };
  }

  RemoveViewerDepartment(index: number): void {
    if (!this.CanEditDraft || !this.Form) return;
    const department = this.Form.ViewerDepartments[index];
    if (!department) return;
    this.Form.ViewerDepartments.splice(index, 1);
    this.RebuildViewerIds();
  }

  RemoveViewerPerson(id: number): void {
    if (!this.CanEditDraft || !this.Form) return;
    this.Form.ManualViewerIds = this.Form.ManualViewerIds.filter(viewerId => viewerId !== id);
    this.Form.ViewerDepartments.forEach(department => {
      department.PersonIds = department.PersonIds.filter(viewerId => viewerId !== id);
    });
    this.RebuildViewerIds();
  }

  private RebuildViewerIds(): void {
    const viewerIds = new Set(this.Form.ManualViewerIds);
    this.Form.ViewerDepartments.forEach(department => department.PersonIds.forEach(id => viewerIds.add(id)));
    this.Form.ViewerIds = Array.from(viewerIds);
  }

  CopyLine(index: number): void {
    if (!this.CanEditDraft || !this.Form) return;
    const line = this.Form.Lines[index];
    if (!line) return;
    this.Form.Lines.splice(index + 1, 0, { ...line });
    this.RefreshWorkerOptions();
    this.UpdateLeaveTypePickerOptions();
    this.LineErrors = [];
  }

  RemoveLine(index: number): void {
    if (!this.CanEditDraft || !this.Form) return;
    this.Form.Lines.splice(index, 1);
    this.RefreshWorkerOptions();
    this.UpdateLeaveTypePickerOptions();
    this.LineErrors = [];
  }

  OpenImport(): void {
    if (!this.CanEditDraft || !this.Form || this.ImportDialog || this.IsLoadingDraft || this.IsSavingDraft
        || this.IsCopyingDraft || this.IsDeletingDraft || this.NeedsDraftReload) return;
    const form = this.Form;
    const companyId = form.CompanyId;
    this.MessageKey = '';
    const dialog = this.Dialog.open(AnnualLeaveWorkerImportComponent, {
      width: '1200px', maxWidth: '96vw', autoFocus: false, closeOnNavigation: false,
      data: { ApprovalRequestId: form.Id, CompanyId: companyId },
    });
    this.ImportDialog = dialog;
    dialog.afterClosed().subscribe((rows: AnnualLeaveWorkerExcelRow[] | undefined) => {
      if (this.ImportDialog !== dialog) return;
      this.ImportDialog = null;
      if (!rows || this.Form !== form || this.Form.CompanyId !== companyId || !this.CanEditDraft) return;
      rows.forEach(row => this.SelectedWorkers.set(row.EmployeeCode, {
        Id: row.MembershipId, Code: row.EmployeeCode, Name: row.EmployeeName,
        Department: row.DepartmentName || '', CompanyId: companyId,
      }));
      this.Form.Lines = rows.map(row => ({
        EmployeeCode: row.EmployeeCode, FromDate: row.FromDate, FromTime: row.FromTime,
        ToDate: row.ToDate, ToTime: row.ToTime, LeaveType: row.LeaveType, LeaveReason: row.LeaveReason,
      }));
      this.RefreshWorkerOptions();
      this.UpdateLeaveTypePickerOptions();
      this.LineErrors = [];
      this.ErrorKeys = [];
      this.NotificationService.success(this.LanguageService.TranslateService.instant('annual-leave-worker.form.importApplied'));
    });
  }

  private ResetImport(): void {
    const dialog = this.ImportDialog;
    this.ImportDialog = null;
    dialog?.componentInstance?.Invalidate();
  }

  AddAttachments(event: Event): void {
    const input = event.target as HTMLInputElement;
    const files = Array.from(input.files || []);
    input.value = '';
    if (!this.CanChangeAttachments || !files.length) return;
    const attachments = this.Form.Attachments;
    const uploadSize = attachments.reduce((size, attachment) => size + (attachment.File?.size || 0), 0);
    if (attachments.length + files.length > 10
        || files.some(file => file.size <= 0 || file.size > 10 * 1024 * 1024
          || !/\.(pdf|doc|docx|xls|xlsx|jpg|png|ppt|pptx)$/i.test(file.name))
        || uploadSize + files.reduce((size, file) => size + file.size, 0) > 25 * 1024 * 1024) {
      this.MessageKey = 'attachmentsInvalid';
      return;
    }
    attachments.push(...files.map(file => ({ Name: file.name, Size: file.size, File: file })));
  }

  get CanChangeAttachments(): boolean {
    return this.CanEditDraft && !this.IsLoadingDraft && !this.IsSavingDraft && !this.IsDeletingDraft
      && !this.IsCopyingDraft && !this.NeedsDraftReload;
  }

  DownloadAttachment(attachmentId: number, name: string): void {
    const requestId = this.ApprovalRequestId;
    this.AnnualLeaveWorkerRequestService.DownloadAttachmentAsync(requestId, attachmentId).subscribe(file => {
      if (this.ApprovalRequestId !== requestId) return;
      const downloadUrl = window.URL.createObjectURL(file);
      const link = document.createElement('a');
      link.href = downloadUrl;
      link.download = name;
      link.click();
      setTimeout(() => window.URL.revokeObjectURL(downloadUrl), 100);
    }, () => {
      if (this.ApprovalRequestId === requestId) this.MessageKey = 'attachmentDownloadFailed';
    });
  }

  Save(submit: boolean): void {
    if (this.ImportDialog || this.IsSavingDraft || this.IsCopyingDraft || this.IsLoadingDraft
        || this.IsDeletingDraft || this.NeedsDraftReload) return;
    if (this.IsUnavailable || !this.Form || !this.CanEditDraft || (submit && !this.Draft?.CanSubmit)) return;
    this.MessageKey = '';
    this.DraftActionError = '';
    this.ErrorKeys = [];
    if (!this.Form.Title.trim()) this.ErrorKeys.push('titleRequired');
    if (!Number.isSafeInteger(this.Form.CompanyId) || this.Form.CompanyId <= 0
        || !this.CompanyOptions.some(company => company.Id === this.Form.CompanyId)) this.ErrorKeys.push('companyRequired');
    if (submit && !this.Form.Lines.some(line => !!line.EmployeeCode.trim())) this.ErrorKeys.push('linesRequired');
    this.ErrorKeys.push(...ValidateAnnualLeaveWorkerParticipants(this.Form,
      Array.from(this.SelectedOfficerPeople.values()), submit));
    const needsLeaveTypes = submit || this.Form.Lines.some(line => !!line.EmployeeCode.trim() && !!line.LeaveType.trim());
    if (needsLeaveTypes && (this.IsLoadingLeaveTypes || this.LeaveTypeLookupError)) this.ErrorKeys.push('leaveTypeLookupUnavailable');
    this.LineErrors = ValidateAnnualLeaveWorkerLines(this.Form.Lines, this.Form.CompanyId,
      this.LeaveTypes.map(item => item.Code), Array.from(this.SelectedWorkers.values()), submit);
    if (this.LineErrors.some(errors => errors.length > 0)) this.ErrorKeys.push('lineErrors');
    if (this.ErrorKeys.length) return;
    const model = this.BuildSaveModel();
    this.DraftProgressKey = submit ? 'submittingDraft' : 'savingDraft';
    this.IsSavingDraft = true;
    const files = this.Form.Attachments.map(attachment => attachment.File).filter(file => !!file);
    const uploadsAttachments = files.length > 0;
    const request = submit ? this.AnnualLeaveWorkerRequestService.SubmitDraftAsync(model, files)
      : this.AnnualLeaveWorkerRequestService.SaveDraftAsync(model, files);
    this.DraftActionSubscription = request.subscribe(result => {
      this.IsSavingDraft = false;
      if (!submit) {
        this.NotificationService.success(this.LanguageService.TranslateService.instant('annual-leave-worker.form.draftSaved'));
      } else if (result.EmailWarning) {
        this.MessageKey = 'submittedEmailWarning';
      } else {
        this.NotificationService.success(this.LanguageService.TranslateService.instant('annual-leave-worker.form.draftSubmittedShort'));
      }
      if (submit && result.EmailWarning && uploadsAttachments) {
        this.NotificationService.success(this.LanguageService.TranslateService.instant('annual-leave-worker.form.attachmentsUploaded'));
      }
      this.NotifyOpener();
      this.RetryDraft();
    }, error => {
      this.IsSavingDraft = false;
      const result = error?.error;
      if (result?.ErrorCode === 'DraftAttachmentsNotSaved') {
        this.NeedsDraftReload = result.Status !== 'Draft';
        this.DraftActionError = result.Message;
        this.NotifyOpener();
        return;
      }
      const uncertain = result?.OutcomeUncertain === true || !error?.status || error.status >= 500;
      this.NeedsDraftReload = uncertain || error?.status === 409 || (submit && error?.status === 404)
        || result?.ApprovalSaved === true;
      const errorKey = uncertain && result?.FailedStep === 'Attachments' ? 'attachmentsUncertain'
        : submit && result?.BusinessDataSaved === true
        ? (uncertain ? 'submitUncertainAfterSave' : 'submitConflictAfterSave')
        : result?.ApprovalSaved === true
        ? (uncertain ? 'draftPartiallyUncertain' : 'draftPartiallySaved')
        : submit ? (uncertain ? 'submitUncertain' : 'submitFailed')
          : (uncertain ? 'draftSaveUncertain' : 'draftSaveFailed');
      this.DraftActionError = !uncertain && !result?.ApprovalSaved && typeof result?.Message === 'string'
        ? result.Message : this.LanguageService.TranslateService.instant('annual-leave-worker.form.' + errorKey);
      if (this.NeedsDraftReload) this.NotifyOpener();
    });
  }

  RecallApproval(): void {
    if (!this.Draft?.CanRecall || this.IsSavingDraft || this.IsCopyingDraft || this.IsLoadingDraft
        || this.IsDeletingDraft || this.ImportDialog || this.NeedsDraftReload) return;
    if (!window.confirm(this.LanguageService.TranslateService.instant('annual-leave-worker.form.confirmRecall'))) return;

    this.MessageKey = '';
    this.DraftActionError = '';
    this.DraftProgressKey = 'recallingApproval';
    this.IsSavingDraft = true;
    this.DraftActionSubscription = this.AnnualLeaveWorkerRequestService.RecallApprovalAsync(this.Draft.ApprovalRequestId).subscribe(() => {
      this.IsSavingDraft = false;
      this.NotificationService.success(this.LanguageService.TranslateService.instant('annual-leave-worker.form.approvalRecalledShort'));
      this.NotifyOpener();
      this.RetryDraft();
    }, error => {
      this.IsSavingDraft = false;
      const uncertain = error?.error?.OutcomeUncertain === true || !error?.status || error.status >= 500;
      this.NeedsDraftReload = uncertain || error?.status === 409 || error?.status === 404;
      const errorKey = uncertain ? 'recallUncertain' : this.NeedsDraftReload ? 'recallConflict' : 'recallFailed';
      this.DraftActionError = this.LanguageService.TranslateService.instant('annual-leave-worker.form.' + errorKey);
      if (this.NeedsDraftReload) this.NotifyOpener();
    });
  }

  CopyDraft(): void {
    if (!this.Draft?.CanCopy || this.IsSavingDraft || this.IsCopyingDraft || this.IsLoadingDraft
        || this.IsDeletingDraft || this.ImportDialog || this.NeedsDraftReload) return;
    if (!window.confirm(this.LanguageService.TranslateService.instant('annual-leave-worker.form.confirmCopyDraft'))) return;
    const sourceId = this.Draft.ApprovalRequestId;
    this.MessageKey = '';
    this.DraftActionError = '';
    this.IsCopyingDraft = true;
    this.DraftActionSubscription = this.AnnualLeaveWorkerRequestService.CopyDraftAsync(sourceId).subscribe(result => {
      this.NotifyOpener();
      this.Router.navigate(['/AnnualLeaveWorker/Detail', result.ApprovalRequestId]).catch(() => false).then(opened => {
        if (!opened && this.ApprovalRequestId === sourceId && this.IsCopyingDraft) {
          this.IsCopyingDraft = false;
          this.DraftActionError = this.LanguageService.TranslateService.instant('annual-leave-worker.form.copyOpenFailed');
        }
      });
    }, error => {
      this.IsCopyingDraft = false;
      const uncertain = !error?.status || error.status >= 500;
      this.DraftActionError = !uncertain && typeof error?.error?.Message === 'string' ? error.error.Message
        : this.LanguageService.TranslateService.instant('annual-leave-worker.form.' + (uncertain ? 'copyUncertain' : 'copyFailed'));
      if (uncertain) this.NotifyOpener();
    });
  }

  DeleteDraft(): void {
    if (this.ImportDialog || this.IsSavingDraft || this.IsCopyingDraft || this.IsLoadingDraft || this.NeedsDraftReload) return;
    if (!this.Draft || !this.CanEditDraft || this.IsDeletingDraft) return;
    const confirmed = window.confirm(this.LanguageService.TranslateService.instant('annual-leave-worker.form.confirmDelete'));
    if (!confirmed) return;

    this.IsDeletingDraft = true;
    this.MessageKey = '';
    this.DraftActionSubscription = this.AnnualLeaveWorkerRequestService.DeleteDraftAsync(this.Draft.ApprovalRequestId).subscribe(() => {
      this.IsDeletingDraft = false;
      this.NotifyOpener();
      if (window.opener) window.close();
      else this.Router.navigate(['/AnnualLeaveWorker']);
    }, error => {
      this.IsDeletingDraft = false;
      this.MessageKey = 'deleteFailed';
      if (typeof error?.error?.Message === 'string') this.DraftErrorKey = error.error.Message;
    });
  }

  OpenPrintPopup(): void {
    if (!this.Draft) return;
    const url = `${window.location.href.split('#')[0]}#/AnnualLeaveWorker/Print/${this.Draft.ApprovalRequestId}`;
    const width = screen.width;
    const height = screen.height - 100;
    const top = 50;
    window.open(url, '_blank',
      `popup=yes,location=yes,height=${height},width=${width},scrollbars=yes,status=yes,toolbar=yes,top=${top},left=0`);
  }

  ClosePopup(): void {
    this.NotifyOpener();
    if (window.opener) {
      window.close();
      return;
    }
    this.Router.navigate(['/AnnualLeaveWorker']);
  }

  private NotifyOpener(): void {
    if (!window.opener) return;
    try {
      window.opener.postMessage({ type: 'AnnualLeaveWorkerChanged' }, window.location.origin);
    } catch { /* Cửa sổ danh sách đã đóng hoặc khác origin. */ }
  }

}
