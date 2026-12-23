export class BasePagination {
  constructor(
    public PageIndex: number = 0,
    public PageSize: number = 20,
    public TotalCount: number = 0
  ) { }

  get TotalPages(): number {
    return this.PageSize > 0 ? Math.ceil(this.TotalCount / this.PageSize) : 0;
  }

  setPage(pageIndex: number, pageSize = this.PageSize): void {
    this.PageIndex = Math.max(0, pageIndex);
    this.PageSize = Math.max(1, pageSize);
  }
}
