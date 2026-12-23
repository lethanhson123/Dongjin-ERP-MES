import { Component, OnDestroy, OnInit } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Subscription } from 'rxjs';
import { environment } from 'src/environments/environment';
import { AnnualLeaveWorkerPrintApprover, AnnualLeaveWorkerPrintResult } from '../../shared/RD/AnnualLeaveWorkerRequest.model';
import { AnnualLeaveWorkerRequestService } from '../../shared/RD/AnnualLeaveWorkerRequest.service';

@Component({
  selector: 'app-annual-leave-worker-print',
  templateUrl: './annual-leave-worker-print.component.html',
  styleUrls: ['./annual-leave-worker-print.component.css'],
})
export class AnnualLeaveWorkerPrintComponent implements OnInit, OnDestroy {
  Detail: AnnualLeaveWorkerPrintResult | null = null;
  MainApprovers: AnnualLeaveWorkerPrintApprover[] = [];
  RelatedApprovers: AnnualLeaveWorkerPrintApprover[] = [];
  IsLoading = false;
  ErrorKey = '';
  private RouteSubscription: Subscription;
  private PrintSubscription: Subscription;

  constructor(private Route: ActivatedRoute, private RequestService: AnnualLeaveWorkerRequestService) {}

  ngOnInit(): void {
    this.RouteSubscription = this.Route.paramMap.subscribe(parameters => {
      this.PrintSubscription?.unsubscribe();
      this.Detail = null;
      this.ErrorKey = '';
      this.IsLoading = false;
      const approvalRequestId = Number(parameters.get('id'));
      if (!Number.isSafeInteger(approvalRequestId) || approvalRequestId <= 0 || approvalRequestId > 2147483647) {
        this.ErrorKey = 'printUnavailable';
        return;
      }

      this.IsLoading = true;
      this.PrintSubscription = this.RequestService.GetPrintAsync(approvalRequestId).subscribe(detail => {
        this.IsLoading = false;
        if (detail?.ApprovalRequestId !== approvalRequestId) {
          this.ErrorKey = 'printLoadFailed';
          return;
        }
        this.MainApprovers = detail.Approvers.filter(step => step.ApproverRole !== 'Related');
        this.RelatedApprovers = detail.Approvers.filter(step => step.ApproverRole === 'Related');
        this.Detail = detail;
      }, error => {
        this.IsLoading = false;
        this.ErrorKey = [401, 403, 404].includes(error?.status) ? 'printUnavailable' : 'printLoadFailed';
      });
    });
  }

  ngOnDestroy(): void {
    if (this.RouteSubscription) this.RouteSubscription.unsubscribe();
    this.PrintSubscription?.unsubscribe();
  }

  SignatureUrl(path: string | null): string | null {
    const value = path?.trim();
    if (!value) return null;
    if (/^https?:\/\//i.test(value)) return value;
    if (/^[a-z][a-z\d+.-]*:/i.test(value) || value.startsWith('//')) return null;
    return `${environment.RADWebURL.replace(/\/+$/, '')}/${value.replace(/^\/+/, '')}`;
  }

  Print(): void {
    if (!this.Detail) return;
    window.print();
  }
}
