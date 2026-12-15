import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BehaviorSubjectDemo } from './behavior-subject-demo';

describe('BehaviorSubjectDemo', () => {
  let component: BehaviorSubjectDemo;
  let fixture: ComponentFixture<BehaviorSubjectDemo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [BehaviorSubjectDemo],
    }).compileComponents();

    fixture = TestBed.createComponent(BehaviorSubjectDemo);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
