using RestSharp;
using System;
using System.Collections.Generic;
using System.Text;

namespace SHHSPostClient.Models
{
    public class ApiResult<T>
    {
        public bool IsSuccess { get; set; }
        public string StatusCode { get; set; }
        public string? Message { get; set; }
        public T Data { get; set; } = default(T);
        public RestResponse? RawResponse { get; set; } = null;

    }
}
