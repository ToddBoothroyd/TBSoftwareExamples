import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RingedComponent } from './ringed.component';

describe('RingedComponent', () => {
  let component: RingedComponent;
  let fixture: ComponentFixture<RingedComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RingedComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(RingedComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
