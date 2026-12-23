import { Base } from "./Base.model";

export class Membership extends Base{
  CategoryHRMPhongBanID?: number;
  CategoryHRMPhongBanName?: string;
  CategoryHRMCapDoToChucID?: number | null;
  DirectManagerMembershipID?: number | null;
  UserName?: string;
}


