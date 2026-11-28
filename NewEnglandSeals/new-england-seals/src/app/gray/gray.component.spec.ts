import { ComponentFixture, TestBed } from '@angular/core/testing';
import { GrayComponent } from './gray.component';

describe('GrayComponent', () => {
  let component: GrayComponent;
  let fixture: ComponentFixture<GrayComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [GrayComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(GrayComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
