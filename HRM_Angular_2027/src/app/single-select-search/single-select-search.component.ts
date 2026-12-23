import { Component, ElementRef, EventEmitter, Input, Output, ViewChild } from '@angular/core';
import { ConnectedPosition } from '@angular/cdk/overlay';
import { SingleSelectSearchOption } from './single-select-search-option.model';

@Component({
  selector: 'app-single-select-search',
  templateUrl: './single-select-search.component.html',
  styleUrls: ['./single-select-search.component.css'],
})
export class SingleSelectSearchComponent {
  @ViewChild('selectTrigger') SelectTrigger: ElementRef<HTMLElement>;
  @ViewChild('searchInput') SearchInput: ElementRef<HTMLInputElement>;

  @Input() Options: SingleSelectSearchOption[] = [];
  @Input() SelectedLabel = '';
  @Input() SearchEnabled = true;
  @Input() Value: string | number | null = null;
  @Input() Placeholder = 'Search';
  @Input() Disabled = false;
  @Input() Loading = false;
  @Input() ErrorMessage = '';
  @Input() EmptyMessage = '';
  @Input() LoadingText = '';
  @Input() RetryText = '';
  @Input() NoResultsText = '';

  @Output() ValueChange = new EventEmitter<string | number | null>();
  @Output() SearchChanged = new EventEmitter<string>();
  @Output() Retry = new EventEmitter<void>();
  @Output() Opened = new EventEmitter<void>();

  IsOpen = false;
  SearchText = '';
  ActiveIndex = -1;
  OverlayWidth = 0;

  readonly OverlayPositions: ConnectedPosition[] = [
    { originX: 'start', originY: 'bottom', overlayX: 'start', overlayY: 'top', offsetY: 4 },
    { originX: 'start', originY: 'top', overlayX: 'start', overlayY: 'bottom', offsetY: -4 },
  ];

  get SelectedOption(): SingleSelectSearchOption | undefined {
    return (this.Value !== null && this.Value !== undefined && this.Value !== '')
      ? (this.Options.find(option => option.Value === this.Value)
        || (this.SelectedLabel
        ? { Value: this.Value, Label: this.SelectedLabel }
        : undefined))
      : undefined;
  }

  Toggle(event: Event): void {
    event.stopPropagation();
    if (this.Disabled) return;
    if (this.IsOpen) {
      this.Close(true);
      return;
    }
    this.OverlayWidth = this.SelectTrigger?.nativeElement.getBoundingClientRect().width || 0;
    this.SearchText = '';
    this.ActiveIndex = -1;
    this.IsOpen = true;
    this.Opened.emit();
    if (!this.SearchEnabled) this.SearchChanged.emit('');
  }

  OnAttach(): void {
    Promise.resolve().then(() => this.SearchInput?.nativeElement.focus());
  }

  OnBackdropClick(): void {
    this.IsOpen = false;
    this.SearchText = '';
    this.SearchChanged.emit('');
    this.ActiveIndex = -1;
  }

  OnSearch(value: string): void {
    this.SearchText = value;
    this.ActiveIndex = -1;
    this.SearchChanged.emit(value);
  }

  Select(option: SingleSelectSearchOption): void {
    this.ValueChange.emit(option.Value);
    this.Close(true);
  }

  TrackOption(index: number, option: SingleSelectSearchOption): string {
    return `${typeof option.Value}:${String(option.Value)}`;
  }

  OnOptionClick(option: SingleSelectSearchOption, event: MouseEvent): void {
    if (event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey || event.altKey) return;
    this.Select(option);
  }

  Clear(event: Event): void {
    event.stopPropagation();
    if (this.Disabled) return;
    this.ValueChange.emit(null);
    this.SearchText = '';
    this.SearchChanged.emit('');
  }

  MoveActive(direction: number): void {
    if (!this.Options.length) return;
    const start = this.ActiveIndex < 0 ? (direction > 0 ? -1 : 0) : this.ActiveIndex;
    this.ActiveIndex = (start + direction + this.Options.length) % this.Options.length;
    const option = this.SearchInput?.nativeElement.closest('.singleSelectSearch-overlay')
      ?.querySelector<HTMLElement>(`[data-single-select-index="${this.ActiveIndex}"]`);
    option?.scrollIntoView({ block: 'nearest' });
  }

  OnSearchKeydown(event: KeyboardEvent): void {
    if (event.key === 'ArrowDown') {
      event.preventDefault();
      this.MoveActive(1);
    } else if (event.key === 'ArrowUp') {
      event.preventDefault();
      this.MoveActive(-1);
    } else if (event.key === 'Enter') {
      event.preventDefault();
      const option = this.Options[this.ActiveIndex];
      if (option) this.Select(option);
      else if (this.Options.length === 1) this.Select(this.Options[0]);
    } else if (event.key === 'Escape') {
      event.preventDefault();
      event.stopPropagation();
      this.Close(true);
    }
  }

  Close(returnFocus: boolean): void {
    this.IsOpen = false;
    this.ActiveIndex = -1;
    if (returnFocus) Promise.resolve().then(() => this.SelectTrigger?.nativeElement.focus());
  }
}
