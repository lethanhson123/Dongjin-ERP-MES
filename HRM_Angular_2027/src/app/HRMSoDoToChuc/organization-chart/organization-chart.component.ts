import { Component, ElementRef, HostListener, OnDestroy, OnInit, ViewChild } from '@angular/core';
import { Subscription } from 'rxjs';
import { environment } from 'src/environments/environment';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';
import { OrganizationChartNode } from 'src/app/shared/ERP/OrganizationChartMember.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';
import { CompanyService } from 'src/app/shared/ERP/Company.service';
import { LanguageService } from 'src/app/shared/Language.service';

type OrgNodeType = 'ceo' | 'leader' | 'exec' | 'dept' | 'team' | 'group' | 'member';
type OrgLinkState = 'root' | 'linked' | 'missing-manager' | 'cycle' | 'member-group';

// Một dòng nhân sự cấp MEMBER hiển thị bên trong card quản lý thay vì card riêng.
interface OrgMemberRow {
  name: string;
  nameSub: string;
  position: string;
  positionSub: string;
  role: string;
  roleSub: string;
}

interface OrgChartItem {
  node: OrganizationChartNode;
  type: OrgNodeType;
  depth: number;
  children: OrgChartItem[];
  x: number;
  y: number;
  width: number;
  height: number;
  subtreeWidth: number;
  memberCount: number;
  name: string;
  nameSub: string;
  deptName: string;
  englishName: string;
  position: string;
  positionSub: string;
  rank: string;
  rankSub: string;
  levelHidden: boolean;
  linkState: OrgLinkState;
  linkLabel: string;
  unlinked: boolean;
  members: OrgMemberRow[];
  isMemberGroup: boolean;
}

@Component({
  selector: 'app-organization-chart',
  templateUrl: './organization-chart.component.html',
  styleUrls: ['./organization-chart.component.css']
})
export class OrganizationChartComponent implements OnInit, OnDestroy {
  @ViewChild('chartCanvas') chartCanvasRef: ElementRef;
  @ViewChild('chartViewport') chartViewportRef: ElementRef;
  hasLoaded = false;
  nodes: OrganizationChartNode[] = [];
  private languageSubscription?: Subscription;
  treeRoots: OrgChartItem[] = [];
  flatNodes: OrgChartItem[] = [];
  links: { d: string }[] = [];
  canvasWidth = 0;
  canvasHeight = 0;
  scale = 1;
  draggingItem: OrgChartItem | null = null;
  resizingItem: OrgChartItem | null = null;
  private resizeStartX = 0;
  private resizeStartY = 0;
  private resizeStartWidth = 0;
  private resizeStartHeight = 0;
  private readonly minNodeWidth = 220;
  private readonly minNodeHeight = 100;
  private readonly fitPadding = 24;
  private readonly minFitScale = 0.05;
  private readonly minZoomScale = 0.01;
  private readonly maxZoomScale = 2;
  private readonly zoomStep = 1.1;
  isPanning = false;
  private panStartX = 0;
  private panStartY = 0;
  private panStartScrollLeft = 0;
  private panStartScrollTop = 0;
  private dragOffsetX = 0;
  private dragOffsetY = 0;
  private readonly nodeWidth = 390;
  private readonly nodeHeight = 140;
  private readonly horizontalGap = 48;
  private readonly verticalGap = 80;
  private readonly canvasPadding = 60;
  private readonly memberRowHeight = 42;
  private readonly memberPanelHeaderHeight = 34;
  private readonly memberPanelBorderHeight = 2;
  private readonly maxVisibleMemberRows = 5;
  private levelTops: number[] = [];

  constructor(
    public MembershipService: MembershipService,
    public CompanyService: CompanyService,
    public LanguageService: LanguageService
  ) {}

  ngOnInit(): void {
    this.languageSubscription = this.LanguageService.OnLanguageChange.subscribe(() => {
      if (!this.companyID) return;
      this.loadOrganization();
    });
    this.loadCompanies();
  }

  ngOnDestroy(): void {
    this.languageSubscription?.unsubscribe();
  }

  get companyID(): number {
    return Number(this.MembershipService.BaseParameter.CompanyID || 0);
  }

  loadCompanies(): void {
    this.CompanyService.BaseParameter.MembershipID = Number(localStorage.getItem(environment.UserID));
    this.CompanyService.GetByMembershipID_ActiveToListAsync().subscribe(
      (res) => {
        this.CompanyService.ListFilter = ((res as BaseResult).List || [])
          .sort((first, second) => first.SortOrder - second.SortOrder);
        if (this.CompanyService.ListFilter.length) {
          const currentCompanyId = Number(this.MembershipService.BaseParameter.CompanyID);
          const hasCurrentCompany = this.CompanyService.ListFilter.some(company => company.ID === currentCompanyId);
          this.MembershipService.BaseParameter.CompanyID = hasCurrentCompany
            ? currentCompanyId
            : this.CompanyService.ListFilter[0].ID;
          this.loadOrganization();
        } else {
          this.nodes = [];
          this.buildChart();
          this.hasLoaded = true;
        }
      },
      () => {
        this.nodes = [];
        this.buildChart();
        this.hasLoaded = true;
      }
    );
  }

  loadOrganization(): void {
    this.MembershipService.IsShowLoading = true;
    this.MembershipService.BaseParameter.Language = this.LanguageService.Language;
    this.MembershipService.GetOrganizationChartNodesAsync().subscribe(
      (res) => {
        const result = res as BaseResult;
        this.nodes = ((result.List || []) as unknown as OrganizationChartNode[]);
        this.buildChart();
        this.hasLoaded = true;
      },
      () => {
        this.nodes = [];
        this.buildChart();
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

  fitToView(): void {
    if (!this.flatNodes.length || !this.chartViewportRef) return;
    const viewport = this.chartViewportRef.nativeElement as HTMLElement;
    const availableWidth = viewport.clientWidth - this.fitPadding * 2;
    const availableHeight = viewport.clientHeight - this.fitPadding * 2;
    if (availableWidth <= 0 || availableHeight <= 0) return;
    const rawScale = Math.min(availableWidth / this.canvasWidth, availableHeight / this.canvasHeight, 1);
    this.scale = Math.round(Math.max(this.minFitScale, rawScale) * 100) / 100;
    setTimeout(() => this.adjustScaleAfterRender(), 0);
  }

  private adjustScaleAfterRender(): void {
    if (!this.chartViewportRef) return;
    const viewport = this.chartViewportRef.nativeElement as HTMLElement;
    const ratio = Math.min(
      viewport.clientWidth / Math.max(1, viewport.scrollWidth),
      viewport.clientHeight / Math.max(1, viewport.scrollHeight),
      1
    );
    if (ratio < 0.98) {
      this.scale = Math.max(this.minFitScale, Math.floor(this.scale * ratio * 100) / 100);
    }
    viewport.scrollLeft = 0;
    viewport.scrollTop = 0;
  }

  zoomToActualSize(): void {
    this.scale = 1;
    if (!this.chartViewportRef || !this.flatNodes.length) return;
    const viewport = this.chartViewportRef.nativeElement as HTMLElement;
    const firstNode = this.flatNodes[0];
    setTimeout(() => {
      viewport.scrollLeft = Math.max(0, firstNode.x + firstNode.width / 2 - viewport.clientWidth / 2);
      viewport.scrollTop = Math.max(0, firstNode.y + firstNode.height / 2 - viewport.clientHeight / 2);
    }, 0);
  }

  onWheelZoom(event: WheelEvent): void {
    if (!event.ctrlKey && !event.metaKey) return;
    if (!event.deltaY || !this.chartViewportRef) return;
    event.preventDefault();
    const viewport = this.chartViewportRef.nativeElement as HTMLElement;
    const bounds = viewport.getBoundingClientRect();
    const offsetX = event.clientX - bounds.left;
    const offsetY = event.clientY - bounds.top;
    const contentX = (viewport.scrollLeft + offsetX) / this.scale;
    const contentY = (viewport.scrollTop + offsetY) / this.scale;
    const factor = event.deltaY < 0 ? this.zoomStep : 1 / this.zoomStep;
    const nextScale = Math.min(this.maxZoomScale, Math.max(this.minZoomScale, this.scale * factor));
    if (Math.abs(nextScale - this.scale) < 0.001) return;
    this.scale = Math.round(nextScale * 100) / 100;
    setTimeout(() => {
      viewport.scrollLeft = contentX * this.scale - offsetX;
      viewport.scrollTop = contentY * this.scale - offsetY;
    }, 0);
  }

  startPan(event: MouseEvent): void {
    if (event.button !== 0) return;
    const target = event.target as HTMLElement;
    if (target.closest('.organization-chart-node')) return;
    const viewport = this.chartViewportRef.nativeElement as HTMLElement;
    const bounds = viewport.getBoundingClientRect();
    if (event.clientX >= bounds.left + viewport.clientWidth || event.clientY >= bounds.top + viewport.clientHeight) return;
    event.preventDefault();
    this.isPanning = true;
    this.panStartX = event.clientX;
    this.panStartY = event.clientY;
    this.panStartScrollLeft = viewport.scrollLeft;
    this.panStartScrollTop = viewport.scrollTop;
  }

  startResize(item: OrgChartItem, event: MouseEvent): void {
    if (event.button !== 0) return;
    event.preventDefault();
    event.stopPropagation();
    this.resizingItem = item;
    this.resizeStartX = event.clientX;
    this.resizeStartY = event.clientY;
    this.resizeStartWidth = item.width;
    this.resizeStartHeight = item.height;
  }

  startDrag(item: OrgChartItem, event: MouseEvent): void {
    if (event.button !== 0) return;
    event.preventDefault();
    this.draggingItem = item;
    const canvas = this.chartCanvasRef.nativeElement as HTMLElement;
    const bounds = canvas.getBoundingClientRect();
    this.dragOffsetX = (event.clientX - bounds.left) / this.scale - item.x;
    this.dragOffsetY = (event.clientY - bounds.top) / this.scale - item.y;
  }

  @HostListener('document:mousemove', ['$event'])
  onDragMove(event: MouseEvent): void {
    if (this.resizingItem) {
      const width = this.resizeStartWidth + (event.clientX - this.resizeStartX) / this.scale;
      const height = this.resizeStartHeight + (event.clientY - this.resizeStartY) / this.scale;
      this.resizingItem.width = Math.max(this.minNodeWidth, width);
      this.resizingItem.height = Math.max(this.nodeHeightFor(this.resizingItem), height);
      this.updateCanvasBounds();
      this.rebuildLinks();
      return;
    }
    if (this.isPanning) {
      const viewport = this.chartViewportRef.nativeElement as HTMLElement;
      viewport.scrollLeft = this.panStartScrollLeft - (event.clientX - this.panStartX);
      viewport.scrollTop = this.panStartScrollTop - (event.clientY - this.panStartY);
      return;
    }
    if (!this.draggingItem) return;
    const canvas = this.chartCanvasRef.nativeElement as HTMLElement;
    const bounds = canvas.getBoundingClientRect();
    this.draggingItem.x = Math.max(0, (event.clientX - bounds.left) / this.scale - this.dragOffsetX);
    this.draggingItem.y = Math.max(0, (event.clientY - bounds.top) / this.scale - this.dragOffsetY);
    this.updateCanvasBounds();
    this.rebuildLinks();
  }

  @HostListener('document:mouseup')
  endDrag(): void {
    this.draggingItem = null;
    this.resizingItem = null;
    this.isPanning = false;
  }

  @HostListener('window:blur')
  cancelPointerAction(): void {
    this.endDrag();
  }

  get nodeCount(): number {
    return this.flatNodes.length;
  }

  private buildChart(): void {
    const nodes = this.nodes || [];
    const managementNodes = nodes.filter(node => !this.isMemberNode(node));
    const memberNodes = nodes.filter(node => this.isMemberNode(node));
    const ids = new Set(managementNodes.map(node => node.ID));
    const managementByID = new Map(managementNodes.map(node => [node.ID, node]));
    const childrenByParent = new Map<number, OrganizationChartNode[]>();
    const membersByManager = new Map<number, OrganizationChartNode[]>();

    managementNodes.forEach(node => {
      const managerID = this.managerID(node);
      if (!managerID) return;
      if (!childrenByParent.has(managerID)) childrenByParent.set(managerID, []);
      childrenByParent.get(managerID)!.push(node);
    });
    memberNodes.forEach(node => {
      const managerID = this.managerID(node);
      if (!managerID || !ids.has(managerID) || this.isMemberNode(managementByID.get(managerID)!)) return;
      if (!membersByManager.has(managerID)) membersByManager.set(managerID, []);
      membersByManager.get(managerID)!.push(node);
    });
    childrenByParent.forEach(children => children.sort(this.compareNodes));
    membersByManager.forEach(members => members.sort(this.compareNodes));

    const roots = managementNodes
      .filter(node => {
        const managerID = this.managerID(node);
        return !managerID || !ids.has(managerID);
      })
      .sort(this.compareNodes);

    const placed = new Set<number>();
    this.treeRoots = roots.map(root => {
      const managerID = this.managerID(root);
      return this.createTreeItem(root, 0, childrenByParent, membersByManager, new Set<number>(), placed,
        managerID ? 'missing-manager' : 'root');
    });
    // Nếu dữ liệu có vòng lặp quản lý, nâng nhân sự chưa được đặt làm gốc để không mất khỏi sơ đồ.
    managementNodes
      .filter(node => !placed.has(node.ID))
      .sort(this.compareNodes)
      .forEach(node => {
        if (placed.has(node.ID)) return;
        this.treeRoots.push(this.createTreeItem(node, 0, childrenByParent, membersByManager,
          new Set<number>(), placed, 'cycle'));
      });

    if (this.treeRoots.length > 1) {
      this.treeRoots
        .filter(item => item.linkState === 'root')
        .forEach(item => { item.linkLabel = 'Cấp cao nhất'; });
    }

    const unassignedMembers = memberNodes.filter(node => {
      const managerID = this.managerID(node);
      return !managerID || !ids.has(managerID)
        || this.isMemberNode(managementByID.get(managerID)!);
    });
    if (unassignedMembers.length) {
      this.treeRoots.push(this.createMemberGroupItem(unassignedMembers));
    }
    this.recalculateSubtreeCounts();

    this.treeRoots.forEach(root => this.measureSubtree(root));
    this.flatNodes = [];
    this.treeRoots.forEach(root => this.flatten(root));
    const maxDepth = Math.max(0, ...this.flatNodes.map(item => item.depth));
    const levelHeights = Array.from({ length: maxDepth + 1 }, (_, depth) => this.levelHeight(depth));
    this.levelTops = levelHeights.map((_, depth) =>
      this.canvasPadding + levelHeights.slice(0, depth).reduce((sum, height) => sum + height + this.verticalGap, 0));
    let cursorX = this.canvasPadding;
    this.treeRoots.forEach(root => {
      this.positionSubtree(root, cursorX);
      cursorX += root.subtreeWidth + this.horizontalGap;
    });
    this.updateCanvasBounds();
    this.rebuildLinks();
    setTimeout(() => this.fitToView(), 0);
  }

  private createTreeItem(
    node: OrganizationChartNode,
    depth: number,
    childrenByParent: Map<number, OrganizationChartNode[]>,
    membersByManager: Map<number, OrganizationChartNode[]>,
    ancestors: Set<number>,
    placed: Set<number>,
    linkState: OrgLinkState
  ): OrgChartItem {
    const nextAncestors = new Set(ancestors);
    nextAncestors.add(node.ID);
    placed.add(node.ID);
    const children = (childrenByParent.get(node.ID) || [])
      .filter(child => !nextAncestors.has(child.ID))
      .map(child => this.createTreeItem(child, depth + 1, childrenByParent, membersByManager,
        nextAncestors, placed, 'linked'));
    const members = (membersByManager.get(node.ID) || []).map(member => this.createMemberRow(member));
    const type = this.resolveNodeType(node, depth);
    return {
      node,
      type,
      depth,
      children,
      x: 0,
      y: 0,
      width: this.nodeWidth,
      height: this.nodeHeight,
      subtreeWidth: this.nodeWidth,
      memberCount: 1 + members.length + children.reduce((sum, child) => sum + child.memberCount, 0),
      name: node.Name?.trim() || '',
      nameSub: node.NameKorean?.trim() || '',
      deptName: node.CategoryHRMPhongBanNameKorean?.trim() || '',
      englishName: node.CategoryHRMPhongBanNameEnglish?.trim() || '',
      position: node.PositionKorean?.trim() || '',
      positionSub: node.CategoryPositionName?.trim() || '',
      rank: node.LevelDescription?.trim() || '',
      rankSub: node.LevelName?.trim() || '',
      levelHidden: node.LevelActive === false,
      linkState,
      linkLabel: this.resolveLinkLabel(linkState),
      unlinked: linkState === 'missing-manager' || linkState === 'cycle',
      members,
      isMemberGroup: false
    };
  }

  private createMemberGroupItem(members: OrganizationChartNode[]): OrgChartItem {
    const sorted = members.slice().sort(this.compareNodes);
    return {
      node: { ID: -1, Name: 'Chưa xác định quản lý', UserName: '' } as OrganizationChartNode,
      type: 'member',
      depth: 0,
      children: [],
      x: 0,
      y: 0,
      width: this.nodeWidth,
      height: this.nodeHeight,
      subtreeWidth: this.nodeWidth,
      memberCount: sorted.length,
      name: `${sorted.length} thành viên`,
      nameSub: '',
      deptName: 'Chưa xác định quản lý',
      englishName: 'Nhân sự cấp thành viên chưa gắn quản lý',
      position: 'Quản lý trực tiếp chưa được gán',
      positionSub: '',
      rank: '',
      rankSub: '',
      levelHidden: false,
      linkState: 'member-group',
      linkLabel: this.resolveLinkLabel('member-group'),
      unlinked: true,
      members: sorted.map(member => this.createMemberRow(member)),
      isMemberGroup: true
    };
  }

  private createMemberRow(member: OrganizationChartNode): OrgMemberRow {
    return {
      role: member.LevelDisplay?.trim() || '',
      roleSub: member.LevelName?.trim() || '',
      name: member.Name?.trim() || '',
      nameSub: member.NameKorean?.trim() || '',
      position: member.CategoryPositionName?.trim() || '',
      positionSub: member.PositionKorean?.trim() || ''
    };
  }

  private isMemberNode(node: OrganizationChartNode): boolean {
    const levelCode = (node.LevelCode || '').trim().toUpperCase();
    if (levelCode) return levelCode === 'MEMBER';
    return (node.LocalizedLevelName || node.LevelName || '').trim().toLocaleLowerCase() === 'member';
  }

  private recalculateSubtreeCounts(): void {
    const count = (item: OrgChartItem): number => {
      const descendants = item.children.reduce((sum, child) => sum + count(child), 0);
      item.memberCount = item.isMemberGroup ? item.members.length : 1 + item.members.length + descendants;
      return item.memberCount;
    };
    this.treeRoots.forEach(count);
  }

  private resolveLinkLabel(linkState: OrgLinkState): string {
    switch (linkState) {
      case 'missing-manager':
        return 'Quản lý ngoài sơ đồ';
      case 'cycle':
        return 'Vòng lặp quản lý';
      case 'member-group':
        return 'Nhóm thành viên chưa xác định quản lý';
      default:
        return '';
    }
  }

  private managerID(node: OrganizationChartNode): number {
    return Number(node.DirectManagerMembershipID || 0);
  }

  private measureSubtree(item: OrgChartItem): number {
    item.height = this.nodeHeightFor(item);
    if (!item.children.length) {
      item.subtreeWidth = this.nodeWidth;
      return item.subtreeWidth;
    }
    const childrenWidth = item.children.reduce((sum, child) => sum + this.measureSubtree(child), 0)
      + this.horizontalGap * (item.children.length - 1);
    item.subtreeWidth = Math.max(this.nodeWidth, childrenWidth);
    return item.subtreeWidth;
  }

  private nodeHeightFor(item: OrgChartItem): number {
    const baseHeight = item.isMemberGroup ? 115 : this.nodeHeight;
    if (!item.members.length) return baseHeight;
    const visibleRows = Math.min(item.members.length, this.maxVisibleMemberRows);
    return baseHeight + this.memberPanelHeaderHeight + visibleRows * this.memberRowHeight
      + this.memberPanelBorderHeight;
  }

  private positionSubtree(item: OrgChartItem, left: number): void {
    if (item.children.length) {
      const childrenWidth = item.children.reduce((sum, child) => sum + child.subtreeWidth, 0)
        + this.horizontalGap * (item.children.length - 1);
      let childLeft = left + (item.subtreeWidth - childrenWidth) / 2;
      item.children.forEach(child => {
        this.positionSubtree(child, childLeft);
        childLeft += child.subtreeWidth + this.horizontalGap;
      });
      item.x = left + (item.subtreeWidth - this.nodeWidth) / 2;
    } else {
      item.x = left;
    }
    const depth = Math.max(0, item.depth);
    item.y = this.levelTops[depth] || this.canvasPadding;
  }

  private levelHeight(depth: number): number {
    return Math.max(this.nodeHeight, ...this.flatNodes
      .filter(item => item.depth === depth)
      .map(item => this.nodeHeightFor(item)));
  }

  private flatten(item: OrgChartItem): void {
    this.flatNodes.push(item);
    item.children.forEach(child => this.flatten(child));
  }

  private updateCanvasBounds(): void {
    this.canvasWidth = Math.max(900, ...this.flatNodes.map(item => item.x + item.width + this.canvasPadding));
    this.canvasHeight = Math.max(560, ...this.flatNodes.map(item => item.y + item.height + this.canvasPadding));
  }

  private rebuildLinks(): void {
    this.links = [];
    this.flatNodes.forEach(parent => parent.children.forEach(child => {
      const startX = parent.x + parent.width / 2;
      const startY = parent.y + parent.height;
      const endX = child.x + child.width / 2;
      const endY = child.y;
      const midY = startY + (endY - startY) / 2;
      this.links.push({ d: `M ${startX} ${startY} V ${midY} H ${endX} V ${endY}` });
    }));
  }

  private resolveNodeType(node: OrganizationChartNode, depth: number): OrgNodeType {
    const levelCode = (node.LevelCode || '').trim().toUpperCase();
    if (levelCode === 'CEO') return 'ceo';
    if (levelCode === 'COMPANY_LEADER') return 'leader';
    if (levelCode === 'EXECUTIVE') return 'exec';
    if (levelCode === 'DEPT_HEAD') return 'dept';
    if (levelCode === 'TEAM_LEADER') return 'team';
    if (levelCode === 'GROUP_LEADER') return 'group';
    if (levelCode === 'MEMBER') return 'member';
    const levels: OrgNodeType[] = ['ceo', 'leader', 'exec', 'dept', 'team', 'group'];
    return levels[Math.min(Math.max(depth, 0), levels.length - 1)];
  }

  private compareNodes = (first: OrganizationChartNode, second: OrganizationChartNode): number =>
    (first.LevelSortOrder || 0) - (second.LevelSortOrder || 0)
    || (first.UserName || '').localeCompare(second.UserName || '');
}
