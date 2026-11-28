import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BeardedComponent } from './bearded.component';

describe('BeardedComponent', () => {
  let component: BeardedComponent;
  let fixture: ComponentFixture<BeardedComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BeardedComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(BeardedComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
