using System;
using System.Collections.Generic;
using System.Text;
using TrifanCarlaLab7.Models;

namespace TrifanCarlaLab7.Data
{
    public interface IShopListService
    {
        Task<List<ShopList>> GetShopListsAsync();
        Task<List<ShopList>> SearchShopListsAsync(string text);
        Task SaveShopListAsync(ShopList slist);
        Task DeleteShopListAsync(ShopList slist);
    }
}
