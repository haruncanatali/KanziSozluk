using KanziSozluk.Application.Common.Models;

namespace KanziSozluk.Application.Common.Interfaces
{
    public interface IIpLocationService
    {
        public Task<IpApiResponse> GetLocationFromIpAsync(string ipAddress);
    }
}
