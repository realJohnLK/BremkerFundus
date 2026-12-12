using System;
using System.Collections.Generic;
using System.Text;

namespace BremkerFundus.Core.Domain
{
    public sealed class Person
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public PersonKind Kind { get; set; }
        public string? JacketSize { get; set; }
        public string? ShirtSize { get; set; }
        public string? Notes { get; set; }
    }
}
