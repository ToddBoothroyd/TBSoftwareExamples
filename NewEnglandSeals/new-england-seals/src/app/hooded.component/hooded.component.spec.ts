import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HoodedComponent } from './hooded.component';

describe('HoodedComponent', () => {
  let component: HoodedComponent;
  let fixture: ComponentFixture<HoodedComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HoodedComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(HoodedComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
