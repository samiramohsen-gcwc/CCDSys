import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateOrEditDataFieldRecordsModalComponent } from './create-or-edit-data-field-record-modal.component';

describe('CreateOrEditNetworksModalComponent', () => {
  let component: CreateOrEditDataFieldRecordsModalComponent;
  let fixture: ComponentFixture<CreateOrEditDataFieldRecordsModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CreateOrEditDataFieldRecordsModalComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreateOrEditDataFieldRecordsModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
