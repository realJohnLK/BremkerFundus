using System;
using System.Collections.Generic;
using System.Text;

namespace BremkerFundus.Core.Domain
{
    public sealed class Loan
    {
        public int Id { get; set; }
        public int ItemId { get; set; }
        public LoanKind Kind { get; set; }
        public DateTime IssuedAtUtc { get; set; }
        public DateOnly? DueDate { get; set; }
        public int? PersonId { get; set; }
        public Person? Person { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string IssuedById { get; set; } = "";
        public DateTime? ReturnedAtUtc { get; set; }
        public string? ReturnedById { get; set; }
        public string RequestId { get; set; } = "";
    }
}
