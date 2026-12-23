import { Base } from "./Base.model";
import { HRMChamCongLichSuSummary } from "./HRMChamCongLichSuSummary.model";


export class BaseResult extends Base {
    StatusCode?: number;
    Message?: string;
    Note?: string;
    BaseModel?: Base;
    List?: Base[];
    ListID?: number[];
    ListFilter?: Base[];
    ListParent?: Base[];
    ListChild?: Base[];
    ListSummary?: HRMChamCongLichSuSummary[];
    List02?: Base[];
    List03?: Base[];
    SearchString?: string;
    Count?: number;
    TotalCount?: number;
    PageIndex?: number;
    PageSize?: number;
    Sum?: number;
    Count01?: number;
    Count02?: number;
    Count03?: number;
    Count04?: number;
    Count05?: number;
    Count06?: number;
    IsCheck?: boolean;
}
