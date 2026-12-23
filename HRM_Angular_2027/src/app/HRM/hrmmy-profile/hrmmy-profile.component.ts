import { Component, OnInit } from '@angular/core';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { NotificationService } from 'src/app/shared/Notification.service';
import { environment } from 'src/environments/environment';

@Component({ selector: 'app-hrmmy-profile', templateUrl: './hrmmy-profile.component.html', styleUrls: ['./hrmmy-profile.component.css'] })
export class HRMMyProfileComponent implements OnInit {
  photoPreview = '';
  SignaturePreview = '';
  PhotoFile: File = null;
  SignatureFile: File = null;
  IsSaving = false;
  profile = {
    employeeCode: '', department: '', position: '', isOffice: false,
    koreanName: '', vietnameseName: '', birthDate: '', email: '', address: ''
  };
  private OriginalProfile = { ...this.profile };

  constructor(public MembershipService: MembershipService, public NotificationService: NotificationService) {}

  ngOnInit(): void { this.LoadProfile(); }

  LoadProfile(): void {
    const userID = Number(localStorage.getItem(environment.UserID));
    if (!userID) { this.NotificationService.warn('Không tìm thấy tài khoản đăng nhập.'); return; }
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.BaseParameter.ID = userID;
    this.MembershipService.GetByIDAsync().subscribe((res) => {
      const result = res as BaseResult;
      if (result.BaseModel) {
        const membership = result.BaseModel as Membership;
        this.MembershipService.FormData = membership;
        this.profile = {
          employeeCode: membership.UserName || '',
          department: membership.CategoryHRMPhongBanName || '',
          position: membership.CategoryHRMChucDanhName || '',
          isOffice: membership.IsOffice === true,
          koreanName: membership.Display || '',
          vietnameseName: membership.Name || '',
          birthDate: this.toDateInput(membership.NgaySinh),
          email: membership.Email || '',
          address: membership.CCCDiaChi || membership.DiaChi || ''
        };
        this.OriginalProfile = { ...this.profile };
        this.photoPreview = membership.FileName || '';
        this.SignaturePreview = '';
      }
    }, () => { this.NotificationService.warn(environment.SaveNotSuccess); }, () => { this.MembershipService.IsShowLoading = false; });
  }

  private toDateInput(value: Date | string): string {
    if (!value) { return ''; }
    const date = new Date(value);
    if (Number.isNaN(date.getTime())) { return ''; }
    return new Date(date.getTime() - date.getTimezoneOffset() * 60000).toISOString().slice(0, 10);
  }

  onFileSelected(event: Event, type: 'photo' | 'signature'): void {
    const input = event.target as HTMLInputElement;
    const file = input.files && input.files.length ? input.files[0] : null;
    if (!file || !file.type.startsWith('image/')) { return; }
    if (type === 'photo') {
      this.PhotoFile = file;
      this.photoPreview = URL.createObjectURL(file);
      this.MembershipService.FormData.FileName = this.photoPreview;
    } else {
      this.SignatureFile = file;
      this.SignaturePreview = URL.createObjectURL(file);
    }
  }

  removeImage(type: 'photo' | 'signature'): void {
    if (type === 'photo') {
      this.PhotoFile = null;
      this.photoPreview = '';
      this.MembershipService.FormData.FileName = '';
    } else {
      this.SignatureFile = null;
      this.SignaturePreview = '';
    }
  }

  resetForm(): void {
    this.profile = { ...this.OriginalProfile };
    this.PhotoFile = null;
    this.SignatureFile = null;
    this.photoPreview = '';
    this.SignaturePreview = '';
    this.LoadProfile();
  }

  saveProfile(): void {
    const userID = Number(localStorage.getItem(environment.UserID));
    if (!userID) { this.NotificationService.warn('Không tìm thấy tài khoản đăng nhập.'); return; }
    const membership = this.MembershipService.FormData as Membership;
    membership.ID = userID;
    membership.UserName = this.profile.employeeCode;
    membership.Display = this.profile.koreanName;
    membership.Name = this.profile.vietnameseName;
    membership.NgaySinh = this.profile.birthDate ? new Date(this.profile.birthDate) : undefined;
    membership.Email = this.profile.email;
    membership.CCCDiaChi = this.profile.address;
    this.MembershipService.BaseParameter.ID = userID;
    this.MembershipService.BaseParameter.BaseModel = membership;
    const files: File[] = [];
    if (this.PhotoFile) { files.push(this.PhotoFile); }
    if (this.SignatureFile) { files.push(this.SignatureFile); }
    this.MembershipService.FileToUpload = files.length ? files as any : null;
    this.MembershipService.IsShowLoading = true;
    this.IsSaving = true;
    this.MembershipService.Save2026Async().subscribe((res) => {
      const result = res as BaseResult;
      if (result.BaseModel) { this.MembershipService.FormData = result.BaseModel as Membership; }
      this.PhotoFile = null;
      this.SignatureFile = null;
      this.OriginalProfile = { ...this.profile };
      this.NotificationService.warn(environment.SaveSuccess);
    }, () => { this.NotificationService.warn(environment.SaveNotSuccess); }, () => { this.MembershipService.IsShowLoading = false; this.IsSaving = false; });
  }
}
