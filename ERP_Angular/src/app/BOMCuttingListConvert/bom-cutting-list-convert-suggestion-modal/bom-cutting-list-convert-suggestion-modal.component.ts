import { Component, Inject } from '@angular/core';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { BOMCuttingListConvertFileSuggestionResult, BOMCuttingListConvertL1Suggestion } from 'src/app/shared/ERP/BOMCuttingListConvertFileSuggestion.model';

@Component({
  selector: 'app-bom-cutting-list-convert-suggestion-modal',
  templateUrl: './bom-cutting-list-convert-suggestion-modal.component.html',
  styleUrls: ['./bom-cutting-list-convert-suggestion-modal.component.css']
})
export class BOMCuttingListConvertSuggestionModalComponent {
  suggestionResult: BOMCuttingListConvertFileSuggestionResult;

  constructor(
    public dialogRef: MatDialogRef<BOMCuttingListConvertSuggestionModalComponent>,
    @Inject(MAT_DIALOG_DATA) data: BOMCuttingListConvertFileSuggestionResult
  ) {
    this.suggestionResult = data || {
      NewPartNo: '',
      NewWireCount: 0,
      Suggestions: []
    };
  }

  selectSuggestion(suggestion: BOMCuttingListConvertL1Suggestion): void {
    this.dialogRef.close(suggestion);
  }

  close(): void {
    this.dialogRef.close();
  }
}
