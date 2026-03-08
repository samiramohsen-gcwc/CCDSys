import {Component, OnInit, ViewChild, Injector, Output, EventEmitter, ElementRef} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import { CreateOrUpdateDataUnitDto, DataUnitServiceProxy } from '@shared/service-proxies/service-proxies';
import {finalize} from 'rxjs/operators';
import {Modal} from 'bootstrap';
import { appModuleAnimation } from '@shared/animations/routerTransition';

@Component({
  selector: 'app-create-or-edit-data-unit-modal',
  templateUrl: './create-or-edit-data-unit-modal.component.html',
  styleUrls: ['./create-or-edit-data-unit-modal.component.css'],
      animations: [appModuleAnimation()]
})
export class CreateOrEditDataUnitsModalComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditModal', {static: true}) modalEl: ElementRef;
  modal: Modal;
  @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

  active = false;
  saving = false;

  Unit: CreateOrUpdateDataUnitDto = new CreateOrUpdateDataUnitDto();

  constructor(Injector: Injector, 
    private _unitServiceProxy: DataUnitServiceProxy) {
    super(Injector);

  }

  ngOnInit() {
    this.modal = new Modal(this.modalEl.nativeElement)
  }

  show(UnitId?: string): void {
    if (!UnitId) {
      this.Unit = new CreateOrUpdateDataUnitDto();
      this.Unit.id = UnitId;

      this.active = true;
      this.modal.show();
    } else {
      this._unitServiceProxy.getForEdit(UnitId).subscribe(result => {
        this.Unit = result;

        this.active = true;
        this.modal.show();
      });
    }

  }

  save(): void {
    this._unitServiceProxy.createOrEdit(this.Unit)
      .pipe(finalize(() => {
        this.saving = false;
      }))
      .subscribe(result => {
        this.notify.info(this.l('SavedSuccessfully'));
        this.close();
        this.modalSave.emit(null);
      });
  }

  close(): void {
    this.active = false;
    this.modal.hide();
  }
}

