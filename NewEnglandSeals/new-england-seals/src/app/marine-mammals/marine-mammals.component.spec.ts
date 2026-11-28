import { ComponentFixture, TestBed } from '@angular/core/testing';
import { MarineMammalsComponent } from './marine-mammals.component';

describe('MarineMammalsComponent', () => {
  let component: MarineMammalsComponent;
  let fixture: ComponentFixture<MarineMammalsComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [MarineMammalsComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(MarineMammalsComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
