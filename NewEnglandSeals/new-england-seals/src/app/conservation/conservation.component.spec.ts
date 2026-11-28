import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ConservationComponent } from './conservation.component';

describe('ConservationComponent', () => {
  let component: ConservationComponent;
  let fixture: ComponentFixture<ConservationComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [ConservationComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ConservationComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
