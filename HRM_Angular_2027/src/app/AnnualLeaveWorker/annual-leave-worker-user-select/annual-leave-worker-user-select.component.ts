import { Component, ElementRef, Inject, OnInit, ViewChild } from '@angular/core';
import { ConnectedPosition } from '@angular/cdk/overlay';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';
import { AnnualLeaveWorkerPerson, AnnualLeaveWorkerStep, AnnualLeaveWorkerViewerDepartment } from '../annual-leave-worker-form.model';
import { AnnualLeaveWorkerSelectionPerson } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.model';
import { AnnualLeaveWorkerRequestService } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.service';
import { AnnualLeaveWorkerDepartmentTreeNode } from 'src/app/shared/RD/AnnualLeaveWorkerRequest.model';
import { FlatTreeControl } from '@angular/cdk/tree';
import { MatTreeFlattener, MatTreeFlatDataSource } from '@angular/material/tree';
import { environment } from 'src/environments/environment';
import { ColumnFilterOption, ColumnFilterOptionToggle } from 'src/app/table-column-filter/column-filter-option.model';

interface DepartmentFlatNode {
  Id: number;
  Name: string;
  Level: number;
  Expandable: boolean;
  IsLastSibling: boolean;
  AncestorLines: boolean[];
  UserCount: number;
}

export interface AnnualLeaveWorkerUserSelection {
  Steps: (AnnualLeaveWorkerStep & { Name?: string; Department?: string; DepartmentId?: number; Code?: string; Picture?: string; Position?: string })[];
  ViewerIds: number[];
  ManualViewerIds: number[];
  ViewerDepartments: AnnualLeaveWorkerViewerDepartment[];
  People: AnnualLeaveWorkerPerson[];
}

@Component({
  selector: 'app-annual-leave-worker-user-select',
  templateUrl: './annual-leave-worker-user-select.component.html',
  styleUrls: ['./annual-leave-worker-user-select.component.css'],
})
export class AnnualLeaveWorkerUserSelectComponent implements OnInit {
  @ViewChild('viewerDepartmentTrigger') ViewerDepartmentTrigger: ElementRef<HTMLButtonElement>;
  People: AnnualLeaveWorkerPerson[] = [];
  private PreviouslySelectedPeople: AnnualLeaveWorkerPerson[] = [];
  Departments: AnnualLeaveWorkerDepartmentTreeNode[] = [];
  DepartmentTreeControl = new FlatTreeControl<DepartmentFlatNode>(node => node.Level, node => node.Expandable);
  DepartmentTreeFlattener = new MatTreeFlattener<AnnualLeaveWorkerDepartmentTreeNode, DepartmentFlatNode>(
    (node, level) => ({
      Id: node.Id,
      Name: node.Name,
      UserCount: node.UserCount,
      Level: level,
      Expandable: !!node.Children?.length,
      IsLastSibling: !!(node as any).IsLastSibling,
      AncestorLines: (node as any).AncestorLines || [],
    }),
    node => node.Level, node => node.Expandable, node => node.Children);
  DepartmentDataSource = new MatTreeFlatDataSource(this.DepartmentTreeControl, this.DepartmentTreeFlattener);
  DepartmentSearch = '';
  SearchString = '';
  FilteredPeople: AnnualLeaveWorkerPerson[] = [];
  ApproverPeople: AnnualLeaveWorkerPerson[] = [];
  RelatedPeople: AnnualLeaveWorkerPerson[] = [];
  ViewerPeople: AnnualLeaveWorkerPerson[] = [];
  ViewerDepartmentOptions: AnnualLeaveWorkerDepartmentTreeNode[] = [];
  SelectedViewerDepartmentIds: number[] = [];
  PendingViewerDepartmentOptions: ColumnFilterOption[] = [];
  PendingViewerDepartmentIds: number[] = [];
  IsViewerDepartmentPanelOpen = false;
  SelectedDepartmentId: number | null = null;
  SelectedDepartmentName = '';
  IsLoadingDepartments = false;
  DepartmentLoadError = '';
  private DepartmentLoadAttempt = 0;
  Steps: (AnnualLeaveWorkerStep & { Name?: string; Department?: string; DepartmentId?: number; Code?: string; Picture?: string; Position?: string })[];
  ViewerIds: number[];
  ManualViewerIds: number[];
  ViewerDepartments: AnnualLeaveWorkerViewerDepartment[];
  private ManuallySelectedViewerIds = new Set<number>();
  private SelectedViewerPeople = new Map<number, AnnualLeaveWorkerPerson>();

  readonly ViewerDepartmentOverlayPositions: ConnectedPosition[] = [
    { originX: 'start', originY: 'bottom', overlayX: 'start', overlayY: 'top', offsetY: 4 },
    { originX: 'start', originY: 'top', overlayX: 'start', overlayY: 'bottom', offsetY: -4 },
  ];

  constructor(public DialogRef: MatDialogRef<AnnualLeaveWorkerUserSelectComponent>, @Inject(MAT_DIALOG_DATA) data: AnnualLeaveWorkerUserSelection,
    private AnnualLeaveWorkerRequestService: AnnualLeaveWorkerRequestService) {
    this.Steps = data.Steps.map(step => ({ ...step }));
    this.ViewerDepartments = (data.ViewerDepartments || []).filter(department => !!department && typeof department === 'object')
      .map(department => ({
      ...department, PersonIds: [...(department.PersonIds || [])],
    }));
    this.ViewerIds = [...new Set(data.ViewerIds || [])];
    this.ManualViewerIds = [...new Set(data.ManualViewerIds || data.ViewerIds || [])];
    this.ManualViewerIds.forEach(id => this.ManuallySelectedViewerIds.add(id));
    this.PreviouslySelectedPeople = data.People || [];
    this.PreviouslySelectedPeople.forEach(person => this.SelectedViewerPeople.set(person.Id, person));
    this.RebuildViewerIds();
    this.UpdatePeopleLists();
  }

  ngOnInit(): void {
    this.LoadDepartments();
  }

  LoadDepartments(): void {
    const attempt = ++this.DepartmentLoadAttempt;
    this.IsLoadingDepartments = true;
    this.DepartmentLoadError = '';
    this.AnnualLeaveWorkerRequestService.GetDepartmentTreeAsync().subscribe(departments => {
      if (attempt !== this.DepartmentLoadAttempt) return;
      this.Departments = departments || [];
      this.People = this.GetPeopleFromAllDepartments(this.Departments);
      this.PreviouslySelectedPeople.forEach(person => {
        if (!this.People.some(item => item.Id === person.Id)) this.People.push(person);
      });
      this.RefreshDepartmentTree();
      this.RefreshViewerDepartmentOptions();
      this.RefreshPendingViewerDepartmentOptions();
      this.UpdatePeopleLists();
      this.IsLoadingDepartments = false;
    }, () => {
      if (attempt !== this.DepartmentLoadAttempt) return;
      this.DepartmentLoadError = 'annual-leave-worker.selection.departmentLoadFailed';
      this.IsLoadingDepartments = false;
      this.UpdatePeopleLists();
    });
  }

  HasDepartmentChild = (_: number, node: DepartmentFlatNode): boolean => node.Expandable;

  SetDepartmentSearch(value: string): void {
    this.DepartmentSearch = value;
    this.RefreshDepartmentTree();
    if (this.DepartmentSearch.trim()) this.DepartmentTreeControl.expandAll();
  }

  SelectDepartment(id: number | null, name = ''): void {
    this.SelectedDepartmentId = id;
    this.SelectedDepartmentName = name;
    this.UpdatePeopleLists();
  }

  SetSearchString(value: string): void {
    this.SearchString = value;
    this.UpdatePeopleLists();
  }

  private GetPeopleFromAllDepartments(nodes: AnnualLeaveWorkerDepartmentTreeNode[]): AnnualLeaveWorkerPerson[] {
    const people: AnnualLeaveWorkerPerson[] = [];
    const visit = (items: AnnualLeaveWorkerDepartmentTreeNode[]) => items.forEach(department => {
      (department.People || []).forEach(person => {
        people.push({
          Id: person.Id,
          Code: person.EmployeeCode,
          Name: person.FullName,
          Department: person.DepartmentName || department.Name,
          DepartmentId: department.Id,
          Position: person.Position,
          Picture: this.MembershipPictureUrl(person.Picture),
          CompanyId: 0,
          Exists: true,
          IsActive: true,
        });
      });
      visit(department.Children || []);
    });
    visit(nodes);
    return people.sort((a, b) => a.Name.localeCompare(b.Name) || a.Department.localeCompare(b.Department));
  }

  private PrepareSearchText(value: string): string {
    return value.normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/Ä‘/g, 'd').replace(/Ä/g, 'D').toLocaleLowerCase().trim();
  }

  private FilterDepartmentTree(nodes: AnnualLeaveWorkerDepartmentTreeNode[], search: string): AnnualLeaveWorkerDepartmentTreeNode[] {
    const term = this.PrepareSearchText(search);
    if (!term) return nodes;
    return nodes.reduce((matches, node) => {
      const children = this.FilterDepartmentTree(node.Children || [], term);
      const names = [node.Name, node.NameVn, node.NameEn, node.NameKr]
        .map(name => this.PrepareSearchText(name || ''));
      if (names.some(name => name.includes(term)) || children.length) {
        matches.push({ ...node, Children: children });
      }
      return matches;
    }, [] as AnnualLeaveWorkerDepartmentTreeNode[]);
  }

  private RefreshDepartmentTree(): void {
    const filtered = this.FilterDepartmentTree(this.Departments, this.DepartmentSearch);
    this.DepartmentDataSource.data = this.AddTreeLineMetadata(filtered);
  }

  private AddTreeLineMetadata(
    nodes: AnnualLeaveWorkerDepartmentTreeNode[],
    ancestorLines: boolean[] = []): AnnualLeaveWorkerDepartmentTreeNode[] {
    return nodes.map((node, index) => {
      const isLastSibling = index === nodes.length - 1;
      return {
        ...node,
        IsLastSibling: isLastSibling,
        AncestorLines: ancestorLines,
        Children: this.AddTreeLineMetadata(node.Children || [], [...ancestorLines, !isLastSibling]),
      };
    });
  }

  VisiblePeople(): AnnualLeaveWorkerPerson[] {
    const search = this.PrepareSearchText(this.SearchString);
    const selectedDepartment = this.SelectedDepartmentId
      ? this.FindDepartment(this.Departments, this.SelectedDepartmentId)
      : null;
    const people = selectedDepartment
      ? selectedDepartment.People.map(person => this.MapSelectionPerson(person, selectedDepartment.Id))
      : this.People;
    return people.filter(person => this.PrepareSearchText(`${person.Code} ${person.Name} ${person.Department} ${person.Position || ''}`)
      .includes(search));
  }

  private UpdatePeopleLists(): void {
    this.FilteredPeople = this.VisiblePeople();
    this.ApproverPeople = this.SelectedPeople('approver');
    this.RelatedPeople = this.SelectedPeople('related');
    this.ViewerPeople = this.Viewers();
    this.SelectedViewerDepartmentIds = this.ViewerDepartments.map(department => department.Id);
    this.PendingViewerDepartmentIds = [...this.SelectedViewerDepartmentIds];
  }

  private FindDepartment(nodes: AnnualLeaveWorkerDepartmentTreeNode[], id: number): AnnualLeaveWorkerDepartmentTreeNode | null {
    for (const node of nodes) {
      if (node.Id === id) return node;
      const found = this.FindDepartment(node.Children || [], id);
      if (found) return found;
    }
    return null;
  }

  private MapSelectionPerson(person: AnnualLeaveWorkerSelectionPerson, departmentId: number): AnnualLeaveWorkerPerson {
    const picture = person.Picture;
    return { Id: person.Id, Code: person.EmployeeCode, Name: person.FullName, Department: person.DepartmentName,
      DepartmentId: departmentId, Position: person.Position,
      Picture: this.MembershipPictureUrl(picture),
      CompanyId: 0 };
  }

  private MembershipPictureUrl(picture: string | null | undefined): string {
    if (!picture) return 'assets/fonts/feather/user.svg';
    if (/^(https?:|data:|blob:)/i.test(picture)) return picture;
    return new URL(picture.replace(/^\/+/, ''), environment.APIHRMRootURL).toString();
  }

  SelectedPeople(role: 'approver' | 'related'): AnnualLeaveWorkerPerson[] {
    return this.Steps.filter(step => step.Role === role).map(step => {
      const person = this.People.find(item => item.Id === step.PersonId);
      return {
        Id: step.PersonId,
        Code: step.Code || person?.Code || '',
        Name: step.Name || person?.Name || '',
        Department: step.Department || person?.Department || '',
        Picture: step.Picture || person?.Picture || '',
        Position: step.Position || person?.Position || '',
        DepartmentId: step.DepartmentId ?? person?.DepartmentId,
        CompanyId: person?.CompanyId || 0,
        Exists: person?.Exists,
        IsActive: person?.IsActive,
      };
    });
  }

  Viewers(): AnnualLeaveWorkerPerson[] {
    const selectedIds = new Set(this.ViewerIds);
    return Array.from(selectedIds).map(id => this.People.find(person => person.Id === id)
      || this.PreviouslySelectedPeople.find(person => person.Id === id)).filter((person): person is AnnualLeaveWorkerPerson => !!person)
      .map(person => this.SelectedViewerPeople.get(person.Id) || person);
  }

  AllDepartments(): AnnualLeaveWorkerDepartmentTreeNode[] {
    const allDepartments: AnnualLeaveWorkerDepartmentTreeNode[] = [];
    const visit = (nodes: AnnualLeaveWorkerDepartmentTreeNode[]) => nodes.forEach(node => {
      allDepartments.push(node);
      visit(node.Children || []);
    });
    visit(this.Departments);
    return allDepartments.filter(department => (department.People || []).length > 0);
  }

  private RefreshViewerDepartmentOptions(): void {
    const allDepartments: AnnualLeaveWorkerDepartmentTreeNode[] = [];
    const visit = (nodes: AnnualLeaveWorkerDepartmentTreeNode[]) => nodes.forEach(node => {
      if ((node.People || []).length > 0) allDepartments.push(node);
      visit(node.Children || []);
    });
    visit(this.Departments);
    this.ViewerDepartmentOptions = allDepartments;
    this.RefreshPendingViewerDepartmentOptions();
  }

  private RefreshPendingViewerDepartmentOptions(): void {
    this.PendingViewerDepartmentOptions = this.ViewerDepartmentOptions.map(department => ({
      value: department.Id,
      label: department.Name,
      keywords: [department.NameVn, department.NameEn, department.NameKr].filter(Boolean).join(' '),
    }));
    this.PendingViewerDepartmentIds = [...this.SelectedViewerDepartmentIds];
  }

  get SelectedPendingViewerDepartmentOptions(): ColumnFilterOption[] {
    const selectedIds = new Set(this.PendingViewerDepartmentIds);
    return this.PendingViewerDepartmentOptions.filter(option => selectedIds.has(Number(option.value)));
  }

  TogglePendingViewerDepartment(toggle: ColumnFilterOptionToggle): void {
    const departmentId = Number(toggle.option.value);
    const selectedIds = new Set(this.PendingViewerDepartmentIds);
    if (toggle.checked) selectedIds.add(departmentId);
    else selectedIds.delete(departmentId);
    this.PendingViewerDepartmentIds = Array.from(selectedIds);
  }

  ApplyPendingViewerDepartments(): void {
    this.OnViewerDepartmentsChange(this.PendingViewerDepartmentIds);
    this.IsViewerDepartmentPanelOpen = false;
    this.PendingViewerDepartmentIds = [...this.SelectedViewerDepartmentIds];
  }

  ClearPendingViewerDepartments(): void {
    this.PendingViewerDepartmentIds = [];
  }

  ToggleViewerDepartmentPanel(event: Event): void {
    event.stopPropagation();
    if (this.IsViewerDepartmentPanelOpen) {
      this.CloseViewerDepartmentPanel();
      return;
    }
    this.PendingViewerDepartmentIds = [...this.SelectedViewerDepartmentIds];
    this.IsViewerDepartmentPanelOpen = true;
  }

  CloseViewerDepartmentPanel(): void {
    this.IsViewerDepartmentPanelOpen = false;
    this.PendingViewerDepartmentIds = [...this.SelectedViewerDepartmentIds];
  }

  CloseViewerDepartmentPanelWithFocus(): void {
    this.CloseViewerDepartmentPanel();
    this.ViewerDepartmentTrigger?.nativeElement.focus();
  }

  SelectedDepartmentIds(): number[] {
    return this.ViewerDepartments.map(department => department.Id);
  }

  OnViewerDepartmentsChange(ids: number[]): void {
    const selected = new Set(ids || []);
    const previousDepartments = new Set(this.ViewerDepartments.map(department => department.Id));
    this.ViewerDepartments = this.AllDepartments()
      .filter(department => selected.has(department.Id))
      .map(department => ({
        Id: department.Id,
        Name: department.Name,
        PersonIds: Array.from(new Set((department.People || []).map(person => person.Id))),
      }));
    this.ViewerIds.forEach(id => {
      if (!this.ManuallySelectedViewerIds.has(id)
        && !this.ViewerDepartments.some(department => department.PersonIds.includes(id))) {
        this.SelectedViewerPeople.delete(id);
      }
    });
    this.ViewerDepartments.filter(department => !previousDepartments.has(department.Id)).forEach(department => {
      const source = this.FindDepartment(this.Departments, department.Id);
      (source?.People || []).forEach(person => {
        this.SelectedViewerPeople.set(person.Id, this.MapSelectionPerson(person, department.Id));
      });
    });
    this.RebuildViewerIds();
    this.UpdatePeopleLists();
  }

  RemoveViewerDepartment(id: number): void {
    this.ViewerDepartments = this.ViewerDepartments.filter(department => department.Id !== id);
    this.ViewerIds.forEach(viewerId => {
      if (!this.ManuallySelectedViewerIds.has(viewerId)
        && !this.ViewerDepartments.some(department => department.PersonIds.includes(viewerId))) {
        this.SelectedViewerPeople.delete(viewerId);
      }
    });
    this.RebuildViewerIds();
    this.UpdatePeopleLists();
  }

  private RebuildViewerIds(): void {
    const ids = new Set(this.ManuallySelectedViewerIds);
    this.ViewerDepartments.forEach(department => department.PersonIds.forEach(id => ids.add(id)));
    this.ViewerIds = Array.from(ids);
    this.ManualViewerIds = Array.from(this.ManuallySelectedViewerIds);
    this.ViewerPeople = this.Viewers();
  }

  HasRole(id: number, role: 'approver' | 'related'): boolean {
    return this.Steps.some(step => step.PersonId === id && step.Role === role);
  }

  ToggleRole(id: number, role: 'approver' | 'related'): void {
    const selected = this.HasRole(id, role);
    this.Steps = this.Steps.filter(step => step.PersonId !== id);
    const person = this.VisiblePeople().find(item => item.Id === id) || this.People.find(item => item.Id === id);
    if (!selected) this.Steps.push({ PersonId: id, Role: role, Name: person?.Name, Department: person?.Department,
      DepartmentId: person?.DepartmentId, Code: person?.Code, Picture: person?.Picture, Position: person?.Position });
    this.ApproverPeople = this.SelectedPeople('approver');
    this.RelatedPeople = this.SelectedPeople('related');
  }

  ToggleViewer(id: number): void {
    if (this.ViewerIds.includes(id)) this.RemoveViewer(id);
    else {
      this.ManuallySelectedViewerIds.add(id);
      const person = this.VisiblePeople().find(item => item.Id === id);
      if (person) this.SelectedViewerPeople.set(id, person);
    }
    this.RebuildViewerIds();
    this.ViewerPeople = this.Viewers();
  }

  private RemoveViewer(id: number): void {
    this.ManuallySelectedViewerIds.delete(id);
    this.ViewerDepartments.forEach(department => {
      department.PersonIds = department.PersonIds.filter(personId => personId !== id);
    });
    this.SelectedViewerPeople.delete(id);
  }

  Apply(): void {
    const selectedPeopleById = new Map<number, AnnualLeaveWorkerPerson>();
    this.ViewerIds.forEach(id => {
      const person = this.SelectedViewerPeople.get(id)
        || this.People.find(item => item.Id === id)
        || this.PreviouslySelectedPeople.find(item => item.Id === id);
      if (person) selectedPeopleById.set(id, person);
    });
    this.Steps.forEach(step => {
      const person = this.People.find(item => item.Id === step.PersonId);
      selectedPeopleById.set(step.PersonId, {
        Id: step.PersonId,
        Code: step.Code || person?.Code || '',
        Name: step.Name || person?.Name || '',
        Department: step.Department || person?.Department || '',
        DepartmentId: step.DepartmentId ?? person?.DepartmentId,
        Position: step.Position || person?.Position || '',
        Picture: step.Picture || person?.Picture || '',
        CompanyId: person?.CompanyId || 0,
        Exists: person?.Exists,
        IsActive: person?.IsActive,
      });
    });
    const selectedPeople = Array.from(selectedPeopleById.values());
    this.DialogRef.close({ Steps: this.Steps, ViewerIds: this.ViewerIds, ManualViewerIds: this.ManualViewerIds,
      ViewerDepartments: this.ViewerDepartments, People: selectedPeople });
  }
}
