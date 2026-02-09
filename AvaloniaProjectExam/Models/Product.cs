using System;
using System.Collections.Generic;

namespace AvaloniaProjectExam.Models;

public partial class Product
{
    public string Articul { get; set; } = null!;

    public int ProductTypeId { get; set; }

    public int OrderCost { get; set; }

    public int SupplierId { get; set; }

    public int ManufacturerId { get; set; }

    public int ProductCategoryId { get; set; }

    public int? Discount { get; set; }

    public int CountFromWarehouse { get; set; }

    public string Description { get; set; } = null!;

    public string Photo { get; set; } = null!;

    public virtual Manufacturer Manufacturer { get; set; } = null!;

    public virtual ICollection<OrderProduct> OrderProducts { get; set; } = new List<OrderProduct>();

    public virtual ProductCategory ProductCategory { get; set; } = null!;

    public virtual ProductType ProductType { get; set; } = null!;

    public virtual Supplier Supplier { get; set; } = null!;
}
