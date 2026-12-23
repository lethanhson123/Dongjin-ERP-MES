import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

export interface BOMCuttingListConvertAlternativeSolutionModalData {
  Candidates: any[];
  SelectedCandidateKey?: string;
  GroupLabel?: string;
}

@Component({
  selector: 'app-bom-cutting-list-convert-alternative-solution-modal',
  templateUrl: './bom-cutting-list-convert-alternative-solution-modal.component.html',
  styleUrls: ['./bom-cutting-list-convert-alternative-solution-modal.component.css']
})
export class BOMCuttingListConvertAlternativeSolutionModalComponent {
  candidates: any[] = [];
  selectedCandidateKey: string = '';
  groupLabel: string = '';

  constructor(
    public dialogRef: MatDialogRef<BOMCuttingListConvertAlternativeSolutionModalComponent>,
    @Inject(MAT_DIALOG_DATA) data: BOMCuttingListConvertAlternativeSolutionModalData
  ) {
    this.candidates = data?.Candidates || [];
    this.selectedCandidateKey = data?.SelectedCandidateKey || '';
    this.groupLabel = data?.GroupLabel || '';
  }

  selectCandidate(candidate: any): void {
    this.dialogRef.close(candidate);
  }

  close(): void {
    this.dialogRef.close();
  }
}
