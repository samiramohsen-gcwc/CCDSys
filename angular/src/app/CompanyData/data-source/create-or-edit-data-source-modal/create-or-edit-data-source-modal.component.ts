import {Component, OnInit, ViewChild, Injector, Output, EventEmitter, ElementRef} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {  CreateOrUpdateDataSourceDto, DataSourceServiceProxy} from '@shared/service-proxies/service-proxies';
import {finalize} from 'rxjs/operators';
import {Modal} from 'bootstrap';
import { appModuleAnimation } from '@shared/animations/routerTransition';

@Component({
  selector: 'app-create-or-edit-data-source-modal',
  templateUrl: './create-or-edit-data-source-modal.component.html',
  styleUrls: ['./create-or-edit-data-source-modal.component.css'],
      animations: [appModuleAnimation()]
})
export class CreateOrEditDataSourcesModalComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditModal', {static: true}) modalEl: ElementRef;
  modal: Modal;
  @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

  active = false;
  saving = false;

  Source: CreateOrUpdateDataSourceDto = new CreateOrUpdateDataSourceDto();

  constructor(Injector: Injector, 
    private _sourceServiceProxy: DataSourceServiceProxy) {
    super(Injector);

  }

  ngOnInit() {
    this.modal = new Modal(this.modalEl.nativeElement)
  }

  show(SourceId?: string): void {
    if (!SourceId) {
      this.Source = new CreateOrUpdateDataSourceDto();
      this.Source.id = SourceId;

      this.active = true;
      this.modal.show();
    } else {
      this._sourceServiceProxy.getForEdit(SourceId).subscribe(result => {
        this.Source = result;

        this.active = true;
        this.modal.show();
      });
    }

  }

  save(): void {
    this._sourceServiceProxy.createOrEdit(this.Source)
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

