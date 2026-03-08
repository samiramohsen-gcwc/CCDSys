import {Component, OnInit, ViewChild, Injector, Output, EventEmitter, ElementRef} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {DataCategoryServiceProxy, CreateOrUpdateDataCategoryDto} from '@shared/service-proxies/service-proxies';
import {finalize} from 'rxjs/operators';
import {Modal} from 'bootstrap';
import { appModuleAnimation } from '@shared/animations/routerTransition';

@Component({
  selector: 'app-create-or-edit-data-category-modal',
  templateUrl: './create-or-edit-data-category-modal.component.html',
  styleUrls: ['./create-or-edit-data-category-modal.component.css'],
      animations: [appModuleAnimation()]
})
export class CreateOrEditDataCategoriesModalComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditModal', {static: true}) modalEl: ElementRef;
  modal: Modal;
  @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

  active = false;
  saving = false;

  Category: CreateOrUpdateDataCategoryDto = new CreateOrUpdateDataCategoryDto();

  constructor(Injector: Injector, 
    private _categoryServiceProxy: DataCategoryServiceProxy) {
    super(Injector);

  }

  ngOnInit() {
    this.modal = new Modal(this.modalEl.nativeElement)
  }

  show(CategoryId?: string): void {
    if (!CategoryId) {
      this.Category = new CreateOrUpdateDataCategoryDto();
      this.Category.id = CategoryId;

      this.active = true;
      this.modal.show();
    } else {
      this._categoryServiceProxy.getForEdit(CategoryId).subscribe(result => {
        this.Category = result;

        this.active = true;
        this.modal.show();
      });
    }

  }

  save(): void {
    this._categoryServiceProxy.createOrEdit(this.Category)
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

