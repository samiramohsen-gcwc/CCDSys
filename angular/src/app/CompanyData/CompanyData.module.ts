import {NgModule} from '@angular/core';
import {CommonModule} from '@angular/common';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import {CompanyDataRoutingModule} from './CompanyData-routing.module';
import {SubheaderModule} from '@app/shared/common/sub-header/subheader.module';
import {AppSharedModule} from '@app/shared/app-shared.module';
import {BsDatepickerModule} from 'ngx-bootstrap/datepicker';
import {BsDropdownModule} from 'ngx-bootstrap/dropdown';
import {ModalModule} from 'ngx-bootstrap/modal';
import {ColumnResizingService, ExcelModule, GridModule, SharedModule} from '@progress/kendo-angular-grid';
import {UtilsModule} from '@shared/utils/utils.module';
import {NgChartsModule} from 'ng2-charts';
import {PopoverModule} from 'ngx-bootstrap/popover';
import {TabsModule} from 'ngx-bootstrap/tabs';
import {TooltipModule} from 'ngx-bootstrap/tooltip';
import {NgxGraphModule} from '@node_modules/@swimlane/ngx-graph';
import {MatExpansionModule} from '@angular/material/expansion';
import { MatFormFieldModule } from '@angular/material/form-field';
import { FormsModule } from '@node_modules/@angular/forms';
import { MatTableModule } from '@angular/material/table';
import { MatCardModule } from '@angular/material/card';
import { DataTypeComponent } from './data-type/data-type.component';
import { DataCategoryComponent } from './data-category/data-category.component';
import { DataFieldComponent } from './data-field/data-field.component';
import { DataFieldRecordComponent } from './data-field-record/data-field-record.component';
import { CreateOrEditDataCategoriesModalComponent } from './data-category/create-or-edit-data-category-modal/create-or-edit-data-category-modal.component';
import { CreateOrEditDataFieldsModalComponent } from './data-field/create-or-edit-data-field-modal/create-or-edit-data-field-modal.component';
import { CreateOrEditDataFieldRecordsModalComponent } from './data-field-record/create-or-edit-data-field-record-modal/create-or-edit-data-field-record-modal.component';
import { DataUnitComponent } from './data-unit/data-unit.component';
import { CreateOrEditDataUnitsModalComponent } from './data-unit/create-or-edit-data-unit-modal/create-or-edit-data-unit-modal.component';
import { DataSourceComponent } from './data-source/data-source.component';
import { CreateOrEditDataSourcesModalComponent } from './data-source/create-or-edit-data-source-modal/create-or-edit-data-source-modal.component';
import { ShowDataFieldRecordComponent } from './data-field-record/show-data-field-record/show-data-field-record.component';
import { DataFinancialYearComponent } from './data-financial-year/data-financial-year.component';
import { CreateOrEditDataFinancialYearComponent } from './data-financial-year/create-or-edit-data-financial-year/create-or-edit-data-financial-year.component';
import { SubGridDataComponent } from './data-field-record/show-data-field-record/sub-grid-data/sub-grid-data.component';

@NgModule({
  declarations: [
    DataTypeComponent,
    CreateOrEditDataCategoriesModalComponent,
    CreateOrEditDataFieldsModalComponent,
    CreateOrEditDataFieldRecordsModalComponent,
    CreateOrEditDataUnitsModalComponent,
    CreateOrEditDataSourcesModalComponent,
    CreateOrEditDataFinancialYearComponent,
    DataCategoryComponent,
    DataUnitComponent,
    DataSourceComponent,
    DataFieldComponent,
    DataFinancialYearComponent,
    DataFieldRecordComponent,
    ShowDataFieldRecordComponent,
    SubGridDataComponent
  ],
  imports: [       
    FormsModule,                
    CommonModule,
    CompanyDataRoutingModule,
    SubheaderModule,
    ModalModule.forRoot(),
    TabsModule.forRoot(),
    TooltipModule.forRoot(),
    PopoverModule.forRoot(),
    BsDropdownModule.forRoot(),
    BsDatepickerModule.forRoot(),
    NgChartsModule,
    UtilsModule,
    SharedModule,
    AppSharedModule,
    NgxGraphModule,
    MatExpansionModule,
    MatFormFieldModule,
    ExcelModule,
    MatTableModule,
    MatCardModule,
    GridModule 
  ],
  // exports: [
  //   NetworksComponent,
  //   NoticesComponent,
  //   NoticeTypesComponent,
  //   PipeDiametersComponent,
  //   TakenActionsComponent,
  //   CreateOrEditNetworksModalComponent,
  //   CreateOrEditNoticeTypesModalComponent,
  //   CreateOrEditpipeDiametersModalComponent,
  //   CreateOrEditTakenActionsModalComponent,
  //   CreateOrEditNoticesModalComponent
  // ]
  providers: [ColumnResizingService,]
})
export class CompanyDataModule {
}
