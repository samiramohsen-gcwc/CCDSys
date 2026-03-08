import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { DataTypeDto, DataTypeServiceProxy } from '@shared/service-proxies/service-proxies';
import { Router } from '@node_modules/@angular/router';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { finalize, map } from 'rxjs/operators';


@Component({
  selector: 'app-data-type',
  templateUrl: './data-type.component.html',
  styleUrls: ['./data-type.component.css']
})
export class DataTypeComponent extends AppComponentBase implements OnInit {

  constructor(injector: Injector,
    private _router: Router,
    private _dataTypeServiceProxy: DataTypeServiceProxy,) 
  { 
    super(injector);
  }

  ngOnInit(): void 
  {
    this.getDataTypes();
  }

  filterText: string = '';

  getDataTypes(event?: any) 
  {
    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();
    this._dataTypeServiceProxy.getDataTypes(
      this.filterText, this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataTypeDto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataTypes(this.gridHelper.state);
  }
}

