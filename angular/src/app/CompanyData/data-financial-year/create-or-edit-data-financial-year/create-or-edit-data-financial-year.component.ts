import { Component, ElementRef, EventEmitter, Input, OnInit, Output, ViewChild, Injector } from '@angular/core';
import { ActivatedRoute, Params, Router } from '@node_modules/@angular/router';
import { finalize } from '@node_modules/rxjs/operators';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CreateOrUpdateDataFinancialYearDto, DataFinancialYearServiceProxy } from '@shared/service-proxies/service-proxies';
import * as moment from 'moment-timezone';

@Component({
  selector: 'app-create-or-edit-data-financial-year',
  templateUrl: './create-or-edit-data-financial-year.component.html',
  styleUrls: ['./create-or-edit-data-financial-year.component.css']
})
export class CreateOrEditDataFinancialYearComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditModal', {static: true}) modalEl: ElementRef;
  @Input() type:string ;
  @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

  active = false;
  saving = false;
  FinancialYear : CreateOrUpdateDataFinancialYearDto = new CreateOrUpdateDataFinancialYearDto();
  //Index : number;
  selectedDateFrom = new Date();
  selectedDateTo = new Date();

  constructor(Injector: Injector, 
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _dataFinancialYearServiceProxy: DataFinancialYearServiceProxy) {
    super(Injector);

  }

  ngOnInit() {
    //this.modal = new Modal(this.modalEl.nativeElement)
    this.FinancialYear = new CreateOrUpdateDataFinancialYearDto();
    this._activatedRoute.params.subscribe((params: Params) => {
      let financialYearId = params['id'];
      
      if (financialYearId !== undefined) {
        this.getForEdit(financialYearId)
      } else { }
    });
    debugger
    console.log(this.type)
  }

  show(FinancialYearId?: string): void {
    if (!FinancialYearId) {
      this.FinancialYear = new CreateOrUpdateDataFinancialYearDto();
      this.FinancialYear.id = FinancialYearId;

      this.active = true;
    } else {
      this._dataFinancialYearServiceProxy.getForEdit(FinancialYearId).subscribe(result => {
        this.FinancialYear = result;

        this.active = true;
      });
    }

  }

  getForEdit(financialYearId: string) {
    this.active = true;
    this._dataFinancialYearServiceProxy.getForEdit(financialYearId).subscribe((result) => {
      this.FinancialYear = result;
      
    this.selectedDateFrom = result.dateFrom.toDate();
    this.selectedDateTo = result.dateTo.toDate();

      debugger;      
    });
  }

  save(): void {
    this.FinancialYear.dateFrom = moment(this.selectedDateFrom);
    this.FinancialYear.dateTo = moment(this.selectedDateTo);

    this._dataFinancialYearServiceProxy.createOrEdit(this.FinancialYear)
      .pipe(finalize(() => {
        this.saving = false;
      }))
      .subscribe(result => {
        this.notify.info(this.l('SavedSuccessfully'));
        this._router.navigate(['/app/CompanyData/data-financial-year']);
      });
  }

  close(): void {
    this.active = false;
  }
}
