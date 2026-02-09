using System;
using System.Collections.Generic;

namespace AvaloniaProjectExam.Models;

public partial class OrderProduct
{
    public int Id { get; set; }

    public int ArticulOrder { get; set; }

    public string ArticulProduct { get; set; } = null!;

    public int Count { get; set; }

    public virtual Order ArticulOrderNavigation { get; set; } = null!;

    public virtual Product ArticulProductNavigation { get; set; } = null!;
}
