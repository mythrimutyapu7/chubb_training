import { Injectable, signal, computed, inject } from '@angular/core';
import { Auth } from './auth';

export interface SupportTicket {
  id: number;
  issue: string;
  department: string;
  priority: 'High' | 'Medium' | 'Low';
  status: 'Open' | 'Resolved';
}

@Injectable({
  providedIn: 'root'
})
export class Ticket {

  private auth = inject(Auth);

  private ticketList = signal<SupportTicket[]>([
    {
      id: 101,
      issue: 'Laptop not working',
      department: 'IT',
      priority: 'High',
      status: 'Open'
    },
    {
      id: 102,
      issue: 'VPN connection failed',
      department: 'Finance',
      priority: 'High',
      status: 'Open'
    },
    {
      id: 103,
      issue: 'Password reset',
      department: 'HR',
      priority: 'Low',
      status: 'Resolved'
    },
    {
      id: 104,
      issue: 'Printer not responding',
      department: 'HR',
      priority: 'Medium',
      status: 'Open'
    },
    {
      id: 105,
      issue: 'Software installation',
      department: 'IT',
      priority: 'Low',
      status: 'Resolved'
    },
    {
      id: 106,
      issue: 'Email access issue',
      department: 'Finance',
      priority: 'Medium',
      status: 'Open'
    }
  ]);

  tickets = this.ticketList.asReadonly();

  totalTickets = computed(() => this.tickets().length);

  openTickets = computed(() =>
    this.tickets().filter(t => t.status === 'Open').length
  );

  resolvedTickets = computed(() =>
    this.tickets().filter(t => t.status === 'Resolved').length
  );

  getTicketById(id: number) {
    return this.tickets().find(t => t.id === id);
  }

  resolveTicket(id: number) {

    if (!this.auth.isAdmin()) {
      return;
    }

    this.ticketList.update(tickets =>
      tickets.map(ticket =>
        ticket.id === id
          ? { ...ticket, status: 'Resolved' }
          : ticket
      )
    );
  }
}