import { MembershipListComponent } from './membership-list.component';

describe('MembershipListComponent', () => {

  it('should search contract conditions by the category name, not legacy text', () => {
    const instance = Object.create(MembershipListComponent.prototype) as MembershipListComponent;
    const employees = [
      { CategoryHRMDieuKienHopDongName: 'Chính thức', ContractCondition: 'legacy text' },
      { CategoryHRMDieuKienHopDongName: 'Thời vụ', ContractCondition: 'Chính thức' },
    ];

    expect(instance.GetMembershipsByContractConditionName(employees as any, 'chính thức')).toEqual([employees[0]]);
  });
});
