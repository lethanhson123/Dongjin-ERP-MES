export interface BOMCuttingListCompareSuffixOption {
  ID: number;
  Suffix: string;
  Project: string | null;
  Item: string | null;
  Group: string | null;
  DisplayLabel: string;
}

export interface BOMCuttingListCompareCustomSuffix {
  Project: string;
  Item: string;
  Group: string;
  Suffix: string;
}
