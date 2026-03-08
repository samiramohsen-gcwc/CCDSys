import { Component, Injector, Input } from '@angular/core';
import { ActivatedRoute, Router } from '@node_modules/@angular/router';
import { GroupDescriptor } from '@node_modules/@progress/kendo-data-query/dist/npm/main';
import { finalize, map } from 'rxjs/operators';
import { AppComponentBase } from '@shared/common/app-component-base';
import { DataFieldRecordCEODto, DataFieldRecordServiceProxy } from '@shared/service-proxies/service-proxies';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid/main';

@Component({
  selector: 'app-sub-grid-data',
  templateUrl: './sub-grid-data.component.html',
  styleUrls: ['./sub-grid-data.component.css']
})
export class SubGridDataComponent extends AppComponentBase {
  @Input() dataItem: DataFieldRecordCEODto;
  @Input() category:string ;
      categoryName:string;
      //dateRange: Date[] = [this._dateTimeService.getStartOfDay().toDate(), this._dateTimeService.getEndOfDay().toDate()];
      loading = false;
      financialYear: string = undefined;
      dataMonth: number;
      skipCount: number = 0;
    takeCount: number = 10;
    public groupedData: any[] = [];
    public groups: GroupDescriptor[] = [{ field: 'dataTypeId' }];
    public gridView: any[];

constructor(
    injector: Injector,
    private _dataFieldRecordServiceProxy: DataFieldRecordServiceProxy,
    private _router: Router,
    private _activatedRoute: ActivatedRoute) {
    super(injector);
  }
filterText: string = '';

getDataFieldRecordsByCategoryId(event?: any, source?: string) 
  {
    if (source == "pagination" || source == "component") {
      this.gridHelper.state = event;
      this.skipCount = this.gridHelper.state.skip;
      this.takeCount = this.gridHelper.state.take;
      //localStorage.removeItem(this.taskFilterKey);
      //localStorage.setItem(this.taskFilterKey, JSON.stringify(this.filter));
    }

    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();

    this._dataFieldRecordServiceProxy.getDataFieldRecordsByCategory(
      this.filterText,      
      this.financialYear != undefined ? this.financialYear : undefined,
      this.dataMonth != undefined ? this.dataMonth : undefined,
      this.category,
      this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataFieldRecordCEODto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
        //this.groupedData = this.groupByFieldName(result.data);
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

   private groupByFieldName(data: any[]): any[] {
    const map = new Map<string, any>();

    data.forEach(item => {
      if (!map.has(item.dataTypeId)) {
        map.set(item.dataTypeId, {
          fieldName: item.dataTypeId,
          records: []
        });
      }
      map.get(item.dataTypeId).records.push({
        financialYear: item.financialYear,
        dataUnitName: item.dataUnitName,
        value: item.value
      });
    });

    return Array.from(map.values());
  }
}
