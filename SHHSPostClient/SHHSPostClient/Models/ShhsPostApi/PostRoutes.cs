using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SHHSPostClient.Models.ShhsPostApi
{
    public class PostRoutes
    {
        [JsonPropertyName("cycle")]
        public string Cycle { get; set; }//活动轮次，年份
        [JsonPropertyName("displayVerified")]
        public bool DisplayVerified { get; set; }
        [JsonPropertyName("hubs")]
        public Dictionary<string, string> Hubs { get; set; }
        [JsonPropertyName("projections")]
        public Dictionary<string, List<Projection>>? Projections { get; set; }
        [JsonPropertyName("virtualProjection")]
        public List<Projection>? VirtualProjection { get; set; }
        [JsonPropertyName("routes")]
        public List<Route> Routes { get; set; }
    }
    public class Projection
    {
        [JsonPropertyName("batch")]
        public string Batch { get; set; }
        [JsonPropertyName("steps")]
        public List<Step> Steps { get; set; }
    }
    public class Step
    {
        [JsonPropertyName("date")]
        public DateOnly? Date { get; set; }
        [JsonPropertyName("done")]
        public bool Done { get; set; }
        [JsonPropertyName("label")]
        public string Label { get; set; }
        [JsonPropertyName("school")]
        public string School { get; set; } 
        [JsonPropertyName("source")]
        public string Source { get; set; }
    }
    public class Route
    {
        [JsonPropertyName("active")]
        public bool Active { get; set; }
        [JsonPropertyName("code")]
        public string Code { get; set; }
        [JsonPropertyName("cycle")]
        public string Cycle { get; set; }
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("from")]
        public string From { get; set; }
        [JsonPropertyName("to")]
        public string To { get; set; }
        [JsonPropertyName("updatedAt")]
        public string UpdatedAt { get; set; }
    }
}
