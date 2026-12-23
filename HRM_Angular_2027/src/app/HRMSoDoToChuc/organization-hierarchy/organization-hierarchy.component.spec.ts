import { ComponentFixture, TestBed } from '@angular/core/testing';
import { OrganizationHierarchyComponent } from './organization-hierarchy.component';

describe('OrganizationHierarchyComponent', () => {
  let component: OrganizationHierarchyComponent;
  let fixture: ComponentFixture<OrganizationHierarchyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [OrganizationHierarchyComponent]
    })
      .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(OrganizationHierarchyComponent);
    component = fixture.componentInstance;
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
