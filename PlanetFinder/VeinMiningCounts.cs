using System;
using System.Collections.Generic;

namespace PlanetFinderMod
{
    internal static class VeinMiningCounts
    {
        internal static void Count(PlanetFactory factory, VeinGroup[] groups, int type, bool countReused,
            out int cells, out int clusters)
        {
            cells = clusters = 0;
            var miners = factory?.factorySystem?.minerPool;
            var veins = factory?.veinPool;
            var entities = factory?.entityPool;
            if (miners == null || veins == null || entities == null || groups == null) return;

            int minerEnd = Math.Min(factory.factorySystem.minerCursor, miners.Length);
            int veinEnd = Math.Min(factory.veinCursor, veins.Length);
            int entityEnd = Math.Min(factory.entityCursor, entities.Length);
            var seenCells = new HashSet<int>();
            var seenClusters = new HashSet<int>();
            for (int i = 1; i < minerEnd; i++)
            {
                ref var miner = ref miners[i];
                if (miner.id != i || (miner.type != EMinerType.Vein && miner.type != EMinerType.Oil) ||
                    miner.entityId <= 0 || miner.entityId >= entityEnd || miner.veins == null || miner.veinCount <= 0) continue;
                ref var owner = ref entities[miner.entityId];
                if (owner.id != miner.entityId || owner.minerId != i) continue;

                // In reuse mode a binding counts once per miner, not once per reverse display slot.
                if (countReused)
                {
                    seenCells.Clear();
                    seenClusters.Clear();
                }
                int count = Math.Min(miner.veinCount, miner.veins.Length);
                for (int j = 0; j < count; j++)
                {
                    int id = miner.veins[j];
                    if (id <= 0 || id >= veinEnd) continue;
                    ref var vein = ref veins[id];
                    if (vein.id != id || (int)vein.type != type) continue;
                    if (seenCells.Add(id)) cells++;
                    int group = vein.groupIndex;
                    if (group > 0 && group < groups.Length && (int)groups[group].type == type && seenClusters.Add(group))
                        clusters++;
                }
            }
        }
    }
}
