using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using System.Text.Json;
using KanziSozluk.Application.Common.Exceptions;
using KanziSozluk.Application.Common.Helpers;

namespace KanziSozluk.Application.Common.Managers
{
    public class IpLocationManager : IIpLocationService
    {
        private readonly HttpClient _httpClient;

        public IpLocationManager(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IpApiResponse> GetLocationFromIpAsync(string ipAddress)
        {
            var url = $"http://ip-api.com/json/{ipAddress}?fields=" +
                      $"status,message,country,countryCode,region,regionName,city,zip,lat,lon,timezone,isp,org,as,query";
            var response = await _httpClient.GetAsync(url);
            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<IpApiResponse>(content);

            if (result == null)
            {
                throw new BadRequestException("Ip bilgisi alınırken bilinmeyen teknik bir hata meydana geldi.[0]");
            }
            else if (result.Status.SafeEquals("success").PNot())
            {
                throw new BadRequestException("Ip bilgisi alınırken bilinmeyen teknik bir hata meydana geldi.[1]");
            }

            return result;
        }
    }
}
