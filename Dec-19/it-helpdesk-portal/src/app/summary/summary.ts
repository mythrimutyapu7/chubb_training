import { Component, inject } from '@angular/core';
import { Ticket } from '../services/ticket';

@Component({
  selector: 'app-summary',
  imports: [],
  templateUrl: './summary.html',
  styleUrl: './summary.css'
})
export class Summary {

  ticketService = inject(Ticket);

}