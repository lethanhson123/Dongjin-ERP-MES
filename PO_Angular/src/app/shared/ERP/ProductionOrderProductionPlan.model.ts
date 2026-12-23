import { Base } from "./Base.model";

export class ProductionOrderProductionPlan extends Base{


}

export interface ProductionOrderPreviewDialogData {
  SelectedProductionPlans: {
    ID: number;
    FinishGoods: string;
    ECN: string;
    BOMID: number | null;
    BOMECNVersion: string | null;
    DateQuantityGAP: { Date: string | Date; QuantityGAP: number }[];
  }[];
}


