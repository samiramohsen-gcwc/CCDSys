import { AppComponentBase } from '@shared/common/app-component-base';
import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { finalize, map } from 'rxjs/operators';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { Router } from '@angular/router';
import { DataUnitServiceProxy,
    DataUnitDto,
    CreateOrUpdateDataUnitDto,
  } from '@shared/service-proxies/service-proxies';
import { CreateOrEditDataUnitsModalComponent } from './create-or-edit-data-unit-modal/create-or-edit-data-unit-modal.component';


@Component({
  selector: 'app-data-unit',
  templateUrl: './data-unit.component.html',
  styleUrls: ['./data-unit.component.css'],
    animations: [appModuleAnimation()]
})

export class DataUnitComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditDataUnitsModal', { static: true }) createOrEditDataUnitModal: CreateOrEditDataUnitsModalComponent;
  
  constructor(injector: Injector,
    private _router: Router,
    private _unitServiceProxy: DataUnitServiceProxy,) 
  { 
    super(injector);
  }

  ngOnInit(): void 
  {
    this.getDataUnits();
  }

  filterText: string = '';

  getDataUnits(event?: any) 
  {
    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();
    this._unitServiceProxy.getDataUnits(
      this.filterText, this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataUnitDto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataUnits(this.gridHelper.state);
  }

  createUnit(): void {
    this.createOrEditDataUnitModal.show();
  }

  editUnit(id: string) 
  {
    this.createOrEditDataUnitModal.show(id);
  }

  deleteUnit(Unit: DataUnitDto): void 
  {
    const confirmationMessage = this.l('UnitDeleteWarning', Unit.name);

    this.message.confirm(
      confirmationMessage,
      this.l('AreYouSure'),
      (isConfirmed) => {
        if (isConfirmed) {
          this._unitServiceProxy.delete(Unit.id)
            .subscribe(
                () => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted', Unit.name));
                },
                (error) => {
                    // Handle error, if any
                    console.error('Error deleting Unit:', error);
                    this.notify.error(this.l('ErrorOccurred'));
                }
            );
          }
        }
    );
  }

}
