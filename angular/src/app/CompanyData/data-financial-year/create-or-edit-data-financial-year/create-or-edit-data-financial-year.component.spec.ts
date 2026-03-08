import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateOrEditDataFinancialYearComponent } from './create-or-edit-data-financial-year.component';

describe('CreateOrEditDataFinancialYearComponent', () => {
  let component: CreateOrEditDataFinancialYearComponent;
  let fixture: ComponentFixture<CreateOrEditDataFinancialYearComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CreateOrEditDataFinancialYearComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreateOrEditDataFinancialYearComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
