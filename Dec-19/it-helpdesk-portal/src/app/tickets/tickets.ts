import { Component, inject, signal, computed } from '@angular/core';
import { RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { Ticket } from '../services/ticket';

@Component({
  selector: 'app-tickets',
  imports: [RouterLink, FormsModule],
  templateUrl: './tickets.html',
  styleUrl: './tickets.css'
})
export class Tickets {

  ticketService = inject(Ticket);

  priority = signal('All');

  filteredTickets = computed(() => {

    if (this.priority() === 'All') {
      return this.ticketService.tickets();
    }

    return this.ticketService.tickets().filter(
      ticket => ticket.priority === this.priority()
    );

  });
}