import { inject } from '@angular/core';
import { ResolveFn } from '@angular/router';
import { of, delay } from 'rxjs';
import { Ticket, SupportTicket } from '../services/ticket';

export const ticketResolver: ResolveFn<SupportTicket | null> = (route) => {

  const ticketService = inject(Ticket);

  const id = Number(route.paramMap.get('id'));

  const ticket = ticketService.getTicketById(id);

  return of(ticket ?? null).pipe(

    delay(3000)

  );
};