import {Component, Injector, ChangeDetectionStrategy} from '@angular/core';
import {AppComponentBase} from '@shared/common/app-component-base';
import {appModuleAnimation} from '@shared/animations/routerTransition';
import {AppConsts} from '@shared/AppConsts';
import { 
    DropDownTypeDto,
    CommonLookupServiceProxy, } from '@shared/service-proxies/service-proxies';
import { Router } from '@node_modules/@angular/router';

@Component({
    templateUrl: './home.component.html',
    animations: [appModuleAnimation()],
    //changeDetection: ChangeDetectionStrategy.OnPush,
/*    styles: [`
        @import url('http://kendo.cdn.telerik.com/2021.3.1109/styles/kendo.common.min.css');
        @import url('http://kendo.cdn.telerik.com/2021.3.1109/styles/kendo.materialblack.min.css');
    `]*/
})
export class HomeComponent extends AppComponentBase {
DataCategory: DropDownTypeDto[] = [];
trackById = (_: number, item: { id: number }) => item.id;

    constructor(injector: Injector,private _router: Router,
        private _commonLookupService: CommonLookupServiceProxy) 
    { 
        super(injector);
    }
        ngOnInit(): void 
        {
            this.getDataCategories();
            // for(let i of this.DataCategory)
            // console.log(i.value);
        }
        
       //filterText: string = '';
        
    getDataCategories() {
    this.DataCategory = [];
    this._commonLookupService.getDataCategoriesForCombobox()
    .subscribe((result) => {
        this.DataCategory = result;
    });
}
    showDataFieldRecord(cat:string): void {
    debugger;
    this._router.navigate(['/app/CompanyData/data-field-record/show',cat]);
    }  
}
