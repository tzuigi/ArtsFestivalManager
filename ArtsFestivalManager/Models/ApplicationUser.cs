using Microsoft.AspNetCore.Identity;

namespace ArtsFestivalManager.Models;

public class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
    public virtual StaffProfile? StaffProfile { get; set; }
    public virtual ICollection<TicketPass> TicketPasses { get; set; } = new List<TicketPass>();
    public virtual ICollection<Reservation> Reservations { get; set; } = new List<Reservation>();
}
