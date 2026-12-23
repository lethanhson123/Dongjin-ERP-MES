import {
  Component,
  OnInit,
  Inject,
  ElementRef,
  ViewChild,
  Renderer2,
} from '@angular/core';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

@Component({
  selector: 'app-membership',
  templateUrl: './membership.component.html',
  styleUrls: ['./membership.component.css'],
})
export class MembershipComponent implements OnInit {
  OldPasswordIsActive: boolean = true;
  NewPasswordIsActive: boolean = true;
  ConfirmPasswordIsActive: boolean = true;

  CurrentUserName: string = '';
  CurrentFullName: string = '';

  PasswordModel = {
    OldPassword: '',
    NewPassword: '',
    ConfirmPassword: '',
  };

  ErrorMessage: string = '';

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    private Renderer: Renderer2,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,

    public MembershipService: MembershipService,
  ) {
    this.LoadCurrentUser();
  }

  ngOnInit(): void {}

  LoadCurrentUser() {
    this.CurrentUserName = localStorage.getItem(environment.UserName) || '';
    this.CurrentFullName = localStorage.getItem(environment.FullName) || '';
  }

  ToggleOldPassword() {
    this.OldPasswordIsActive = !this.OldPasswordIsActive;
  }

  ToggleNewPassword() {
    this.NewPasswordIsActive = !this.NewPasswordIsActive;
  }

  ToggleConfirmPassword() {
    this.ConfirmPasswordIsActive = !this.ConfirmPasswordIsActive;
  }

  ValidateClient(): boolean {
    this.ErrorMessage = '';

    if (!this.PasswordModel.OldPassword || this.PasswordModel.OldPassword.trim() === '') {
      this.ErrorMessage = 'Vui lòng nhập mật khẩu hiện tại.\n현재 비밀번호를 입력해 주세요.';
      return false;
    }

    if (!this.PasswordModel.NewPassword || this.PasswordModel.NewPassword.trim() === '') {
      this.ErrorMessage = 'Vui lòng nhập mật khẩu mới.\n새 비밀번호를 입력해 주세요.';
      return false;
    }

    if (!this.PasswordModel.ConfirmPassword || this.PasswordModel.ConfirmPassword.trim() === '') {
      this.ErrorMessage = 'Vui lòng xác nhận mật khẩu mới.\n새 비밀번호를 확인해 주세요.';
      return false;
    }

    const newPassword = this.PasswordModel.NewPassword.trim();
    const confirmPassword = this.PasswordModel.ConfirmPassword.trim();
    const oldPassword = this.PasswordModel.OldPassword.trim();

    if (newPassword !== confirmPassword) {
      this.ErrorMessage = 'Mật khẩu mới và xác nhận mật khẩu không khớp.\n새 비밀번호와 확인 비밀번호가 일치하지 않습니다.';
      return false;
    }

    if (newPassword === oldPassword) {
      this.ErrorMessage = 'Mật khẩu mới không được trùng mật khẩu cũ.\n새 비밀번호는 현재 비밀번호와 달라야 합니다.';
      return false;
    }

    const hasUpper = /[A-Z]/.test(newPassword);
    const hasLower = /[a-z]/.test(newPassword);
    const hasNumber = /\d/.test(newPassword);
    if (newPassword.length < 8 || !hasUpper || !hasLower || !hasNumber) {
      this.ErrorMessage = 'Mật khẩu phải từ 8 ký tự trở lên, gồm chữ hoa, chữ thường và chữ số.\n비밀번호는 8자 이상이며 대문자, 소문자 및 숫자를 포함해야 합니다.';
      return false;
    }

    return true;
  }

  Save() {
    if (!this.ValidateClient()) {
      return;
    }

    this.MembershipService.IsShowLoading = true;
    this.MembershipService.ChangePasswordAsync({
      OldPassword: this.PasswordModel.OldPassword.trim(),
      NewPassword: this.PasswordModel.NewPassword.trim(),
      ConfirmPassword: this.PasswordModel.ConfirmPassword.trim(),
    }).subscribe(
      (res: any) => {
        const result = res as BaseResult;
        if (result && result.StatusCode === 200) {
          this.NotificationService.success(result.Message || 'Đổi mật khẩu thành công / 비밀번호 변경 완료.');
          this.Logout();
        } else {
          let message = result && result.Message
            ? result.Message
            : 'Không thể đổi mật khẩu. Vui lòng thử lại.\n비밀번호를 변경할 수 없습니다. 다시 시도해 주세요.';
          if (result && result.StatusCode !== undefined && result.StatusCode >= 500) {
            message = 'Không thể đổi mật khẩu do lỗi hệ thống. Vui lòng thử lại.\n시스템 오류로 비밀번호를 변경할 수 없습니다. 다시 시도해 주세요.';
          }
          this.ErrorMessage = message;
        }
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }

  Logout() {
    localStorage.setItem(environment.Token, environment.InitializationString);
    localStorage.setItem(environment.UserID, environment.InitializationString);
    localStorage.setItem(environment.MembershipID, environment.InitializationString);
    localStorage.setItem(environment.UserName, environment.InitializationString);
    localStorage.setItem(environment.FullName, environment.InitializationString);
    localStorage.setItem(environment.FileName, environment.InitializationString);
    const url = window.location.origin + '/#/' + environment.Homepage;
    window.location.href = url;
  }
}
