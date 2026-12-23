import { Component, OnInit } from '@angular/core';
import { environment } from 'src/environments/environment';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { OrganizationChartNode } from 'src/app/shared/ERP/OrganizationChartMember.model';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { LanguageService } from 'src/app/shared/Language.service';

export type OrgNodeType = 'ceo' | 'leader' | 'exec' | 'dept' | 'team' | 'group';

interface OrganizationHierarchyMembership extends OrganizationChartNode {
  MembershipName?: string;
  MembershipCode?: string;
  CategoryHRMPhongBanName01?: string;
  CategoryPositionName01?: string;
  CategoryPositionName02?: string;
  CategoryPositionName03?: string;
  Mission?: string;
  Mission01?: string;
  Mission02?: string;
  Mission03?: string;
  Children?: OrganizationHierarchyMembership[];
}

export interface OrgTreeNode {
  node: OrganizationHierarchyMembership;
  depth: number;
  type: OrgNodeType;
  children: OrgTreeNode[];
  /** Số nhân sự của khối + toàn bộ khối con. */
  memberCount: number;
  englishName: string;
  unlinked: boolean;
}

@Component({
  selector: 'app-organization-hierarchy',
  templateUrl: './organization-hierarchy.component.html',
  styleUrls: ['./organization-hierarchy.component.css']
})
export class OrganizationHierarchyComponent implements OnInit {
  expandedNodeIds = new Set<number>();
  hasLoaded = false;
  loadError = false;
  treeRoots: OrgTreeNode[] = [];

  /** Nhãn loại khối, tách riêng để thay bằng i18n sau. */
  readonly typeLabels: Record<OrgNodeType, string> = {
    ceo: 'Giám đốc',
    leader: 'Công ty',
    exec: 'Điều hành',
    dept: 'Phòng ban',
    team: 'Nhóm',
    group: 'Tổ'
  };

  constructor(
    public MembershipService: MembershipService,
    public CompanyService: CompanyService,
    public LanguageService: LanguageService
  ) {}

  ngOnInit(): void {
    this.loadCompanies();
  }

  loadCompanies(): void {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = ((res as BaseResult).List || [])
          .sort((a, b) => a.SortOrder - b.SortOrder);
        if (this.CompanyService.ListFilter.length) {
          const currentCompanyId = Number(this.MembershipService.BaseParameter.CompanyID);
          const hasCurrentCompany = this.CompanyService.ListFilter.some(item => item.ID === currentCompanyId);
          this.MembershipService.BaseParameter.CompanyID = hasCurrentCompany
            ? currentCompanyId
            : this.CompanyService.ListFilter[0].ID;
          this.loadOrganization();
        } else {
          this.MembershipService.List = [];
          this.treeRoots = [];
          this.expandedNodeIds.clear();
          this.loadError = false;
          this.hasLoaded = true;
        }
      },
      () => {
        this.MembershipService.List = [];
        this.treeRoots = [];
        this.expandedNodeIds.clear();
        this.loadError = true;
        this.hasLoaded = true;
      }
    );
  }

  loadOrganization(): void {
    this.loadError = false;
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.BaseParameter.Language = this.LanguageService.Language;
    this.MembershipService.BaseParameter.CompanyID = Number(this.MembershipService.BaseParameter.CompanyID || 0);
    this.MembershipService.GetOrganizationChartNodesAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        this.MembershipService.List = ((result.List || []) as OrganizationChartNode[]).map(item => this.mapOrganizationNode(item));
        this.buildTree();
        this.expandAll();
        this.hasLoaded = true;
      },
      () => {
        this.MembershipService.List = [];
        this.treeRoots = [];
        this.expandedNodeIds.clear();
        this.loadError = true;
        this.hasLoaded = true;
      },
      () => {
        this.MembershipService.IsShowLoading = false;
      }
    );
  }

  onCompanyChange(): void {
    this.loadOrganization();
  }

  get nodes(): OrganizationHierarchyMembership[] {
    return (this.MembershipService.List || []) as OrganizationHierarchyMembership[];
  }

  /** Node gốc là Membership chưa có quản lý trực tiếp hợp lệ trong danh sách hiện tại. */
  get roots(): OrganizationHierarchyMembership[] {
    const ids = new Set(this.nodes.map(node => node.ID));
    return this.nodes
      .filter(node => !node.DirectManagerMembershipID || !ids.has(node.DirectManagerMembershipID))
      .sort(this.compareSortOrder);
  }

  isExpanded(item: OrgTreeNode): boolean {
    return this.expandedNodeIds.has(item.node.ID);
  }

  toggleNode(item: OrgTreeNode): void {
    if (this.isExpanded(item)) {
      this.expandedNodeIds.delete(item.node.ID);
    } else {
      this.expandedNodeIds.add(item.node.ID);
    }
  }

  expandAll(): void {
    this.expandedNodeIds = new Set(
      this.flattenTreeNodes(this.treeRoots)
        .filter(item => item.children.length)
        .map(item => item.node.ID)
    );
  }

  collapseAll(): void {
    this.expandedNodeIds.clear();
  }

  hasMember(node: OrganizationHierarchyMembership): boolean {
    return !!(node.MembershipName || node.Name);
  }

  memberPosition(node: OrganizationHierarchyMembership): string {
    return node.CategoryHRMChucDanhName || node.CategoryPositionName || 'Chưa có chức vụ';
  }

  memberPositionSub(node: OrganizationHierarchyMembership): string {
    return this.secondaryText(this.memberPosition(node), node.CategoryPositionName, node.PositionKorean);
  }

  memberRank(node: OrganizationHierarchyMembership): string {
    return node.LevelName || node.LevelCode || 'Chưa có cấp bậc';
  }

  memberRankSub(node: OrganizationHierarchyMembership): string {
    return this.secondaryText(this.memberRank(node), node.LevelDescription);
  }

  memberNameSub(node: OrganizationHierarchyMembership): string {
    return this.secondaryText(node.Name || '', node.NameKorean || '');
  }

  departmentNameSub(node: OrganizationHierarchyMembership): string {
    return node.CategoryHRMPhongBanNameEnglish || '';
  }

  isUnlinked(item: OrgTreeNode): boolean {
    return item.unlinked;
  }

  private compareSortOrder = (a: OrganizationHierarchyMembership, b: OrganizationHierarchyMembership): number =>
    ((a.LevelSortOrder as number) || a.SortOrder || 0) - ((b.LevelSortOrder as number) || b.SortOrder || 0);

  /** Bản dịch phụ (EN/KR) khi khác giá trị đang hiển thị. */
  private secondaryText(primary: string, ...candidates: string[]): string {
    return candidates.find(value => !!value && value !== primary) || '';
  }

  private flattenTreeNodes(items: OrgTreeNode[]): OrgTreeNode[] {
    return items.reduce<OrgTreeNode[]>(
      (all, item) => all.concat(item, this.flattenTreeNodes(item.children)), []
    );
  }

  private isMemberNode(node: OrganizationHierarchyMembership): boolean {
    const levelCode = String(node.LevelCode || '').toLocaleUpperCase();
    return levelCode === 'MEMBER';
  }

  private mapOrganizationNode(item: OrganizationChartNode): OrganizationHierarchyMembership {
    return {
      ...item,
      MembershipName: item.Name,
      MembershipCode: item.UserName,
      CategoryHRMPhongBanName: item.CategoryHRMPhongBanNameKorean || '',
      CategoryHRMPhongBanName01: item.CategoryHRMPhongBanNameEnglish || '',
      CategoryHRMPhongBanNameEnglish: item.CategoryHRMPhongBanNameEnglish || '',
      CategoryPositionName01: item.PositionKorean
    } as OrganizationHierarchyMembership;
  }

  private buildTree(): void {
    const nodes = this.nodes;
    const nodeIDs = new Set(nodes.map(node => node.ID));
    const childrenByManager = new Map<number, OrganizationHierarchyMembership[]>();
    nodes.forEach(node => {
      const managerID = node.DirectManagerMembershipID;
      if (!managerID || !nodeIDs.has(managerID)) return;
      if (!childrenByManager.has(managerID)) childrenByManager.set(managerID, []);
      childrenByManager.get(managerID)!.push(node);
    });
    childrenByManager.forEach(list => list.sort(this.compareSortOrder));

    const roots = nodes
      .filter(node => !node.DirectManagerMembershipID || !nodeIDs.has(node.DirectManagerMembershipID))
      .sort(this.compareSortOrder);
    const placed = new Set<number>();
    this.treeRoots = roots.map(root => {
      const item = this.buildTreeNode(root, 0, node => childrenByManager.get(node.ID) || [], new Set<number>(), placed);
      item.unlinked = !!root.DirectManagerMembershipID && !nodeIDs.has(root.DirectManagerMembershipID);
      return item;
    });

    nodes.filter(node => !placed.has(node.ID))
      .sort(this.compareSortOrder)
      .forEach(node => {
        const item = this.buildTreeNode(node, 0, current => childrenByManager.get(current.ID) || [], new Set<number>(), placed);
        item.unlinked = true;
        this.treeRoots.push(item);
      });
  }

  private buildTreeNode(
    node: OrganizationHierarchyMembership,
    depth: number,
    childrenOf: (node: OrganizationHierarchyMembership) => OrganizationHierarchyMembership[],
    ancestors: Set<number>,
    placed: Set<number> = new Set<number>()
  ): OrgTreeNode {
    const nextAncestors = new Set(ancestors);
    nextAncestors.add(node.ID);
    placed.add(node.ID);
    const children = childrenOf(node)
      .filter(child => !nextAncestors.has(child.ID) && !placed.has(child.ID))
      .sort(this.compareSortOrder)
      .map(child => this.buildTreeNode(child, depth + 1, childrenOf, nextAncestors, placed));
    const ownMembers = this.isMemberNode(node) ? 1 : 0;
    return {
      node,
      depth,
      type: this.resolveNodeType(node, depth),
      children,
      memberCount: ownMembers + children.reduce((total, child) => total + child.memberCount, 0),
      englishName: this.resolveEnglishName(node),
      unlinked: false
    };
  }

  /** Loại khối suy ra từ chức vụ; không khớp thì dựa vào cấp (giống thứ tự legacy). */
  private resolveNodeType(node: OrganizationHierarchyMembership, depth: number): OrgNodeType {
    const levelCode = String(node.LevelCode || '').toLocaleUpperCase();
    if (levelCode === 'CEO') return 'ceo';
    if (levelCode === 'COMPANY_LEADER') return 'leader';
    if (levelCode === 'EXECUTIVE') return 'exec';
    if (levelCode === 'DEPT_HEAD') return 'dept';
    if (levelCode === 'TEAM_LEADER') return 'team';
    if (levelCode === 'MEMBER') return 'group';
    const position = [
      node.CategoryHRMChucDanhName,
      node.CategoryPositionName,
      node.CategoryPositionName01,
      node.CategoryPositionName02,
      node.CategoryPositionName03,
      node.LevelCode
    ].filter(Boolean).join(' ').toLocaleLowerCase();
    if (/giám đốc điều hành|gđ phụ trách|điều hành|executive/.test(position)) return 'exec';
    if (/trưởng phòng|trưởng bộ phận|trưởng ban|department head/.test(position)) return 'dept';
    if (/trưởng nhóm|nhóm trưởng|team leader/.test(position)) return 'team';
    if (/trưởng tổ|tổ trưởng|group leader/.test(position)) return 'group';
    const depthTypes: OrgNodeType[] = ['ceo', 'leader', 'exec', 'dept', 'team', 'group'];
    return depthTypes[Math.min(Math.max(depth, 0), depthTypes.length - 1)];
  }

  private resolveEnglishName(node: OrganizationHierarchyMembership): string {
    const english = node.CategoryHRMPhongBanNameEnglish;
    return english && english !== node.CategoryHRMPhongBanName ? english : '';
  }

}
