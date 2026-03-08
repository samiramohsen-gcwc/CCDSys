import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CreateOrEditDataFieldRecordsModalComponent } from './create-or-edit-data-field-record-modal/create-or-edit-data-field-record-modal.component';
import { DataFieldRecordDto, DataFieldRecordServiceProxy, CreateOrUpdateDataFieldRecordDto } from '@shared/service-proxies/service-proxies';
import { Router } from '@node_modules/@angular/router';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { finalize, map } from 'rxjs/operators';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { DateTimeService } from '@app/shared/common/timing/date-time.service';

@Component({
  selector: 'app-data-field-record',
  templateUrl: './data-field-record.component.html',
  styleUrls: ['./data-field-record.component.css'],
    animations: [appModuleAnimation()]
})
export class DataFieldRecordComponent extends AppComponentBase implements OnInit {
  readStateFilter = 'ALL';
    dateRange: Date[] = [this._dateTimeService.getStartOfDay().toDate(), this._dateTimeService.getEndOfDay().toDate()];
    loading = false;
  
    

  constructor(injector: Injector,
    private _router: Router,
    private _dataFieldRecordServiceProxy: DataFieldRecordServiceProxy,
  private _dateTimeService: DateTimeService) 
  { 
    super(injector);
  }

  ngOnInit(): void 
  {
    this.getDataFieldRecords();
  }

  filterText: string = '';
  type: number;
  financialYear: string = undefined;
    dataMonth: number;
    category: string = undefined;
    quarter: number;
    unit: string=undefined;

  getDataFieldRecords(event?: any) 
  {
    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();
    this._dataFieldRecordServiceProxy.getDataFieldRecords(
      this.filterText, 
      this.financialYear != undefined ? this.financialYear : undefined,
      this.dataMonth != undefined ? this.dataMonth : undefined,
      this.category,
      this.type,
      this.unit,
      this.quarter,
      this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataFieldRecordDto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataFieldRecords(this.gridHelper.state);
  }

  createDataFieldRecord(type:number): void {
    debugger;
    this._router.navigate(['/app/CompanyData/data-field-record/create',type]);
  }

  editDataFieldRecord(id: string) 
  {
    this._router.navigate(['/app/CompanyData/data-field-record/edit', id]);
  }

  deleteDataFieldRecord(FieldRecord: DataFieldRecordDto): void 
  {
    const confirmationMessage = this.l('FieldRecordDeleteWarning', FieldRecord.dataFieldName + '  ' + FieldRecord.value);

    this.message.confirm(
      confirmationMessage,
      this.l('AreYouSure'),
      (isConfirmed) => {
        if (isConfirmed) {
          this._dataFieldRecordServiceProxy.delete(FieldRecord.id)
            .subscribe(
                () => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted', FieldRecord.dataFieldName + '  ' + FieldRecord.value));
                },
                (error) => {
                    // Handle error, if any
                    console.error('Error deleting Data Record:', error);
                    this.notify.error(this.l('ErrorOccurred'));
                }
            );
          }
        }
    );
  }

  

}


