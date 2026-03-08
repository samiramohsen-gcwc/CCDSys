import { ComponentFixture, TestBed } from '@angular/core/testing';

import { ShowDataFieldRecordComponent } from './show-data-field-record.component';

describe('ShowDataFieldRecordComponent', () => {
  let component: ShowDataFieldRecordComponent;
  let fixture: ComponentFixture<ShowDataFieldRecordComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ ShowDataFieldRecordComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(ShowDataFieldRecordComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
