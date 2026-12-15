import { ComponentFixture, TestBed } from '@angular/core/testing';
import { RjxsDemo } from './rjxs-demo';

describe('RjxsDemo', () => {
  let component: RjxsDemo;
  let fixture: ComponentFixture<RjxsDemo>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [RjxsDemo],
    }).compileComponents();

    fixture = TestBed.createComponent(RjxsDemo);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
