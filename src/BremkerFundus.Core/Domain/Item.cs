using System;
using System.Collections.Generic;
using System.Text;

namespace BremkerFundus.Core.Domain
{
    public sealed class Item
    {
        public int Id { get; set; }
        public string InventoryNumber { get; set; } = "";
        public ItemKind Kind { get; set; }
        public string? Name { get; set; }
        public string? Model { get; set; }
        public string? Inscription { get; set; }
        public string? Description { get; set; }
        public string? Size { get; set; }
        public UniformGroup? UniformGroup { get; set; }
        public string? InstrumentType { get; set; }
        public string? SerialNumber { get; set; }
        public DateOnly? PurchaseDate { get; set; }
        public bool IsArchived { get; set; }
        public List<Loan> Loans { get; set; }

    }
}
