using System;
using System.Collections.Generic;

namespace AvaloniaProjectExam.Models;

public partial class Order
{
    public int Articul { get; set; }

    public DateOnly DateOrder { get; set; }

    public DateOnly? DateSupply { get; set; }

    public int AddressId { get; set; }

    public int ClientId { get; set; }

    public int Number { get; set; }

    public int OrderStatusId { get; set; }

    public virtual Address Address { get; set; } = null!;

    public virtual User Client { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual OrderStatus OrderStatus { get; set; } = null!;
}
