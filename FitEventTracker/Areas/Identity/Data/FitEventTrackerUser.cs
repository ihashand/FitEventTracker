using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;
using FitEventTracker.Models;
using Microsoft.AspNetCore.Identity;

namespace FitEventTracker.Areas.Identity.Data;

// Add profile data for application users by adding properties to the FitEventTrackerUser class
public class FitEventTrackerUser : IdentityUser
{
    public FitEventTrackerUser()
    {
        UserEvents = new List<UserEvent>();
        OwnerEvents = new List<OwnerEvent>();
    }

    [PersonalData]
    [Column(TypeName = "nvarchar(100)")]
    public string FirstName { get; set; }

    [PersonalData]
    [Column(TypeName = "nvarchar(100)")]
    public string LastName { get; set; }

    // User event's
    public virtual ICollection<UserEvent> UserEvents { get; set; }

    // Owned event's
    public virtual ICollection<OwnerEvent> OwnerEvents { get; set; }

}