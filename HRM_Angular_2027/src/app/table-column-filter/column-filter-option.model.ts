export type ColumnFilterValue = string | number;

export interface ColumnFilterOption {
  value: ColumnFilterValue;
  label: string;
  keywords?: string;
}

export interface ColumnFilterOptionToggle {
  option: ColumnFilterOption;
  checked: boolean;
}
