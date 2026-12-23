export interface BOMCuttingListConvertL1Suggestion {
    L1ID: number;
    L1Code: string;
    WireCount: number;
    Delta: number;
    AbsDelta: number;
    IsMatchPrefix8: boolean;
}

export interface BOMCuttingListConvertFileSuggestionResult {
    NewPartNo: string;
    NewWireCount: number;
    Suggestions: BOMCuttingListConvertL1Suggestion[];
}
