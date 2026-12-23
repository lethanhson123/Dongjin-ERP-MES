import { Component, OnInit } from '@angular/core';
import { MatDialogRef } from '@angular/material/dialog';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipListService } from 'src/app/shared/ERP/MembershipList.service';

@Component({
  selector: 'app-member-ship-list-modal02',
  templateUrl: './member-ship-list-modal02.component.html',
  styleUrls: ['./member-ship-list-modal02.component.css']
})
export class MemberShipListModal02Component implements OnInit {

  FileName: string = environment.InitializationString;
  List: Membership[] | undefined;
  URLTemplate: string;

  get HasNewMembership(): boolean {
    return !!this.List && this.List.some(item => item.ID === 0);
  }

  constructor(
    public DialogRef: MatDialogRef<MemberShipListModal02Component>,
    public NotificationService: NotificationService,
    public MembershipService: MembershipListService,
  ) {
    this.URLTemplate = this.MembershipService.APIRootURL + 'Download/HRMTemplateNghiViec.xlsx';
  }

  ngOnInit(): void {
  }

  MembershipChange(event, files: FileList) {
    if (files && files.length > 0) {
      this.MembershipService.FileToUpload = files;
      this.MembershipService.BaseParameter.Event = event;
      this.FileName = files[0].name;
      this.MembershipRead();
    }
  }

  MembershipRead() {
    if (!this.MembershipService.FileToUpload || this.MembershipService.FileToUpload.length == 0) {
      this.NotificationService.warn('Vui lòng chọn file Excel | 엑셀 파일을 선택하세요');
      return;
    }
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.ReadNghiViecExcelToListAsync().subscribe(
      (res) => {
        this.MembershipService.BaseResult = res as BaseResult;
        this.List = (this.MembershipService.BaseResult.List as Membership[] || []).map(item => ({
          ...item,
          UserName: item.UserName?.trim(),
          Name: item.Name?.trim(),
          LyDoNghiViec: item.LyDoNghiViec?.trim(),
        }));
        if (this.HasNewMembership) {
          this.NotificationService.warn('Có nhân viên chưa có hồ sơ, hệ thống sẽ tạo khi lưu | 저장 시 신규 직원 계정을 생성합니다');
        }
        if (!this.List || this.List.length == 0) {
          this.NotificationService.warn('Không có dữ liệu | 데이터가 없습니다');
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

  MembershipListModal02Save() {
    if (!this.List || this.List.length == 0) {
      this.NotificationService.warn('Vui lòng đọc file Excel trước | 먼저 엑셀 파일을 읽어주세요');
      return;
    }
    if (this.HasNewMembership) {
      const companyID = Number(this.MembershipService.BaseParameter.CompanyID);
      if (!companyID || companyID <= 0) {
        this.NotificationService.warn('Vui lòng chọn công ty trước khi tạo nhân viên mới | 신규 직원을 생성하기 전에 회사를 선택하세요');
        return;
      }
      const missingNames = this.List.filter(item => item.ID === 0 && !item.Name?.trim());
      if (missingNames.length > 0) {
        this.NotificationService.warn('Nhân viên mới phải có tên | 신규 직원 이름은 필수입니다');
        return;
      }
      const newCount = this.List.filter(item => item.ID === 0).length;
      if (!window.confirm(`Có ${newCount} nhân viên chưa có hồ sơ. Khi lưu sẽ tạo hồ sơ mới và ghi nhận nghỉ việc. Bạn có muốn tiếp tục không?`)) {
        return;
      }
    }
    for (let i = 0; i < this.List.length; i++) {
      this.List[i].UserName = this.List[i].UserName?.trim();
      this.List[i].Name = this.List[i].Name?.trim();
      this.List[i].LyDoNghiViec = this.List[i].LyDoNghiViec?.trim();
      this.List[i].Active = false;
    }
    this.MembershipService.BaseParameter.List = this.List;
    this.MembershipService.BaseParameter.CompanyID = Number(localStorage.getItem(environment.CompanyID));
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.SaveNghiViecListAsync().subscribe(
      (res) => {
        this.NotificationService.warn(environment.SaveSuccess);
        this.DialogRef.close(true);
      },
      (err) => {
        this.NotificationService.warn(environment.SaveNotSuccess);
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      },
    );
  }

  MembershipListModal02Close() {
    this.DialogRef.close();
  }

}
