import { Component, inject, computed } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { toSignal } from '@angular/core/rxjs-interop';
import { Ticket } from '../services/ticket';
import { Auth } from '../services/auth';

@Component({
  selector: 'app-ticket-details',
  imports: [RouterLink],
  templateUrl: './ticket-details.html',
  styleUrl: './ticket-details.css'
})
export class TicketDetails {

  ticketService = inject(Ticket);
  auth = inject(Auth);
  route = inject(ActivatedRoute);

  routeData = toSignal(this.route.data);

  ticketId = computed(() =>
    this.routeData()?.['ticket']?.id
  );

  ticket = computed(() =>
    this.ticketService.getTicketById(this.ticketId())
  );

  resolveTicket() {

    this.ticketService.resolveTicket(this.ticketId());

  }
}