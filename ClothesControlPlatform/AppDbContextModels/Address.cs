using System;
using System.Collections.Generic;

namespace ClothesControlPlatform.AppDbContextModels;

public partial class Address
{
    public int AddressId { get; set; }

    public int UserId { get; set; }

    public string AddressType { get; set; } = null!;

    public string StreetAddress { get; set; } = null!;

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string Country { get; set; } = null!;

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    public virtual User User { get; set; } = null!;
}
