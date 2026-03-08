import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SubGridDataComponent } from './sub-grid-data.component';

describe('SubGridDataComponent', () => {
  let component: SubGridDataComponent;
  let fixture: ComponentFixture<SubGridDataComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SubGridDataComponent ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(SubGridDataComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
