namespace AdvancedAssignment;

class SupportTicket
{
    public int TicketId { get; set; }
    public string Description { get; set; }
    public int Priority { get; set; }
    public string Status { get; set; }

    public SupportTicket(int ticketId, string description, int priority, string status)
    {
        TicketId = ticketId;
        Description = description;
        Priority = priority;
        Status = status;
    }
}