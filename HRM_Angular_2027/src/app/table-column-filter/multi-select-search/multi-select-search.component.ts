import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import {
  ColumnFilterOption,
  ColumnFilterOptionToggle,
} from '../column-filter-option.model';

@Component({
  selector: 'app-multi-select-search',
  templateUrl: './multi-select-search.component.html',
  styleUrls: ['./multi-select-search.component.css'],
})
export class MultiSelectSearchComponent {
  @ViewChild('searchInput') SearchInput: ElementRef<HTMLInputElement>;

  @Input() Options: ColumnFilterOption[] = [];
  @Input() SelectedOptions: ColumnFilterOption[] = [];
  @Input() SearchText = '';
  @Input() RemoteSearch = false;
  @Input() Loading = false;
  @Input() ErrorMessage = '';
  @Input() HasMore = false;

  LocalSearchText = '';

  @Output() SearchChanged = new EventEmitter<string>();
  @Output() OptionToggled = new EventEmitter<ColumnFilterOptionToggle>();
  @Output() LoadMore = new EventEmitter<void>();
  @Output() Retry = new EventEmitter<void>();
  @Output() ApplyRequested = new EventEmitter<void>();
  @Output() ClearRequested = new EventEmitter<void>();

  get VisibleOptions(): ColumnFilterOption[] {
    const options = this.GetUniqueOptions(this.Options);
    const searchText = this.RemoteSearch ? '' : this.LocalSearchText.trim().toLocaleLowerCase();
    return searchText
      ? options.filter(option =>
        `${option.label} ${option.keywords || ''}`.toLocaleLowerCase().includes(searchText))
      : options;
  }

  HandleSearchChange(searchText: string): void {
    if (this.RemoteSearch) {
      this.SearchChanged.emit(searchText);
    } else {
      this.LocalSearchText = searchText;
    }
  }

  FocusSearch(): void {
    this.SearchInput?.nativeElement.focus();
  }

  IsSelected(option: ColumnFilterOption): boolean {
    return this.SelectedOptions.some(selectedOption => selectedOption.value === option.value);
  }

  private GetUniqueOptions(options: ColumnFilterOption[]): ColumnFilterOption[] {
    const uniqueOptions = new Map<string, ColumnFilterOption>();
    (options || []).forEach(option => {
      const optionKey = `${typeof option.value}:${String(option.value)}`;
      if (!uniqueOptions.has(optionKey)) {
        uniqueOptions.set(optionKey, option);
      }
    });
    return Array.from(uniqueOptions.values());
  }
}
