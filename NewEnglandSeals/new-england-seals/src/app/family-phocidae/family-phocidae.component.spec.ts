import { ComponentFixture, TestBed } from '@angular/core/testing';
import { FamilyPhocidaeComponent } from './family-phocidae.component';

describe('FamilyPhocidaeComponent', () => {
  let component: FamilyPhocidaeComponent;
  let fixture: ComponentFixture<FamilyPhocidaeComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FamilyPhocidaeComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(FamilyPhocidaeComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
