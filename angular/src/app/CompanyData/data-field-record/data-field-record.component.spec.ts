import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DataFieldRecordComponent } from './data-field-record.component';

describe('DataFieldRecordComponent', () => {
  let component: DataFieldRecordComponent;
  let fixture: ComponentFixture<DataFieldRecordComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ DataFieldRecordComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(DataFieldRecordComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
