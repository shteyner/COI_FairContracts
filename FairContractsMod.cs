using System;
using System.Reflection;
using System.Runtime.CompilerServices;
using Mafi;
using Mafi.Collections;
using Mafi.Core;
using Mafi.Core.Game;
using Mafi.Core.Mods;
using Mafi.Core.Prototypes;
using Mafi.Core.World.Contracts;

namespace FairContracts;

/// <summary>
/// Makes the "contracts profitability" bonus apply evenly to every contract.
///
/// The game computes the received amount as round(QuantityToBuy * multiplier). With a small QuantityToBuy
/// (1 iron ore for 1 uranium ore) the bonus is rounded away, or jumps in big steps (3 corn becomes 4).
/// This mod multiplies both sides of each contract by the same factor, so the exchange rate stays the same
/// and the rounding error drops below 0.05 %.
/// </summary>
public sealed class FairContractsMod : IMod {
    /// <summary>Received amount each contract is scaled up to. Rounding error of the bonus is at most 0.5 / this.</summary>
    private const int TARGET_QUANTITY = 1000;

    /// <summary>Upper limit for a scaled amount, far below the 32-bit range the game computes in.</summary>
    private const int MAX_SCALED_QUANTITY = 1000000;

    /// <summary>Prototypes already scaled, in case the same prototype objects are seen twice.</summary>
    private static readonly ConditionalWeakTable<ContractProto, object> s_scaled = new();

    public bool IsUiOnly => false;
    public ModManifest Manifest { get; }
    public Option<IConfig> ModConfig => default;
    public ModJsonConfig JsonConfig { get; }

    public FairContractsMod(ModManifest manifest) {
        Manifest = manifest;
        JsonConfig = new ModJsonConfig(this);
    }

    public void RegisterPrototypes(ProtoRegistrator registrator) {
    }

    /// <summary>Called after every mod has registered its prototypes, so contracts of other mods are covered.</summary>
    public void RegisterDependencies(DependencyResolverBuilder depBuilder, ProtosDb protosDb, bool gameWasLoaded) {
        FieldInfo toBuyField = typeof(ContractProto).GetField(
            "QuantityToBuy", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        FieldInfo toPayField = typeof(ContractProto).GetField(
            "QuantityToPayWith", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        if (toBuyField == null || toPayField == null
            || toBuyField.FieldType != typeof(Quantity) || toPayField.FieldType != typeof(Quantity)) {
            Log.Warning("FairContracts: contract fields were not found, the game has changed. Contracts are left as they are.");
            return;
        }

        int scaled = 0, skipped = 0;
        foreach (ContractProto contract in protosDb.All<ContractProto>()) {
            try {
                if (scale(contract, toBuyField, toPayField)) scaled++;
                else skipped++;
            } catch (Exception ex) {
                skipped++;
                Log.Warning($"FairContracts: contract '{contract.Id}' was left as it is: {ex.Message}");
            }
        }
        Log.Info($"FairContracts: scaled {scaled} contracts, left {skipped} unchanged");
    }

    private static bool scale(ContractProto contract, FieldInfo toBuyField, FieldInfo toPayField) {
        if (s_scaled.TryGetValue(contract, out _)) return false;
        // A contract that trades a product for itself is an internal helper of another mod, not a trade.
        if (contract.ProductToBuy == contract.ProductToPayWith) return false;

        int toBuy = ((Quantity)toBuyField.GetValue(contract)).Value;
        int toPay = ((Quantity)toPayField.GetValue(contract)).Value;
        if (toBuy <= 0 || toPay <= 0 || toBuy >= TARGET_QUANTITY) return false;

        // Smallest whole factor that brings the received amount to the target.
        int factor = (TARGET_QUANTITY + toBuy - 1) / toBuy;
        factor = Math.Min(factor, MAX_SCALED_QUANTITY / Math.Max(toBuy, toPay));
        if (factor <= 1) return false;

        toBuyField.SetValue(contract, new Quantity(toBuy * factor));
        toPayField.SetValue(contract, new Quantity(toPay * factor));
        s_scaled.Add(contract, null);
        return true;
    }

    public void EarlyInit(DependencyResolver resolver) {
    }

    public void Initialize(DependencyResolver resolver, bool gameWasLoaded) {
    }

    public void MigrateJsonConfig(VersionSlim savedVersion, Dict<string, object> savedValues) {
    }

    public void Dispose() {
    }
}
