import { TestBed } from '@angular/core/testing';
import { Library } from './library';
import { describe, it, expect, beforeEach } from 'vitest';

describe('Library Service', () => {

  let service: Library;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(Library);
  });

  it('should return initial book count as 50', () => {
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should add 10 books', () => {
    service.addBooks(10);
    expect(service.getAvailableBooks()).toBe(60);
  });

  it('should borrow 5 books', () => {
    service.borrowBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should reject borrowing 60 books', () => {
    service.borrowBooks(60);
    expect(service.getAvailableBooks()).toBe(50);
  });

  it('should borrow 10 books and return 5 books', () => {
    service.borrowBooks(10);
    service.returnBooks(5);
    expect(service.getAvailableBooks()).toBe(45);
  });

  it('should return true for availability of 20 books', () => {
    let result = service.isAvailable(20);
    expect(result).toBe(true);
  });

  it('should return false for availability of 100 books', () => {
    let result = service.isAvailable(100);
    expect(result).toBe(false);
  });

  it('should reject adding negative quantity', () => {
    service.addBooks(-10);
    expect(service.getAvailableBooks()).toBe(50);
  });

});