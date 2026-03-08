import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CreateOrEditDataFieldsModalComponent } from './create-or-edit-data-field-modal/create-or-edit-data-field-modal.component';
import { DataFieldDto, DataFieldServiceProxy, CreateOrUpdateDataFieldDto } from '@shared/service-proxies/service-proxies';
import { Router } from '@node_modules/@angular/router';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { finalize, map } from 'rxjs/operators';
import { appModuleAnimation } from '@shared/animations/routerTransition';

@Component({
  selector: 'app-data-field',
  templateUrl: './data-field.component.html',
  styleUrls: ['./data-field.component.css'],
      animations: [appModuleAnimation()]
})
export class DataFieldComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditDataFieldsModal', { static: true }) createOrEditDataFieldsModal: CreateOrEditDataFieldsModalComponent;
  
  constructor(injector: Injector,
    private _router: Router,
    private _dataFieldServiceProxy: DataFieldServiceProxy,) 
  { 
    super(injector);
  }

  ngOnInit(): void 
  {
    this.getDataFields();
  }

  filterText: string = '';
  type: number;
  category: string = undefined;
  source: string=undefined;
  unit: string=undefined;

  getDataFields(event?: any) 
  {
    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();
    this._dataFieldServiceProxy.getDataFields(
      this.filterText, this.category, this.type, this.source, this.unit,
      this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataFieldDto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataFields(this.gridHelper.state);
  }

  createDataField(): void {
    this.createOrEditDataFieldsModal.show();
  }

  editDataField(id: string) 
  {
    this.createOrEditDataFieldsModal.show(id);
  }

  deleteDataField(Field: DataFieldDto): void 
  {
    const confirmationMessage = this.l('FieldDeleteWarning', Field.name);

    this.message.confirm(
      confirmationMessage,
      this.l('AreYouSure'),
      (isConfirmed) => {
        if (isConfirmed) {
          this._dataFieldServiceProxy.delete(Field.id)
            .subscribe(
                () => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted', Field.name));
                },
                (error) => {
                    // Handle error, if any
                    console.error('Error deleting Network:', error);
                    this.notify.error(this.l('ErrorOccurred'));
                }
            );
          }
        }
    );
  }

}

