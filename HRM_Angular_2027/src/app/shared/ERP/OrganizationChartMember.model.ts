import { Membership } from './Membership.model';

export class OrganizationChartMember extends Membership {
  LocalizedDepartmentName?: string;
}

export class OrganizationChartNode extends Membership {
  LocalizedDepartmentName?: string;
  CategoryHRMPhongBanNameEnglish?: string;
  CategoryHRMPhongBanNameKorean?: string;
  NameKorean?: string;
  DepartmentKorean?: string;
  CategoryHRMChucDanhName?: string;
  CategoryPositionName?: string;
  PositionKorean?: string;
  Rank?: string;
  RankKorean?: string;
  LevelDescription?: string;
  LevelCode?: string;
  LevelName?: string;
  LevelDisplay?: string;
  LocalizedLevelName?: string;
  LevelSortOrder?: number;
  LevelActive?: boolean;
}
