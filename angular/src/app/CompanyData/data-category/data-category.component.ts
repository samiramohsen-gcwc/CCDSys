import { AppComponentBase } from '@shared/common/app-component-base';
import { Component, Injector, OnInit, ViewChild } from '@angular/core';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import { finalize, map } from 'rxjs/operators';
import { GridDataResult } from '@node_modules/@progress/kendo-angular-grid';
import { Router } from '@angular/router';
import { DataCategoryServiceProxy,
    DataCategoryDto,
    CreateOrUpdateDataCategoryDto,
  } from '@shared/service-proxies/service-proxies';
import { CreateOrEditDataCategoriesModalComponent } from './create-or-edit-data-category-modal/create-or-edit-data-category-modal.component';


@Component({
  selector: 'app-data-category',
  templateUrl: './data-category.component.html',
  styleUrls: ['./data-category.component.css'],
    animations: [appModuleAnimation()]
})

export class DataCategoryComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditDataCategoriesModal', { static: true }) createOrEditDataCategoryModal: CreateOrEditDataCategoriesModalComponent;
  
  constructor(injector: Injector,
    private _router: Router,
    private _categoryServiceProxy: DataCategoryServiceProxy,) 
  { 
    super(injector);
  }

  ngOnInit(): void 
  {
    this.getDataCategories();
  }

  filterText: string = '';

  getDataCategories(event?: any) 
  {
    this.gridHelper.state = event;
    if (this.gridHelper.shouldResetPaging(event)) {
        this.gridHelper.state = this.gridHelper.defaultState;
    }
    this.gridHelper.showLoadingIndicator();
    this._categoryServiceProxy.getDataCategories(
      this.filterText, this.gridHelper.getSorting(this.gridHelper.state.sort), this.gridHelper.state.take, this.gridHelper.state.skip)
      .pipe(
          map(result => ({ data: result.items as DataCategoryDto[], total: result.totalCount } as GridDataResult)),
          finalize(() => this.gridHelper.hideLoadingIndicator())
      ).subscribe(result => {
          this.gridHelper.gridData = result;
          this.gridHelper.hideLoadingIndicator();
      }
    );
  }

  reloadPage(): void {
    this.getDataCategories(this.gridHelper.state);
  }

  createCategory(): void {
    this.createOrEditDataCategoryModal.show();
  }

  editCategory(id: string) 
  {
    this.createOrEditDataCategoryModal.show(id);
  }

  deleteCategory(Category: DataCategoryDto): void 
  {
    const confirmationMessage = this.l('CategoryDeleteWarning', Category.name);

    this.message.confirm(
      confirmationMessage,
      this.l('AreYouSure'),
      (isConfirmed) => {
        if (isConfirmed) {
          this._categoryServiceProxy.delete(Category.id)
            .subscribe(
                () => {
                    this.reloadPage();
                    this.notify.success(this.l('SuccessfullyDeleted', Category.name));
                },
                (error) => {
                    // Handle error, if any
                    console.error('Error deleting Category:', error);
                    this.notify.error(this.l('ErrorOccurred'));
                }
            );
          }
        }
    );
  }

}
