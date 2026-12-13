using System.Collections.Generic;
using UnityEngine;

namespace Jigbox.Components
{
    public class VariableListCellInfoModel
    {
        protected List<VariableListCellInfo> cellInfos = new List<VariableListCellInfo>();   // 0x10
        protected Dictionary<int, int> cellCounts = new Dictionary<int, int>();             // 0x18
        protected HashSet<VariableListCell> cellPrefabs = new HashSet<VariableListCell>();   // 0x20

        // RVA: 0x1CA3BBC
        protected virtual void UpdateCellInfo(VariableListCell cellPrefab)
        {
            if (!cellPrefabs.Contains(cellPrefab)) cellPrefabs.Add(cellPrefab);

            int hash = cellPrefab.GetHashCode();
            if (cellCounts.ContainsKey(hash)) cellCounts[hash] = cellCounts[hash] + 1;
            else cellCounts.Add(hash, 1);
        }

        // RVA: 0x1CA3CE4
        protected virtual void RemoveCellInfo(VariableListCell cellPrefab)
        {
            int hash = cellPrefab.GetHashCode();
            cellCounts[hash] = cellCounts[hash] - 1;
            if (cellCounts[hash] != 0) return;
            cellPrefabs.Remove(cellPrefab);
            cellCounts.Remove(hash);
        }

        // RVA: 0x1CA3DF0
        public virtual void Add(VariableListCell cellPrefab) => Insert(Count(), cellPrefab);

        // RVA: 0x1CA3E34
        public virtual void Insert(int index, VariableListCell cellPrefab)
        {
            cellInfos.Insert(index, new VariableListCellInfo(index, cellPrefab));
            for (int i = index + 1; i < cellInfos.Count; i++) cellInfos[i].Index++;
            UpdateCellInfo(cellPrefab);
        }

        // RVA: 0x1CA3F34
        public virtual void Remove(int index)
        {
            VariableListCell prefab = cellInfos[index].CellPrefab;
            cellInfos.RemoveAt(index);
            for (int i = index; i < cellInfos.Count; i++) cellInfos[i].Index--;
            RemoveCellInfo(prefab);
        }

        // RVA: 0x1CA403C
        public virtual void Clear()
        {
            cellInfos.Clear();
            cellCounts.Clear();
            cellPrefabs.Clear();
        }

        // RVA: 0x1CA40C4
        public virtual int Count() => cellInfos.Count;

        // RVA: 0x1CA4114
        public virtual VariableListCellInfo Get(int index) => cellInfos[index];

        // RVA: 0x1CA418C
        public virtual IEnumerable<VariableListCellInfo> GetCellInfos() => cellInfos;

        // RVA: 0x1CA4194
        public virtual IEnumerable<VariableListCell> GetCellPrefabs() => cellPrefabs;

        // RVA: 0x1CA419C
        public virtual int CellCountByPrefab(VariableListCell cellPrefab)
        {
            int hash = cellPrefab.GetHashCode();
            if (cellCounts.ContainsKey(hash)) return cellCounts[hash];
            Debug.LogError("invalid args");
            return 0;
        }

        // RVA: 0x1CA4288
        protected virtual IEnumerable<VariableListCellInfo> CellInfosByPrefab(VariableListCell cellPrefab)
        {
            var result = new List<VariableListCellInfo>();
            int hash = cellPrefab.GetHashCode();
            foreach (var info in cellInfos)
            {
                if (info.CellPrefab.GetHashCode() == hash) result.Add(info);
            }
            return result;
        }

        // RVA: 0x1CA441C
        public virtual float MinimumCellSizeByPrefab(VariableListCell cellPrefab)
        {
            float size = float.MaxValue;
            foreach (var info in CellInfosByPrefab(cellPrefab))
            {
                if (size > info.Size) size = info.Size;
            }
            return size;
        }

        // RVA: 0x1CA46B0
        public virtual float TotalSize()
        {
            if (Count() == 0) return 0f;

            float size = cellInfos[0].Size;
            float spacing = cellInfos[0].SpacingBack;
            for (int i = 1; i < Count(); i++)
            {
                var info = cellInfos[i];
                if (spacing < info.SpacingFront) spacing = info.SpacingFront;
                size += spacing + info.Size;
                spacing = info.SpacingBack;
            }
            return size;
        }

        // RVA: 0x1CA379C
        public VariableListCellInfoModel() { }
    }
}
