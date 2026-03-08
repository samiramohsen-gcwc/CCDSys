import {
  AfterViewChecked,
  ChangeDetectorRef,
  Component, EventEmitter,
  forwardRef,
  Injector,
  Input, OnChanges,
  OnInit, Output, SimpleChanges
} from '@angular/core';
import { AppComponentBase } from '@shared/common/app-component-base';
import { CommonLookupServiceProxy, DropDownTypeDto } from '@shared/service-proxies/service-proxies';
import * as _ from 'lodash';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

@Component({
  selector: 'data-financial-year-combo',
  providers: [{
    provide: NG_VALUE_ACCESSOR,
    useExisting: forwardRef(() => DataFinancialYearComboComponent),
    multi: true
  }],
  template: `
    <kendo-combobox
      class="w-100"
      name="DataFinancialYearCombobox"
      
      [disabled]="isDisabled"
      [data]="DataFinancialYear"
      [placeholder]="l('SelectWithThreeDot')"
      [textField]="'label'"
      [valueField]="'value'"
      [valuePrimitive]="true"
      [virtual]="{ itemHeight: 28, pageSize: 10 }"
      (valueChange)="writeValue($event)"
      [(ngModel)]="selectValue">
    </kendo-combobox>`
})
export class DataFinancialYearComboComponent extends AppComponentBase implements OnInit, ControlValueAccessor, OnChanges, AfterViewChecked {
  DataFinancialYear: DropDownTypeDto[] = [];
  private isInitialLoad = true;
  private _selectValue: number;
  private _onTouchedCallback: () => {};
  private _onChangeCallback: (_: any) => {};
  isDisabled: Boolean;
  hasValue: boolean;
  @Input() typeId: string; 
  @Input() categoryId: string;
  @Output() dataItemChange = new EventEmitter<any>();

  constructor(
    injector: Injector,
    private _commonLookupService: CommonLookupServiceProxy,
    private cdRef: ChangeDetectorRef) {
    super(injector);
  }

  ngOnInit(): void {
    this.getDataFinancialYears();
  }


  getDataFinancialYears() {
    this.DataFinancialYear = [];
    this._commonLookupService.getDataFinancialYearsForCombobox()
      .subscribe((result) => {
        this.DataFinancialYear = result;
      });
  }

  get selectValue(): any {
    return this._selectValue;
  }

  set selectValue(value: any) {
    if (value !== this._selectValue) {
      this._selectValue = value;
      this._onChangeCallback(value);
    }
    this.hasValue = (value != null && value.length > 0);
    this._onTouchedCallback();
  }


  //From ControlValueAccessor interface
  writeValue(value: any) {
    this._selectValue = value;
    const dataItem = this.DataFinancialYear.find(item => item.value === value);
    if (dataItem) {
      this.dataItemChange.emit(dataItem);
    }
  }

  //From ControlValueAccessor interface
  registerOnChange(fn: any) {
    this._onChangeCallback = fn;
  }

  //From ControlValueAccessor interface
  registerOnTouched(fn: any) {
    this._onTouchedCallback = fn;
  }

  setDisabledState(isDisabled: boolean) {
    this.isDisabled = isDisabled;
  }

  ngAfterViewChecked() {
    this.cdRef.detectChanges();
  }

  ngOnChanges(changes: SimpleChanges): void {  }
}
