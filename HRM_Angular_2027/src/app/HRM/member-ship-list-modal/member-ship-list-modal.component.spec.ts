import { MemberShipListModalComponent } from './member-ship-list-modal.component';

describe('MemberShipListModalComponent', () => {

  it('should resolve a legacy bilingual contract condition to its category ID', () => {
    const instance = Object.create(MemberShipListModalComponent.prototype) as MemberShipListModalComponent;
    const selected = { ID: 17, Code: 'REG', Display: 'Chính thức', Description: '정직원', Name: null };
    instance.CategoryHRMDieuKienHopDongService = {
      List: [selected],
      getLocalizedName: () => 'Chính thức',
    } as any;
    instance.MembershipService = {
      BaseParameter: { BaseModel: { ContractCondition: '정직원 / Chính thức' } },
    } as any;

    instance.ResolveContractConditionCategory();

    expect(instance.MembershipService.BaseParameter.BaseModel.CategoryHRMDieuKienHopDongID).toBe(17);
    expect(instance.MembershipService.BaseParameter.BaseModel.CategoryHRMDieuKienHopDongName).toBe('Chính thức');
  });

  it('should resolve a legacy contract code to its category ID', () => {
    const instance = Object.create(MemberShipListModalComponent.prototype) as MemberShipListModalComponent;
    const selected = { ID: 23, Code: 'TTD', Display: 'Thành Tín Đạt', Name: null };
    instance.CategoryHRMDieuKienHopDongService = {
      List: [selected],
      getLocalizedName: () => 'Thành Tín Đạt',
    } as any;
    instance.MembershipService = {
      BaseParameter: { BaseModel: { ContractCondition: 'TTD' } },
    } as any;

    instance.ResolveContractConditionCategory();

    expect(instance.MembershipService.BaseParameter.BaseModel.CategoryHRMDieuKienHopDongID).toBe(23);
  });
});
