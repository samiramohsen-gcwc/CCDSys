import { ComponentFixture, TestBed } from '@angular/core/testing';

import { CreateOrEditDataFieldsModalComponent } from './create-or-edit-data-field-modal.component';

describe('CreateOrEditDataFieldsModalComponent', () => {
  let component: CreateOrEditDataFieldsModalComponent;
  let fixture: ComponentFixture<CreateOrEditDataFieldsModalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ CreateOrEditDataFieldsModalComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(CreateOrEditDataFieldsModalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
