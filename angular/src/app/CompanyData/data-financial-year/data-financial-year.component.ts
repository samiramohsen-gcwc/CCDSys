import { Component, Injector, OnInit } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { DataFinancialYearDto, DataFinancialYearServiceProxy, CreateOrUpdateDataFinancialYearDto } from '@shared/service-proxies/service-proxies';
import { Router } from '@node_modules/@angular/router';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { finalize, map } from 'rxjs/operators';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { DateTimeService } from '@app/shared/common/timing/date-time.service';

@Component({
  selector: 'app-data-financial-year',
  templateUrl: './data-financial-year.component.html',
  styleUrls: ['./data-financial-year.component.css'],
    animations: [appModuleAnimation()]
})

export class DataFinancialYearComponent extends AppComponentBase implements OnInit {
  readStateFilter = 'ALL';
    dateRange: Date[] = [this._dateTimeService.getStartOfDay().toDate(), this._dateTimeService.getEndOfDay().toDate()];
    loading = false;

  constructor(injector: Injector,
    private _router: Router,
    private _financialYearProxy: DataFinancialYearServiceProxy,private _dateTimeService: DateTimeService) 
      { 
        super(injector);
      }

  ngOnInit(): void 
  {
    this.getDataFinancialYears();
  }

  filterText: string = '';

  getDataFinancialYears(event?: any) 
  {
    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();
    this._financialYearProxy.getDataFinancialYears(
      this.filterText, this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataFinancialYearDto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataFinancialYears(this.gridHelper.state);
  }

  createFinancialYear(): void {
    debugger;
    this._router.navigate(['/app/CompanyData/data-financial-year/create']);
  }

  editFinancialYear(id: string) 
  {
    this._router.navigate(['/app/CompanyData/data-financial-year/edit', id]);
  }

  deleteFinancialYear(FinancialYear: DataFinancialYearDto): void 
  {
    const confirmationMessage = this.l('FinancialYearDeleteWarning', FinancialYear.name);

    this.message.confirm(
      confirmationMessage,
      this.l('AreYouSure'),
      (isConfirmed) => {
        if (isConfirmed) {
          this._financialYearProxy.delete(FinancialYear.id)
            .subscribe(
                () => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted', FinancialYear.name));
                },
                (error) => {
                    // Handle error, if any
                    console.error('Error deleting Financial Year:', error);
                    this.notify.error(this.l('ErrorOccurred'));
                }
            );
          }
        }
    );
  }

}
