using System;
using System.Collections.Generic;

namespace AvaloniaProjectExam.Models;

public partial class Address
{
    public int AddressId { get; set; }

    public int AddressNumber { get; set; }

    public string City { get; set; } = null!;

    public string Street { get; set; } = null!;

    public int? House { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
