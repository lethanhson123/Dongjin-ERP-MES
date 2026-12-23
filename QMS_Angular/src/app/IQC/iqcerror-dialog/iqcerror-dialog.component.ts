import { Component, OnInit, ViewChild } from '@angular/core';
import { MatDialog, MatDialogConfig, MatDialogRef, MAT_DIALOG_DATA } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

@Component({
  selector: 'app-iqcerror-dialog',
  templateUrl: './iqcerror-dialog.component.html',
  styleUrls: ['./iqcerror-dialog.component.css'],
})
export class IQCErrorDialogComponent implements OnInit {
  constructor(
    public Dialog: MatDialog,
    public DialogRef: MatDialogRef<IQCErrorDialogComponent>,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
  ) {}
  ngOnInit(): void {}
  ngAfterViewInit() {}
  Close() {
    this.DialogRef.close();
  }
}
