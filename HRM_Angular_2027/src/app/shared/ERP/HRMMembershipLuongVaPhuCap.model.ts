import { Base } from './Base.model';

export class HRMMembershipLuongVaPhuCap extends Base {
  MembershipCode?: string;
  MembershipName?: string;
  Date?: Date;
  CategoryHRMLuongvaPhucapID?: number;
  CategoryHRMLuongvaPhucapName?: string;
  CategoryHRMLuongvaPhucapPrice?: number;
  CategoryHRMLuongvaPhucapQuantity?: number | null;
  isDefault?: boolean;
  isSaving?: boolean;
}
