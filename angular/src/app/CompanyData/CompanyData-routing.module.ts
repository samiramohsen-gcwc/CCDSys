import { NgModule } from '@angular/core';
import { RouterModule } from '@angular/router';
import { DataFieldRecordComponent } from './data-field-record/data-field-record.component';
import { DataFieldComponent } from './data-field/data-field.component';
import { DataCategoryComponent } from './data-category/data-category.component';
import { DataTypeComponent } from './data-type/data-type.component';
import { CreateOrEditDataFieldRecordsModalComponent } from './data-field-record/create-or-edit-data-field-record-modal/create-or-edit-data-field-record-modal.component';
import { AppRouteGuard } from '@app/shared/common/auth/auth-route-guard';
import { DataUnitComponent } from './data-unit/data-unit.component';
import { DataSourceComponent } from './data-source/data-source.component';
import { ShowDataFieldRecordComponent } from './data-field-record/show-data-field-record/show-data-field-record.component';
import { DataFinancialYearComponent } from './data-financial-year/data-financial-year.component';
import { CreateOrEditDataFinancialYearComponent } from './data-financial-year/create-or-edit-data-financial-year/create-or-edit-data-financial-year.component';


@NgModule({
  imports: [
    RouterModule.forChild([
      {
        path: '',
        children: [
          { path: '', redirectTo: 'home', pathMatch: 'full' },
          { path: '**', redirectTo: 'home' },

          { path: 'data-field-record', component: DataFieldRecordComponent, data: { permission: 'Pages.CompanyData' } },
          { path: 'data-field-record/create/:type', component: CreateOrEditDataFieldRecordsModalComponent, canActivate:[AppRouteGuard]  },
          { path: 'data-field-record/edit/:id', component: CreateOrEditDataFieldRecordsModalComponent, canActivate:[AppRouteGuard]  },
          { path: 'data-field-record/show/:cat', component: ShowDataFieldRecordComponent, canActivate:[AppRouteGuard]  },
          { path: 'data-financial-year', component: DataFinancialYearComponent, data: { permission: 'Pages.CompanyData' } },
          { path: 'data-financial-year/create', component: CreateOrEditDataFinancialYearComponent, canActivate:[AppRouteGuard]  },
          { path: 'data-financial-year/edit/:id', component: CreateOrEditDataFinancialYearComponent, canActivate:[AppRouteGuard]  },
          { path: 'data-field', component: DataFieldComponent, data: { permission: 'Pages.CompanyData' } },
          { path: 'data-source', component: DataSourceComponent, data: { permission: 'Pages.CompanyData' } },
          { path: 'data-category', component: DataCategoryComponent, data: { permission: 'Pages.CompanyData' } },
          { path: 'data-unit', component: DataUnitComponent, data: { permission: 'Pages.CompanyData' } },
          { path: 'data-type', component: DataTypeComponent, data: { permission: 'Pages.CompanyData' } }          
        ]
      },
    ],
    )
  ],
  exports: [RouterModule]
})
export class CompanyDataRoutingModule {
}
