import { AppComponentBase } from '@shared/common/app-component-base';
import {Component, OnInit, ViewChild, Injector, Output, EventEmitter, ElementRef} from '@angular/core';
import {CreateOrUpdateDataFieldDto, DataFieldServiceProxy} from '@shared/service-proxies/service-proxies';
import {finalize} from 'rxjs/operators';
import {Modal} from 'bootstrap';
import { appModuleAnimation } from '@shared/animations/routerTransition';


@Component({
  selector: 'app-create-or-edit-data-field-modal',
  templateUrl: './create-or-edit-data-field-modal.component.html',
  styleUrls: ['./create-or-edit-data-field-modal.component.css'],
      animations: [appModuleAnimation()]
})
export class CreateOrEditDataFieldsModalComponent  extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditModal', {static: true}) modalEl: ElementRef;
  modal: Modal;
  @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

  active = false;
  saving = false;

  Field : CreateOrUpdateDataFieldDto = new CreateOrUpdateDataFieldDto();

  constructor(Injector: Injector, 
    private _dataFieldServiceProxy: DataFieldServiceProxy) {
    super(Injector);

  }

  ngOnInit() {
    this.modal = new Modal(this.modalEl.nativeElement)
    console.log(';test')
  }

  show(FieldId?: string): void {
    if (!FieldId) {
      this.Field = new CreateOrUpdateDataFieldDto();
      this.Field.id = FieldId;

      this.active = true;
      this.modal.show();
    } else {
      this._dataFieldServiceProxy.getForEdit(FieldId).subscribe(result => {
        this.Field = result;

        this.active = true;
        this.modal.show();
      });
    }

  }

  save(): void {
    console.log('test')
    this.saving = true;
    this._dataFieldServiceProxy.createOrEdit(this.Field)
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

