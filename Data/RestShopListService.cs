using TrifanCarlaLab7.Models;
using System.Net.Http.Json;
using TrifanCarlaLab7.Data;
using TrifanCarlaLab7.Models;
using System.Net;
namespace TrifanCarlaLab7.Data;

public class RestShopListService : IShopListService
{
    readonly HttpClient client;
    public RestShopListService(HttpClient client)
    {
        this.client = client;
    }
    // GET api/shoplists → 200 OK + listele in format JSON
    public async Task<List<ShopList>> GetShopListsAsync()
    {
        return await client.GetFromJsonAsync<List<ShopList>>("api/shoplists")
       ?? [];
    }
    public async Task SaveShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = slist.ID == 0
            ? await client.PostAsJsonAsync("api/shoplists", slist)
            : await client.PutAsJsonAsync($"api/shoplists/{slist.ID}", slist);

        if (response.StatusCode == HttpStatusCode.Conflict)
        {
            string message = await response.Content.ReadAsStringAsync();
            if (string.IsNullOrWhiteSpace(message))
                message = "Există deja o listă cu această descriere.";

            throw new InvalidOperationException(message.Trim('"'));
        }

        response.EnsureSuccessStatusCode();
    }

    // DELETE api/shoplists/{id} → 204 No Content
    public async Task DeleteShopListAsync(ShopList slist)
    {
        HttpResponseMessage response = await
       client.DeleteAsync($"api/shoplists/{slist.ID}");
        response.EnsureSuccessStatusCode();
    }
    // GET api/shoplists/search?text=...
    public async Task<List<ShopList>> SearchShopListsAsync(string text)
    {
        return await client.GetFromJsonAsync<List<ShopList>>(
            $"api/shoplists/search?text={Uri.EscapeDataString(text)}") ?? [];
    }

}