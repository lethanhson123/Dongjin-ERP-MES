import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { BOMCuttingListCompareCustomSuffix } from 'src/app/shared/ERP/BOMCuttingListCompareSuffixOption.model';

@Component({
  selector: 'app-bom-cutting-list-convert-compare-suffix-modal',
  templateUrl: './bom-cutting-list-convert-compare-suffix-modal.component.html',
  styleUrls: ['./bom-cutting-list-convert-compare-suffix-modal.component.css']
})
export class BOMCuttingListConvertCompareSuffixModalComponent {
  Project: string = '';
  Item: string = '';
  Group: string = '';
  Suffix: string = '';
  ErrorMessage: string = '';

  constructor(
    public dialogRef: MatDialogRef<BOMCuttingListConvertCompareSuffixModalComponent>,
    @Inject(MAT_DIALOG_DATA) data: BOMCuttingListCompareCustomSuffix | null
  ) {
    if (data) {
      this.Project = data.Project || '';
      this.Item = data.Item || '';
      this.Group = data.Group || '';
      this.Suffix = data.Suffix || '';
    }
  }

  Save(): void {
    const value: BOMCuttingListCompareCustomSuffix = {
      Project: this.Project.trim(),
      Item: this.Item.trim(),
      Group: this.Group.trim(),
      Suffix: this.Suffix.trim()
    };

    if (!value.Project || !value.Item || !value.Suffix) {
      this.ErrorMessage = 'Project, Item và Suffix là bắt buộc.';
      return;
    }

    this.dialogRef.close(value);
  }

  Close(): void {
    this.dialogRef.close();
  }
}
