import { Component, inject, computed } from '@angular/core';
import { RouterLink, Router, ActivatedRoute } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { toSignal } from '@angular/core/rxjs-interop';
import { Ticket } from '../services/ticket';

@Component({
  selector: 'app-tickets',
  imports: [RouterLink, FormsModule],
  templateUrl: './tickets.html',
  styleUrl: './tickets.css'
})
export class Tickets {

  ticketService = inject(Ticket);
  router = inject(Router);
  route = inject(ActivatedRoute);

  queryParams = toSignal(this.route.queryParamMap);

  priority = computed(() => {

    const value = this.queryParams()?.get('priority');

    return value && ['High', 'Medium', 'Low'].includes(value)
      ? value
      : 'All';

  });

  filteredTickets = computed(() => {

    if (this.priority() === 'All') {
      return this.ticketService.tickets();
    }

    return this.ticketService.tickets().filter(
      ticket => ticket.priority === this.priority()
    );

  });

  changePriority(value: string) {

    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: {
        priority: value === 'All' ? null : value
      },
      queryParamsHandling: 'merge'
    });

  }
}