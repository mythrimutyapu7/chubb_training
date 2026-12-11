import { Component, Input, Output, EventEmitter } from '@angular/core';

@Component({
  selector: 'app-student',
  imports: [],
  templateUrl: './student.html',
  styleUrl: './student.css'
})
export class Student {
  @Input() maths = 0;
  @Input() science = 0;
  @Input() english = 0;

  @Output() marksChanged = new EventEmitter<number[]>();

  increaseMaths() {
    if (this.maths < 100) {
      this.marksChanged.emit([
        this.maths + 1, this.science, this.english
      ]);
    }
  }

  decreaseMaths() {
    if (this.maths > 0) {
      this.marksChanged.emit([
        this.maths - 1, this.science, this.english
      ]);
    }
  }

  increaseScience() {
    if (this.science < 100) {
      this.marksChanged.emit([
        this.maths, this.science + 1, this.english
      ]);
    }
  }

  decreaseScience() {
    if (this.science > 0) {
      this.marksChanged.emit([
        this.maths, this.science - 1, this.english
      ]);
    }
  }

  increaseEnglish() {
    if (this.english < 100) {
      this.marksChanged.emit([
        this.maths, this.science, this.english + 1
      ]);
    }
  }

  decreaseEnglish() {
    if (this.english > 0) {
      this.marksChanged.emit([
        this.maths, this.science, this.english - 1
      ]);
    }
  }

  resetMarks() {
    this.marksChanged.emit([75, 80, 85]);
  }
}