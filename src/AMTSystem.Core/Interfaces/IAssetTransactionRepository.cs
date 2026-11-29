using System;
using System.Collections.Generic;
using System.Text;

using AmtSystem.Core.Models;

using AMTSystem.Core.Models;
using AMTSystem.Core.Requests;

namespace AMTSystem.Core.Interfaces;

public class OpenAssetInfo
{
    public int AssetId { get; set; }
    public string AssetName { get; set; } = "";
    public string HeldBy { get; set; } = "";
}

public interface IAssetTransactionRepository
{
    Task<List<OpenAssetInfo>> GetOpenAssetIdsAsync(IEnumerable<int> assetIds);

    Task<int> CreateBatchAsync(AssetTransactionRequest request);

    Task<List<HeldItem>> GetOpenItemsByPersonnelAsync(int personnelId);

    Task ReturnAsync(ReturnAssetsRequest request);

    Task<List<TransactionRecord>> GetAllTransactionRecordsAsync();
}
