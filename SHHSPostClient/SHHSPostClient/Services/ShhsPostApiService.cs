using RestSharp;
using SHHSPostClient.Models;
using SHHSPostClient.Models.ShhsPostApi;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace SHHSPostClient.Services
{
    public class ShhsPostApiService
    {
        public RestClient _restClient;
        public ShhsPostApiService()
        {
            var restClientOptions = new RestClientOptions("https://shhspost.cn")
            {
                RemoteCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true
            };
            _restClient = new RestClient(restClientOptions);
        }
        public async Task<ApiResult<PostMetadata>> GetMetadataAsync()
        {
            var metadataRequest = new RestRequest("api/public/metadata", Method.Get);
            var metadataResponse = await _restClient.ExecuteGetAsync<PostMetadata>(metadataRequest);
            if (metadataResponse.IsSuccessful)
            {
                return new ApiResult<PostMetadata>
                {
                    IsSuccess = true,
                    Data = metadataResponse.Data,
                };
            }
            else
            {
                return new ApiResult<PostMetadata>
                {
                    IsSuccess = false,
                    RawResponse = metadataResponse,
                };
            }
        }
        public async Task<ApiResult<PostRoutes>> GetRoutesAsync(string cycle, string fromSchool, string toSchool)
        {
            var request = new RestRequest("api/public/routes", Method.Get);
            request.AddParameter("cycle", cycle);
            request.AddParameter("from_school", fromSchool);
            request.AddParameter("to_school", toSchool);
            var response = await _restClient.ExecuteGetAsync<PostRoutes>(request);
            if (response.IsSuccessful)
            {
                return new ApiResult<PostRoutes>
                {
                    IsSuccess = true,
                    Data = response.Data,
                };
            }
            else
            {
                return new ApiResult<PostRoutes>
                {
                    IsSuccess = false,
                    RawResponse = response,
                };
            }


            //QueryTextBox.Text = response.Content;

            //System.Diagnostics.Debug.WriteLine("活动年份 " + metadata.Data.Cycle);
            //foreach (var school in metadata.Data.Schools)
            //{
            //    System.Diagnostics.Debug.WriteLine($"学校ID: {school.Id}, 学校名称: {school.Name}, 学区: {school.District}");
            //}
            //System.Diagnostics.Debug.WriteLine(JsonSerializer.Serialize(metadata.Data, new JsonSerializerOptions
            //{
            //    WriteIndented = true,
            //    Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            //}));

        }
    }
}
