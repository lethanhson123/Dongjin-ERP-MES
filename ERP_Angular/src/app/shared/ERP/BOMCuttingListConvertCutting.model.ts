import { Base } from "./Base.model";

export class BOMCuttingListConvertCutting extends Base {
    BOMCuttingListConvertFileID?: number;

    Project?: string;
    Item?: string;
    Group?: string;
    Step1?: string;
    Step2?: string;
    Step3?: string;
    Step4?: string;
    Quantity?: number;
    BundleSize?: number;
    LeadNo?: string;
    CombinationLeadNo?: string;
    T1Dir?: string;
    T1No?: string;
    T1Auto?: string;
    T2Dir?: string;
    T2No?: string;
    T2Auto?: string;
    WLink?: string;
    Term1?: string;
    REF1?: string;
    CCH1?: number;
    CCW1?: number;
    ICH1?: number;
    ICW1?: number;
    SS1?: string;
    Tube1?: string;
    Strip1?: number;
    WPartNo?: string;
    WRNo?: string;
    Wire?: string;
    Diameter?: number;
    Color?: string;
    Length?: number;
    Term2?: string;
    REF2?: string;
    CCH2?: number;
    CCW2?: number;
    ICH2?: number;
    ICW2?: number;
    SS2?: string;
    Tube2?: string;
    Tape?: string;
    Strip2?: number;
}
