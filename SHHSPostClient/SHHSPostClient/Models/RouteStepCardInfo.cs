using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SHHSPostClient.Models
{
    public class RouteStepCardInfo
    {
        public DateOnly? Date { get; set; }
        public bool Done { get; set; }
        public string Label { get; set; }
        public required string SchoolName { get; set; }
        public string Source { get; set; }
    }
}
