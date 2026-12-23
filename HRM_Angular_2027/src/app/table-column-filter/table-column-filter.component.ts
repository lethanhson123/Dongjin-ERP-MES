import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { ConnectedPosition } from '@angular/cdk/overlay';
import {
  ColumnFilterOption,
  ColumnFilterValue,
  ColumnFilterOptionToggle,
} from './column-filter-option.model';
import { MultiSelectSearchComponent } from './multi-select-search/multi-select-search.component';

@Component({
  selector: 'app-table-column-filter',
  templateUrl: './table-column-filter.component.html',
  styleUrls: ['./table-column-filter.component.css'],
})
export class TableColumnFilterComponent {
  @ViewChild('filterTrigger') FilterTrigger: ElementRef<HTMLButtonElement>;
  @ViewChild(MultiSelectSearchComponent) SearchPanel: MultiSelectSearchComponent;

  @Input() Options: ColumnFilterOption[] = [];
  @Input() SelectedOptions: ColumnFilterOption[] = [];
  @Input() SearchText = '';
  @Input() RemoteSearch = false;
  @Input() Loading = false;
  @Input() ErrorMessage = '';
  @Input() HasMore = false;
  @Input() HasActiveFilter = false;
  @Input() AriaLabel = 'common.columnFilter.open';

  @Output() Applied = new EventEmitter<ColumnFilterValue[]>();
  @Output() SearchChanged = new EventEmitter<string>();
  @Output() LoadMore = new EventEmitter<void>();
  @Output() Retry = new EventEmitter<void>();

  IsOpen = false;
  DraftOptions: ColumnFilterOption[] = [];

  readonly OverlayPositions: ConnectedPosition[] = [
    {
      originX: 'end',
      originY: 'bottom',
      overlayX: 'end',
      overlayY: 'top',
      offsetY: 4,
    },
    {
      originX: 'end',
      originY: 'top',
      overlayX: 'end',
      overlayY: 'bottom',
      offsetY: -4,
    },
  ];

  TogglePanel(event: Event): void {
    event.stopPropagation();
    if (this.IsOpen) {
      this.ClosePanel();
      return;
    }

    this.DraftOptions = this.CloneOptions(this.SelectedOptions);
    this.IsOpen = true;
  }

  ClosePanel(): void {
    this.IsOpen = false;
    this.DraftOptions = this.CloneOptions(this.SelectedOptions);
    this.FilterTrigger?.nativeElement.focus();
  }

  FocusSearch(): void {
    Promise.resolve().then(() => this.SearchPanel?.FocusSearch());
  }

  ApplyRequested(): void {
    if (this.HasSelectionChanged()) {
      this.Applied.emit(this.DraftOptions.map(option => option.value));
    }

    this.ClosePanel();
  }

  ToggleDraftOption(toggle: ColumnFilterOptionToggle): void {
    const optionKey = this.GetOptionKey(toggle.option.value);
    const optionsByKey = new Map<string, ColumnFilterOption>();
    this.DraftOptions.forEach(option => optionsByKey.set(this.GetOptionKey(option.value), option));
    if (toggle.checked) {
      optionsByKey.set(optionKey, { ...toggle.option });
    } else {
      optionsByKey.delete(optionKey);
    }
    this.DraftOptions = Array.from(optionsByKey.values());
  }

  private CloneOptions(options: ColumnFilterOption[]): ColumnFilterOption[] {
    const uniqueOptions = new Map<string, ColumnFilterOption>();
    (options || []).forEach(option => {
      const optionKey = this.GetOptionKey(option.value);
      if (!uniqueOptions.has(optionKey)) {
        uniqueOptions.set(optionKey, { ...option });
      }
    });
    return Array.from(uniqueOptions.values());
  }

  private HasSelectionChanged(): boolean {
    const appliedKeys = new Set((this.SelectedOptions || [])
      .map(option => this.GetOptionKey(option.value)));
    return appliedKeys.size !== this.DraftOptions.length
      || this.DraftOptions.some(option => !appliedKeys.has(this.GetOptionKey(option.value)));
  }

  private GetOptionKey(value: ColumnFilterValue): string {
    return `${typeof value}:${String(value)}`;
  }
}
