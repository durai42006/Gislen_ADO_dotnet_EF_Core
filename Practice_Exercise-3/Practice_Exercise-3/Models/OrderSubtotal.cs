using System;
using System.Collections.Generic;

namespace Practice_Exercise_3.Models;

public partial class OrderSubtotal
{
    public int OrderId { get; set; }

    public decimal? Subtotal { get; set; }
}
