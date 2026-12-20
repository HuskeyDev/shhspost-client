using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SHHSPostClient.Models.ShhsPostApi
{
    public class PostMetadata
    {
        [JsonPropertyName("cycle")]
        public string Cycle { get; set; }//活动轮次，年份
        [JsonPropertyName("defaultRouteId")]
        public string DefaultRouteId { get; set; }//目前默认R1
        [JsonPropertyName("defaultEligible")]
        public bool DefaultEligible { get; set; }
        [JsonPropertyName("displayVerified")]
        public bool DisplayVerified { get; set; }
        [JsonPropertyName("hubs")]
        public Dictionary<string, string> Hubs { get; set; }
        [JsonPropertyName("schools")]
        public List<School> Schools { get; set; }
        [JsonPropertyName("pudongTopology")]
        public pudongTopology PudongTopology { get; set; }
    }
    public class School
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("district")]
        public string District { get; set; }
    }
    public class pudongTopology
    {
        [JsonPropertyName("cycle")]
        public string Cycle { get; set; }
        [JsonPropertyName("nodes")]
        public List<PudongTopologyNode> Nodes { get; set; }
        [JsonPropertyName("ingress")]
        public Dictionary<string, string> Ingress { get; set; }
        [JsonPropertyName("assignment")]
        public Dictionary<string, string> Assignment { get; set; }
    }
    public class PudongTopologyNode
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("hostSchool")]
        public string HostSchool { get; set; }
        [JsonPropertyName("district")]
        public string District { get; set; }
    }
}
