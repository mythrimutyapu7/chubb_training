import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Temperature } from './temperature';
import { describe, it, expect, beforeEach } from 'vitest';

describe('Temperature Component', () => {

  let component: Temperature;
  let fixture: ComponentFixture<Temperature>;

  beforeEach(async () => {

    await TestBed.configureTestingModule({
      imports: [Temperature]
    }).compileComponents();

    fixture = TestBed.createComponent(Temperature);
    component = fixture.componentInstance;

    fixture.detectChanges();
  });

  // Test Case 1
  it('should create the component', () => {
    expect(component).toBeTruthy();
  });

  // Test Case 2
  it('should have initial temperature as 24', () => {
    expect(component.temperature).toBe(24);
  });

  // Test Case 3
  it('should increase temperature by 1', () => {
    component.increase();
    expect(component.temperature).toBe(25);
  });

  // Test Case 4
  it('should decrease temperature by 1', () => {
    component.decrease();
    expect(component.temperature).toBe(23);
  });

  // Test Case 5
  it('should reset temperature to 24', () => {
    component.increase();
    component.increase();
    component.reset();

    expect(component.temperature).toBe(24);
  });

  // Test Case 6
  it('should not increase temperature above 30', () => {
    component.temperature = 30;
    component.increase();

    expect(component.temperature).toBe(30);
  });

  // Test Case 7
  it('should not decrease temperature below 16', () => {
    component.temperature = 16;
    component.decrease();

    expect(component.temperature).toBe(16);
  });

  // Test Case 8
  it('should display 25°C on clicking Increase', () => {
    const compiled = fixture.nativeElement as HTMLElement;

    const buttons = compiled.querySelectorAll('button');

    buttons[0].click();
    fixture.detectChanges();

    expect(compiled.querySelector('h1')?.textContent)
      .toContain('25°C');
  });

  // Test Case 9
  it('should display 23°C on clicking Decrease', () => {
    const compiled = fixture.nativeElement as HTMLElement;

    const buttons = compiled.querySelectorAll('button');

    buttons[1].click();
    fixture.detectChanges();

    expect(compiled.querySelector('h1')?.textContent)
      .toContain('23°C');
  });

  // Test Case 10
  it('should display 24°C on clicking Reset', () => {
    const compiled = fixture.nativeElement as HTMLElement;

    const buttons = compiled.querySelectorAll('button');

    buttons[0].click();
    buttons[2].click();

    fixture.detectChanges();

    expect(compiled.querySelector('h1')?.textContent)
      .toContain('24°C');
  });

});