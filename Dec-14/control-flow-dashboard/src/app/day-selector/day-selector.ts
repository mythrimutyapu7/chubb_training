import { Component } from '@angular/core';

@Component({
  selector: 'app-day-selector',
  imports: [],
  templateUrl: './day-selector.html',
  styleUrl: './day-selector.css'
})
export class DaySelector {

  day = 1;

  days = [1, 2, 3, 4, 5, 6, 7];

  selectDay(value: number) {
    this.day = value;
  }

}