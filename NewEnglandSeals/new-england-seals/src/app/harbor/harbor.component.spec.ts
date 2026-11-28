import { ComponentFixture, TestBed } from '@angular/core/testing';
import { HarborComponent } from './harbor.component';

describe('HarborComponent', () => {
  let component: HarborComponent;
  let fixture: ComponentFixture<HarborComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [HarborComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(HarborComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
