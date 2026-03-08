import { AppComponentBase } from '@shared/common/app-component-base';
import {Component, OnInit, ViewChild, Injector, Output, EventEmitter, ElementRef, Input} from '@angular/core';
import { ActivatedRoute, Params, Router } from '@node_modules/@angular/router';
import {CreateOrUpdateDataFieldRecordDto, DataFieldRecordServiceProxy} from '@shared/service-proxies/service-proxies';
import {finalize} from 'rxjs/operators';
import { appModuleAnimation } from '@shared/animations/routerTransition';
import * as moment from 'moment';

@Component({
  selector: 'app-create-or-edit-data-field-record-modal',
  templateUrl: './create-or-edit-data-field-record-modal.component.html',
  styleUrls: ['./create-or-edit-data-field-record-modal.component.css'],
  animations: [appModuleAnimation()]
})
export class CreateOrEditDataFieldRecordsModalComponent extends AppComponentBase implements OnInit {
  @ViewChild('createOrEditModal', {static: true}) modalEl: ElementRef;
  @Input() type:string ;
  //modal: Modal;
  @Output() modalSave: EventEmitter<any> = new EventEmitter<any>();

  active = false;
  saving = false;
  selectedCategoryId: string;
  selectedMonth :  string;
  selectedQuarter :  string;

  FieldRecord : CreateOrUpdateDataFieldRecordDto = new CreateOrUpdateDataFieldRecordDto();
  //Index : number;

  constructor(Injector: Injector, 
    private _router: Router,
    private _activatedRoute: ActivatedRoute,
    private _dataFieldRecordServiceProxy: DataFieldRecordServiceProxy) {
    super(Injector);

  }

  ngOnInit() {
    //this.modal = new Modal(this.modalEl.nativeElement)
    this.FieldRecord = new CreateOrUpdateDataFieldRecordDto();
    this._activatedRoute.params.subscribe((params: Params) => {
      let fieldRecordId = params['id'];
      this.type = params['type'];
      this.FieldRecord.dataTypeId = this.type;
      if (fieldRecordId !== undefined) {
        this.getForEdit(fieldRecordId)
      } else {
        //this.createBtn = true;
      }
    });
    debugger
    console.log(this.type)
    //this.Index = index
  }

  show(FieldRecordId?: string): void {
    if (!FieldRecordId) {
      this.FieldRecord = new CreateOrUpdateDataFieldRecordDto();
      this.FieldRecord.id = FieldRecordId;

      this.active = true;
      //this.modal.show();
    } else {
      this._dataFieldRecordServiceProxy.getForEdit(FieldRecordId).subscribe(result => {
        this.FieldRecord = result;

        this.active = true;
        //this.modal.show();
      });
    }

  }

  getForEdit(fieldRecordId: string) {
    this.active = true;
    this._dataFieldRecordServiceProxy.getForEdit(fieldRecordId).subscribe((result) => {
      this.FieldRecord = result;
      debugger;
      //console.log("date is " + this.FieldRecord.dataFieldDate.date().toString())
      this.type = this.FieldRecord.dataTypeId;
      this.selectedCategoryId = result.dataCategoryId;
      this.selectedMonth = result.dataMonth.toString();
      this.selectedQuarter = result.quarter.toString();
    });
  }

  save(): void {
    debugger;
    if(this.type != '1')
      this.FieldRecord.dataMonth = 0;
    else
      this.FieldRecord.dataMonth = parseInt( this.selectedMonth);

    if(this.type != '2')
      this.FieldRecord.quarter = 0;
    else
      this.FieldRecord.quarter = parseInt( this.selectedQuarter);

    this._dataFieldRecordServiceProxy.createOrEdit(this.FieldRecord)
      .pipe(finalize(() => {
        this.saving = false;
      }))
      .subscribe(result => {
        this.notify.info(this.l('SavedSuccessfully'));
        this._router.navigate(['/app/CompanyData/data-field-record']);
      });
  }

  close(): void {
    this.active = false;
  }
}


