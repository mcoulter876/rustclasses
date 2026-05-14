using System;
using System.Runtime.CompilerServices;
using ConVar;
using Network;
using Network.Visibility;
using Oxide.Core;
using Rust;
using UnityEngine;
using UnityEngine.Serialization;

// Token: 0x02000CEB RID: 3307
public class NetworkVisibilityGrid : MonoBehaviour, Provider
{
	// Token: 0x06005E2C RID: 24108 RVA: 0x00214F3C File Offset: 0x0021313C
	public static void ResetUndergroundThresholds()
	{
		global::NetworkVisibilityGrid.cavesThreshold = -5f;
		global::NetworkVisibilityGrid.tunnelsThreshold = -50f;
	}

	// Token: 0x06005E2D RID: 24109 RVA: 0x00214F54 File Offset: 0x00213154
	public static void RegisterEnvironmentVolume(global::EnvironmentVolume volume)
	{
		if ((volume.NetworkType & global::NetworkGroupType.Canyon) == global::NetworkGroupType.Canyon)
		{
			global::NetworkVisibilityGrid.tunnelsThreshold = Mathf.Min(global::NetworkVisibilityGrid.tunnelsThreshold, volume.transform.position.y + volume.Center.y - volume.Size.y * 0.5f);
		}
	}

	// Token: 0x06005E2E RID: 24110 RVA: 0x00214FAC File Offset: 0x002131AC
	private void Awake()
	{
		Debug.Assert(Network.Net.sv != null, "Network.Net.sv is NULL when creating Visibility Grid");
		Debug.Assert(Network.Net.sv.visibility == null, "Network.Net.sv.visibility is being set multiple times");
		Network.Net.sv.visibility = new Manager(this);
	}

	// Token: 0x06005E2F RID: 24111 RVA: 0x00214FE8 File Offset: 0x002131E8
	public void OnEnable()
	{
		this.halfGridSize = (float)this.gridSize / 2f;
		this.cellSize = (float)this.gridSize / (float)this.cellCount;
		this.halfCellSize = this.cellSize / 2f;
		this.numIDsPerLayer = this.cellCount * this.cellCount;
	}

	// Token: 0x06005E30 RID: 24112 RVA: 0x00215044 File Offset: 0x00213244
	private void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		if (Network.Net.sv != null && Network.Net.sv.visibility != null)
		{
			Network.Net.sv.visibility.Dispose();
			Network.Net.sv.visibility = null;
		}
	}

	// Token: 0x06005E31 RID: 24113 RVA: 0x0021507C File Offset: 0x0021327C
	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.blue;
		Vector3 position = base.transform.position;
		for (int i = 0; i <= this.cellCount; i++)
		{
			float num = -this.halfGridSize + (float)i * this.cellSize - this.halfCellSize;
			Gizmos.DrawLine(new Vector3(this.halfGridSize, position.y, num), new Vector3(-this.halfGridSize, position.y, num));
			Gizmos.DrawLine(new Vector3(num, position.y, this.halfGridSize), new Vector3(num, position.y, -this.halfGridSize));
		}
	}

	// Token: 0x06005E32 RID: 24114 RVA: 0x00215120 File Offset: 0x00213320
	private int PositionToGrid(float value)
	{
		return Mathf.Clamp(Mathf.RoundToInt((value + this.halfGridSize) / this.cellSize), 0, this.cellCount - 1);
	}

	// Token: 0x06005E33 RID: 24115 RVA: 0x00215144 File Offset: 0x00213344
	private float GridToPosition(int value)
	{
		return (float)value * this.cellSize - this.halfGridSize;
	}

	// Token: 0x06005E34 RID: 24116 RVA: 0x00215158 File Offset: 0x00213358
	private int PositionToLayer(float x, float y, float z)
	{
		if (global::DeepSeaManager.IsInsideDeepSea(new Vector3(x, 0f, z)))
		{
			return 4;
		}
		if (y < global::NetworkVisibilityGrid.tunnelsThreshold)
		{
			return 2;
		}
		if (y < global::NetworkVisibilityGrid.cavesThreshold)
		{
			return 1;
		}
		if (y >= this.dynamicDungeonsThreshold)
		{
			return 10 + Mathf.FloorToInt((y - this.dynamicDungeonsThreshold) / this.dynamicDungeonsInterval);
		}
		if (global::TerrainMeta.IsPointWithinTutorialBounds(new Vector3(x, 0f, z)))
		{
			return 3;
		}
		return 0;
	}

	// Token: 0x06005E35 RID: 24117 RVA: 0x002151C8 File Offset: 0x002133C8
	private uint CoordToID(int x, int y, int layer)
	{
		return (uint)(layer * this.numIDsPerLayer + (x * this.cellCount + y) + this.startID);
	}

	// Token: 0x06005E36 RID: 24118 RVA: 0x002151E4 File Offset: 0x002133E4
	private uint GetID(Vector3 vPos)
	{
		int num = this.PositionToGrid(vPos.x);
		int num2 = this.PositionToGrid(vPos.z);
		int num3 = this.PositionToLayer(vPos.x, vPos.y, vPos.z);
		if (num3 == 3)
		{
			foreach (global::TutorialIsland.IslandBounds islandBounds in global::TutorialIsland.BoundsListServer)
			{
				if (islandBounds.Contains(vPos))
				{
					return islandBounds.Id;
				}
			}
		}
		uint num4 = this.CoordToID(num, num2, num3);
		if ((ulong)num4 < (ulong)((long)this.startID))
		{
			Debug.LogError(string.Format("NetworkVisibilityGrid.GetID - group is below range {0} {1} {2} {3} {4}", new object[]
			{
				num,
				num2,
				num3,
				num4,
				this.cellCount
			}));
		}
		return num4;
	}

	// Token: 0x06005E37 RID: 24119 RVA: 0x002152E0 File Offset: 0x002134E0
	[return: TupleElementNames(new string[]
	{
		"x",
		"y",
		"layer"
	})]
	public ValueTuple<int, int, int> DeconstructGroupId(int groupId)
	{
		groupId -= this.startID;
		int a;
		int item = Math.DivRem(groupId, this.numIDsPerLayer, out a);
		int item2;
		return new ValueTuple<int, int, int>(Math.DivRem(a, this.cellCount, out item2), item2, item);
	}

	// Token: 0x06005E38 RID: 24120 RVA: 0x0021531C File Offset: 0x0021351C
	private Bounds GetBounds(uint uid)
	{
		ValueTuple<int, int, int> valueTuple = this.DeconstructGroupId((int)uid);
		int item = valueTuple.Item1;
		int item2 = valueTuple.Item2;
		int item3 = valueTuple.Item3;
		Vector3 vector = new Vector3(this.GridToPosition(item) - this.halfCellSize, 0f, this.GridToPosition(item2) - this.halfCellSize);
		Vector3 max = new Vector3(vector.x + this.cellSize, 0f, vector.z + this.cellSize);
		if (item3 == 4)
		{
			vector.y = global::DeepSeaManager.DeepSeaBounds.min.y;
			max.y = this.dynamicDungeonsThreshold;
		}
		else if (item3 == 0 || item3 == 3)
		{
			vector.y = global::NetworkVisibilityGrid.cavesThreshold;
			max.y = this.dynamicDungeonsThreshold;
		}
		else if (item3 == 1)
		{
			vector.y = global::NetworkVisibilityGrid.tunnelsThreshold;
			max.y = global::NetworkVisibilityGrid.cavesThreshold - float.Epsilon;
		}
		else if (item3 == 2)
		{
			vector.y = -10000f;
			max.y = global::NetworkVisibilityGrid.tunnelsThreshold - float.Epsilon;
		}
		else if (item3 >= 10)
		{
			int num = item3 - 10;
			vector.y = this.dynamicDungeonsThreshold + (float)num * this.dynamicDungeonsInterval + float.Epsilon;
			max.y = vector.y + this.dynamicDungeonsInterval;
		}
		else
		{
			Debug.LogError(string.Format("Cannot get bounds for unknown layer {0}!", item3), this);
		}
		return new Bounds
		{
			min = vector,
			max = max
		};
	}

	// Token: 0x06005E39 RID: 24121 RVA: 0x0021549C File Offset: 0x0021369C
	public void OnGroupAdded(Group group)
	{
		if (group.restricted)
		{
			return;
		}
		group.bounds = this.GetBounds(group.ID);
	}

	// Token: 0x06005E3A RID: 24122 RVA: 0x002154BC File Offset: 0x002136BC
	public bool IsInside(Group group, Vector3 vPos)
	{
		bool flag = false || group.ID == 0U || group.bounds.Contains(vPos);
		if (!group.restricted)
		{
			flag = (flag || group.bounds.SqrDistance(vPos) < this.switchTolerance);
		}
		return flag;
	}

	// Token: 0x06005E3B RID: 24123 RVA: 0x00215514 File Offset: 0x00213714
	public bool IsVisibleFromFar(Group from, Group to)
	{
		int visibilityRadiusFarOverride = ConVar.Net.visibilityRadiusFarOverride;
		int radius = (visibilityRadiusFarOverride > 0) ? visibilityRadiusFarOverride : this.visibilityRadiusFar;
		return this.IsVisibleFrom(from, to, radius);
	}

	// Token: 0x06005E3C RID: 24124 RVA: 0x00215540 File Offset: 0x00213740
	public bool IsVisibleFromNear(Group from, Group to)
	{
		int visibilityRadiusNearOverride = ConVar.Net.visibilityRadiusNearOverride;
		int radius = (visibilityRadiusNearOverride > 0) ? visibilityRadiusNearOverride : this.visibilityRadiusNear;
		return this.IsVisibleFrom(from, to, radius);
	}

	// Token: 0x06005E3D RID: 24125 RVA: 0x0021556C File Offset: 0x0021376C
	private bool IsVisibleFrom(Group from, Group to, int radius)
	{
		if (to.isGlobal)
		{
			return true;
		}
		if ((ulong)from.ID < (ulong)((long)this.startID))
		{
			return from.restricted && from == to;
		}
		ValueTuple<int, int, int> valueTuple = this.DeconstructGroupId((int)from.ID);
		int item = valueTuple.Item1;
		int item2 = valueTuple.Item2;
		int item3 = valueTuple.Item3;
		if (item3 == 4)
		{
			if (to.ID == 3U)
			{
				return true;
			}
		}
		else if (to.ID == 2U)
		{
			return true;
		}
		if (from.restricted)
		{
			return from == to;
		}
		ValueTuple<int, int, int> valueTuple2 = this.DeconstructGroupId((int)to.ID);
		int item4 = valueTuple2.Item1;
		int item5 = valueTuple2.Item2;
		int item6 = valueTuple2.Item3;
		int num = Math.Abs(item4 - item);
		int num2 = Math.Abs(item5 - item2);
		if (num > radius || num2 > radius)
		{
			return false;
		}
		if (item3 == item6)
		{
			return true;
		}
		switch (item3)
		{
		case 0:
			if (item6 == 1)
			{
				return true;
			}
			break;
		case 1:
			if (item6 == 2 || item6 == 0)
			{
				return true;
			}
			break;
		case 2:
			if (item6 == 1)
			{
				return true;
			}
			break;
		}
		return false;
	}

	// Token: 0x06005E3E RID: 24126 RVA: 0x00215660 File Offset: 0x00213860
	public Group GetGroup(Vector3 vPos)
	{
		uint id = this.GetID(vPos);
		if (id == 0U)
		{
			return null;
		}
		Group group = Network.Net.sv.visibility.Get(id);
		if (ConVar.Net.network_group_debug && !this.IsInside(group, vPos))
		{
			float num = group.bounds.SqrDistance(vPos);
			string[] array = new string[6];
			array[0] = "Group is inside is all fucked ";
			array[1] = id.ToString();
			array[2] = "/";
			array[3] = num.ToString();
			array[4] = "/";
			int num2 = 5;
			Vector3 vector = vPos;
			array[num2] = vector.ToString();
			Debug.Log(string.Concat(array));
		}
		return group;
	}

	// Token: 0x06005E3F RID: 24127 RVA: 0x002156F8 File Offset: 0x002138F8
	public void GetVisibleFromFar(Group group, ListHashSet<Group> groups)
	{
		int visibilityRadiusFarOverride = ConVar.Net.visibilityRadiusFarOverride;
		int radius = (visibilityRadiusFarOverride > 0) ? visibilityRadiusFarOverride : this.visibilityRadiusFar;
		this.GetVisibleFrom(group, groups, radius);
	}

	// Token: 0x06005E40 RID: 24128 RVA: 0x00215724 File Offset: 0x00213924
	public void GetVisibleFromNear(Group group, ListHashSet<Group> groups)
	{
		int visibilityRadiusNearOverride = ConVar.Net.visibilityRadiusNearOverride;
		int radius = (visibilityRadiusNearOverride > 0) ? visibilityRadiusNearOverride : this.visibilityRadiusNear;
		this.GetVisibleFrom(group, groups, radius);
	}

	// Token: 0x06005E41 RID: 24129 RVA: 0x00215750 File Offset: 0x00213950
	private void GetGlobalNetworkGroups(Group group, ListHashSet<Group> groups)
	{
		groups.Add(Network.Net.sv.visibility.Get(0U));
		if ((ulong)group.ID < (ulong)((long)this.startID))
		{
			return;
		}
		if (this.DeconstructGroupId((int)group.ID).Item3 == 4)
		{
			groups.Add(global::BaseNetworkable.DeepSeaGroup);
			return;
		}
		groups.Add(global::BaseNetworkable.MainIslandGroup);
	}

	// Token: 0x06005E42 RID: 24130 RVA: 0x002157B4 File Offset: 0x002139B4
	private void GetVisibleFrom(Group group, ListHashSet<Group> groups, int radius)
	{
		if (Interface.CallHook("OnNetworkSubscriptionsGather", this, group, groups, radius) != null)
		{
			return;
		}
		global::NetworkVisibilityGrid.<>c__DisplayClass48_0 CS$<>8__locals1;
		CS$<>8__locals1.groups = groups;
		CS$<>8__locals1.<>4__this = this;
		this.GetGlobalNetworkGroups(group, CS$<>8__locals1.groups);
		if (group.restricted)
		{
			CS$<>8__locals1.groups.Add(group);
			return;
		}
		int id = (int)group.ID;
		if (id < this.startID)
		{
			return;
		}
		ValueTuple<int, int, int> valueTuple = this.DeconstructGroupId(id);
		int item = valueTuple.Item1;
		int item2 = valueTuple.Item2;
		int item3 = valueTuple.Item3;
		this.<GetVisibleFrom>g__AddLayers|48_0(item, item2, item3, ref CS$<>8__locals1);
		for (int i = 1; i <= radius; i++)
		{
			this.<GetVisibleFrom>g__AddLayers|48_0(item - i, item2, item3, ref CS$<>8__locals1);
			this.<GetVisibleFrom>g__AddLayers|48_0(item + i, item2, item3, ref CS$<>8__locals1);
			this.<GetVisibleFrom>g__AddLayers|48_0(item, item2 - i, item3, ref CS$<>8__locals1);
			this.<GetVisibleFrom>g__AddLayers|48_0(item, item2 + i, item3, ref CS$<>8__locals1);
			for (int j = 1; j < i; j++)
			{
				this.<GetVisibleFrom>g__AddLayers|48_0(item - i, item2 - j, item3, ref CS$<>8__locals1);
				this.<GetVisibleFrom>g__AddLayers|48_0(item - i, item2 + j, item3, ref CS$<>8__locals1);
				this.<GetVisibleFrom>g__AddLayers|48_0(item + i, item2 - j, item3, ref CS$<>8__locals1);
				this.<GetVisibleFrom>g__AddLayers|48_0(item + i, item2 + j, item3, ref CS$<>8__locals1);
				this.<GetVisibleFrom>g__AddLayers|48_0(item - j, item2 - i, item3, ref CS$<>8__locals1);
				this.<GetVisibleFrom>g__AddLayers|48_0(item + j, item2 - i, item3, ref CS$<>8__locals1);
				this.<GetVisibleFrom>g__AddLayers|48_0(item - j, item2 + i, item3, ref CS$<>8__locals1);
				this.<GetVisibleFrom>g__AddLayers|48_0(item + j, item2 + i, item3, ref CS$<>8__locals1);
			}
			this.<GetVisibleFrom>g__AddLayers|48_0(item - i, item2 - i, item3, ref CS$<>8__locals1);
			this.<GetVisibleFrom>g__AddLayers|48_0(item - i, item2 + i, item3, ref CS$<>8__locals1);
			this.<GetVisibleFrom>g__AddLayers|48_0(item + i, item2 - i, item3, ref CS$<>8__locals1);
			this.<GetVisibleFrom>g__AddLayers|48_0(item + i, item2 + i, item3, ref CS$<>8__locals1);
		}
	}

	// Token: 0x06005E45 RID: 24133 RVA: 0x002159FC File Offset: 0x00213BFC
	[CompilerGenerated]
	private void <GetVisibleFrom>g__AddLayers|48_0(int groupX, int groupY, int groupLayer, ref global::NetworkVisibilityGrid.<>c__DisplayClass48_0 A_4)
	{
		this.<GetVisibleFrom>g__Add|48_1(groupX, groupY, groupLayer, ref A_4);
		if (groupLayer == 0)
		{
			this.<GetVisibleFrom>g__Add|48_1(groupX, groupY, 1, ref A_4);
		}
		if (groupLayer == 1)
		{
			this.<GetVisibleFrom>g__Add|48_1(groupX, groupY, 2, ref A_4);
			this.<GetVisibleFrom>g__Add|48_1(groupX, groupY, 0, ref A_4);
		}
		if (groupLayer == 2)
		{
			this.<GetVisibleFrom>g__Add|48_1(groupX, groupY, 1, ref A_4);
		}
	}

	// Token: 0x06005E46 RID: 24134 RVA: 0x00215A4C File Offset: 0x00213C4C
	[CompilerGenerated]
	private void <GetVisibleFrom>g__Add|48_1(int groupX, int groupY, int groupLayer, ref global::NetworkVisibilityGrid.<>c__DisplayClass48_0 A_4)
	{
		A_4.groups.Add(Network.Net.sv.visibility.Get(this.CoordToID(groupX, groupY, groupLayer)));
	}

	// Token: 0x04004CF5 RID: 19701
	public const int overworldLayer = 0;

	// Token: 0x04004CF6 RID: 19702
	public const int cavesLayer = 1;

	// Token: 0x04004CF7 RID: 19703
	public const int tunnelsLayer = 2;

	// Token: 0x04004CF8 RID: 19704
	public const int tutorialsLayer = 3;

	// Token: 0x04004CF9 RID: 19705
	public const int deepSeaLayer = 4;

	// Token: 0x04004CFA RID: 19706
	public const int dynamicDungeonsFirstLayer = 10;

	// Token: 0x04004CFB RID: 19707
	public const int GlobalId = 0;

	// Token: 0x04004CFC RID: 19708
	public const int LimboId = 1;

	// Token: 0x04004CFD RID: 19709
	public const int MainIslandId = 2;

	// Token: 0x04004CFE RID: 19710
	public const int DeepSeaId = 3;

	// Token: 0x04004CFF RID: 19711
	public const int TutorialNetworkGroupStart = 100;

	// Token: 0x04004D00 RID: 19712
	public const int TutorialNetworkGroupEnd = 1000;

	// Token: 0x04004D01 RID: 19713
	public int startID = 1024;

	// Token: 0x04004D02 RID: 19714
	public int gridSize = 100;

	// Token: 0x04004D03 RID: 19715
	public int cellCount = 32;

	// Token: 0x04004D04 RID: 19716
	[FormerlySerializedAs("visibilityRadius")]
	public int visibilityRadiusFar = 2;

	// Token: 0x04004D05 RID: 19717
	public int visibilityRadiusNear = 1;

	// Token: 0x04004D06 RID: 19718
	public float switchTolerance = 20f;

	// Token: 0x04004D07 RID: 19719
	public static float cavesThreshold = -5f;

	// Token: 0x04004D08 RID: 19720
	public static float tunnelsThreshold = -50f;

	// Token: 0x04004D09 RID: 19721
	public float dynamicDungeonsThreshold = 1000f;

	// Token: 0x04004D0A RID: 19722
	public float dynamicDungeonsInterval = 100f;

	// Token: 0x04004D0B RID: 19723
	private float halfGridSize;

	// Token: 0x04004D0C RID: 19724
	private float cellSize;

	// Token: 0x04004D0D RID: 19725
	private float halfCellSize;

	// Token: 0x04004D0E RID: 19726
	private int numIDsPerLayer;
}
