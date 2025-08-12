// Class:   HomeTemp
//          This class call the Arduino Cloud API to access
//          properties from my HomeTemperature thing.
//
// Created: 08/11/2025
// Author:  t1dTom
//
// Modification Log
//
// Date:        08/12/2025
// Description: Added new method ListThings to get a list
//              of things from the Arduino Cloud.  This list
//              will be used to replace the hard coding of 
//              the thing ID in the URL.
//

using System.Text.Json;
using System.Net.Http.Headers;
using HomeTemp.Security;
using HomeTemp.DataObjects;

namespace HomeTemp
{
    class HomeTemp
    {
        static async Task Main(string[] args)
        {

            try
            {
                var token = await GetAccessTokenAsync(AccessTokenInfo.clientId, AccessTokenInfo.clientSecret, AccessTokenInfo.audience);
                //Console.WriteLine("Access Token:");
                //Console.WriteLine(token.access_token);

                var thingList = await ListThings(token.access_token);
                
                ThingInfo ti = new ThingInfo();

                foreach (var thing in thingList)
                {
                    switch (thing.name)
                    {
                        case "HomeTemperature":

                            ti.thingName = thing.name;
                            ti.thingHref = thing.href + "/properties";
                            ti.thingid = thing.id;

                            break;

                        default:
                            break;
                    }

                }

#pragma warning disable CS8604 // Possible null reference argument.
                var propertyList = await ListAllThingProperties(token.access_token, ti.thingHref);
#pragma warning restore CS8604 // Possible null reference argument.

                foreach (var property in propertyList)
                {
                    switch (property.name)
                    {
                        case "tempF":

                            if (property.type == "FLOAT")
                            {

#pragma warning disable CS8602 // Dereference of a possibly null reference.
#pragma warning disable CS8604 // Possible null reference argument.
                                float result = float.Parse(property.last_value.ToString());
#pragma warning restore CS8604 // Possible null reference argument.
#pragma warning restore CS8602 // Dereference of a possibly null reference.


                                Console.WriteLine("Current Temperature: " + result.ToString("F2"));

                            }

                            break;

                        default:
                            break;
                    }

                }

            }

            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public static async Task<TokenResponse> GetAccessTokenAsync(string clientId, string clientSecret, string audience)
        {
            using var httpClient = new HttpClient();

            var requestData = new Dictionary<string, string>
            {
                { "grant_type", "client_credentials" },
                { "client_id", clientId },
                { "client_secret", clientSecret },
                { "audience", audience }
            };

            var requestContent = new FormUrlEncodedContent(requestData);

            var response = await httpClient.PostAsync("https://api2.arduino.cc/iot/v1/clients/token", requestContent);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to get access token. Status code: {response.StatusCode}, Details: {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseContent);

            return tokenResponse!;
        }

        public static async Task<List<PropertyResponse>> ListAllThingProperties(string accessToken, string tempHref)
        {
            using var client = new HttpClient();

            // Set headers
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));
            client.DefaultRequestHeaders.Host = "api2.arduino.cc";
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("deflate"));
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("br"));
            client.DefaultRequestHeaders.Connection.Add("keep-alive");

            var response = await client.GetAsync("https://api2.arduino.cc" + tempHref);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to get access token. Status code: {response.StatusCode}, Details: {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            List<PropertyResponse> properties = JsonSerializer.Deserialize<List<PropertyResponse>>(responseContent)!;

            return properties!;
        }
        
        public static async Task <List<ThingResponse>> ListThings(string accessToken)
        {
            using var client = new HttpClient();

            // Set headers
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("*/*"));
            client.DefaultRequestHeaders.Host = "api2.arduino.cc";
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("gzip"));
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("deflate"));
            client.DefaultRequestHeaders.AcceptEncoding.Add(new StringWithQualityHeaderValue("br"));
            client.DefaultRequestHeaders.Connection.Add("keep-alive");

            var response = await client.GetAsync("https://api2.arduino.cc/iot/v1/things");

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                throw new Exception($"Failed to get access token. Status code: {response.StatusCode}, Details: {errorContent}");
            }

            var responseContent = await response.Content.ReadAsStringAsync();
            List<ThingResponse> things = JsonSerializer.Deserialize<List<ThingResponse>>(responseContent)!;
            
            return things!;
        }
    }
}
