import { Base } from "./Base.model";

export class BaseResult extends Base {
    StatusCode?: number;
    Message?: string;
    Note?: string;
    BaseModel?: Base;
    List?: Base[];
    ListFilter?: Base[];
    ListParent?: Base[];
    ListChild?: Base[];
    List01?: Base[];
    List02?: Base[];
    List03?: Base[];
    List04?: Base[];
    List05?: Base[];    
    List06?: Base[];
    List07?: Base[];
    List08?: Base[];
    List09?: Base[];
    SearchString?: string;
    Count?: number;
    Sum?: number;
    IsCheck?: boolean;
    VisibleDateColumns?: number[];
    Count01?: number;
    Count02?: number;
    Count03?: number;
    Count04?: number;
    Count05?: number;
    Count06?: number;
    Count07?: number;
    Count08?: number;
    Count09?: number;
}
