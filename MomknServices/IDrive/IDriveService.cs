using MomknServices.Models.MandoubDepositModels;
using Newtonsoft.Json;
using System;
using System.Configuration;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace MomknServices.Services
{
    // Uploads files to the company's iDrive service. Only the returned key should be stored:
    // the returned fileUrl is a signed link that expires.
    public class IDriveService
    {
        private static readonly HttpClient Client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };

        private static string UploadUrl
        {
            get { return ConfigurationManager.AppSettings["IDriveUploadUrl"]; }
        }

        // Returns the stored file key, or null if the upload failed
        public static async Task<string> UploadAsync(Stream file, string fileName, string contentType)
        {
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;

            using (var content = new MultipartFormDataContent())
            {
                var fileContent = new StreamContent(file);
                fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                content.Add(fileContent, "file", fileName);

                using (var response = await Client.PostAsync(UploadUrl, content).ConfigureAwait(false))
                {
                    if (!response.IsSuccessStatusCode)
                        return null;

                    string body = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var result = JsonConvert.DeserializeObject<IDriveUploadResponse>(body);

                    return result != null && result.Success && !string.IsNullOrWhiteSpace(result.Key) ? result.Key : null;
                }
            }
        }
    }
}