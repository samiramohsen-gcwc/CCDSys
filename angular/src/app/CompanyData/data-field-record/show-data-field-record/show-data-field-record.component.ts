import { Component, Injector, Input, OnInit } from '@angular/core';
import { ActivatedRoute, Params, Router } from "@node_modules/@angular/router";
import { appModuleAnimation } from "@shared/animations/routerTransition";
import { AppComponentBase } from "@shared/common/app-component-base";
import { DataItem, GridComponent, GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { finalize, map } from 'rxjs/operators';
import { DataFieldRecordCEODto, DataFieldRecordDto, DataFieldRecordServiceProxy, DataCategoryServiceProxy } from "@shared/service-proxies/service-proxies";
import { DateTimeService } from '@app/shared/common/timing/date-time.service';
import * as moment from 'moment';
import { DataResult, GroupDescriptor, State, groupBy, process } from '@progress/kendo-data-query';


@Component({
  selector: 'app-show-data-field-record',
  templateUrl: './show-data-field-record.component.html',
  styleUrls: ['./show-data-field-record.component.css'],
    animations: [appModuleAnimation()]
})
export class ShowDataFieldRecordComponent extends AppComponentBase implements OnInit {
    @Input() category:string ;
    categoryName:string;
    //dateRange: Date[] = [this._dateTimeService.getStartOfDay().toDate(), this._dateTimeService.getEndOfDay().toDate()];
    loading = false;
    financialYear: string = undefined;
    dataMonth: number;
    skipCount: number = 0;
  takeCount: number = 10;
  public groupedData: any[] = [];
  public groups: GroupDescriptor[] = [{ field: 'dataTypeName', dir:'asc' }];
  //public gridView: any[];

  public gridData: any[] = [];
  public gridView: DataResult = { data: [], total: 0 };
  //public gridView: any;
  //public groups: GroupDescriptor[] = [{ field: 'dataTypeName' }];

constructor(injector: Injector,
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _dataFieldRecordServiceProxy: DataFieldRecordServiceProxy,
    private _dataCategoryServiceProxy: DataCategoryServiceProxy,
  private _dateTimeService: DateTimeService) 
  { 
    super(injector);
  }

  ngOnInit(): void 
  {
    this._activatedRoute.params.subscribe((params: Params) => {
          this.category = params['cat'];
          this._dataCategoryServiceProxy.getNameById(this.category).subscribe((result) => {
      this.categoryName = result;
      });
    });
    this.getDataFieldRecordsByCategoryId(this.gridHelper.state, "component");

    //this.getData();
    
    //this.gridView = groupBy(this.data, this.groups);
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
        this.gridView = process(result.data, { group: this.groups });
  
  // لو بتستخدمي gridHelper لعرض البيانات:
  this.gridHelper.gridData = this.gridView; 
  
  this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataFieldRecordsByCategoryId(this.gridHelper.state);
  }  
}



