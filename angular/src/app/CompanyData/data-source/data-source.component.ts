import { AppComponentBase } from '@shared/common/app-component-base';
import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { finalize, map } from 'rxjs/operators';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { Router } from '@angular/router';
import { DataSourceServiceProxy, CreateOrUpdateDataSourceDto, DataSourceDto,
  } from '@shared/service-proxies/service-proxies';
import { CreateOrEditDataSourcesModalComponent } from './create-or-edit-data-source-modal/create-or-edit-data-source-modal.component';


@Component({
  selector: 'app-data-source',
  templateUrl: './data-Source.component.html',
  styleUrls: ['./data-source.component.css'],
    animations: [appModuleAnimation()]
})

export class DataSourceComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditDataSourcesModal', { static: true }) createOrEditDataSourceModal: CreateOrEditDataSourcesModalComponent;
  
  constructor(injector: Injector,
    private _router: Router,
    private _sourceServiceProxy: DataSourceServiceProxy,) 
  { 
    super(injector);
  }

  ngOnInit(): void 
  {
    this.getDataSources();
  }

  filterText: string = '';

  getDataSources(event?: any) 
  {
    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();
    this._sourceServiceProxy.getDataSources(
      this.filterText, this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataSourceDto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataSources(this.gridHelper.state);
  }

  createSource(): void {
    this.createOrEditDataSourceModal.show();
  }

  editSource(id: string) 
  {
    this.createOrEditDataSourceModal.show(id);
  }

  deleteSource(Source: DataSourceDto): void 
  {
    const confirmationMessage = this.l('SourceDeleteWarning', Source.name);

    this.message.confirm(
      confirmationMessage,
      this.l('AreYouSure'),
      (isConfirmed) => {
        if (isConfirmed) {
          this._sourceServiceProxy.delete(Source.id)
            .subscribe(
                () => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted', Source.name));
                },
                (error) => {
                    // Handle error, if any
                    console.error('Error deleting Source:', error);
                    this.notify.error(this.l('ErrorOccurred'));
                }
            );
          }
        }
    );
  }

}
