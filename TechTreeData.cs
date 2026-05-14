using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using Oxide.Core;
using Rust;
using UnityEngine;

// Token: 0x02000B67 RID: 2919
[CreateAssetMenu(fileName = "NewTechTree", menuName = "Rust/Tech Tree", order = 2)]
public class TechTreeData : ScriptableObject
{
	// Token: 0x060057D4 RID: 22484 RVA: 0x001F1918 File Offset: 0x001EFB18
	public global::TechTreeData.NodeInstance GetByID(int id)
	{
		if (UnityEngine.Application.isPlaying)
		{
			if (this._idToNode == null)
			{
				this._idToNode = this.nodes.ToDictionary((global::TechTreeData.NodeInstance n) => n.id, (global::TechTreeData.NodeInstance n) => n);
			}
			global::TechTreeData.NodeInstance result;
			this._idToNode.TryGetValue(id, out result);
			return result;
		}
		this._idToNode = null;
		foreach (global::TechTreeData.NodeInstance nodeInstance in this.nodes)
		{
			if (nodeInstance.id == id)
			{
				return nodeInstance;
			}
		}
		return null;
	}

	// Token: 0x060057D5 RID: 22485 RVA: 0x001F19EC File Offset: 0x001EFBEC
	public global::TechTreeData.NodeInstance GetEntryNode()
	{
		if (UnityEngine.Application.isPlaying && this._entryNode != null && this._entryNode.groupName == "Entry")
		{
			return this._entryNode;
		}
		this._entryNode = null;
		foreach (global::TechTreeData.NodeInstance nodeInstance in this.nodes)
		{
			if (nodeInstance.groupName == "Entry")
			{
				this._entryNode = nodeInstance;
				return nodeInstance;
			}
		}
		Debug.LogError("NO ENTRY NODE FOR TECH TREE, This will Fail hard");
		return null;
	}

	// Token: 0x060057D6 RID: 22486 RVA: 0x001F1A98 File Offset: 0x001EFC98
	public void ClearInputs(global::TechTreeData.NodeInstance node)
	{
		foreach (int id in node.outputs)
		{
			global::TechTreeData.NodeInstance byID = this.GetByID(id);
			byID.inputs.Clear();
			this.ClearInputs(byID);
		}
	}

	// Token: 0x060057D7 RID: 22487 RVA: 0x001F1B00 File Offset: 0x001EFD00
	public void SetupInputs(global::TechTreeData.NodeInstance node)
	{
		foreach (int id in node.outputs)
		{
			global::TechTreeData.NodeInstance byID = this.GetByID(id);
			if (!byID.inputs.Contains(node.id))
			{
				byID.inputs.Add(node.id);
			}
			this.SetupInputs(byID);
		}
	}

	// Token: 0x060057D8 RID: 22488 RVA: 0x001F1B80 File Offset: 0x001EFD80
	public bool PlayerHasPathForUnlock(global::BasePlayer player, global::TechTreeData.NodeInstance node)
	{
		object obj = Interface.CallHook("CanUnlockTechTreeNodePath", player, node, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		global::TechTreeData.NodeInstance entryNode = this.GetEntryNode();
		return entryNode != null && this.CheckChainRecursive(player, entryNode, node);
	}

	// Token: 0x060057D9 RID: 22489 RVA: 0x001F1BC0 File Offset: 0x001EFDC0
	public bool CheckChainRecursive(global::BasePlayer player, global::TechTreeData.NodeInstance start, global::TechTreeData.NodeInstance target)
	{
		if (start.groupName != "Entry")
		{
			if (start.IsGroup())
			{
				using (List<int>.Enumerator enumerator = start.inputs.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						int id = enumerator.Current;
						if (!this.PlayerHasPathForUnlock(player, this.GetByID(id)))
						{
							return false;
						}
					}
					goto IL_7A;
				}
			}
			if (start.itemDef.IsAllowed(EraRestriction.Craft) && !this.HasPlayerUnlocked(player, start))
			{
				return false;
			}
		}
		IL_7A:
		bool result = false;
		foreach (int num in start.outputs)
		{
			if (num == target.id)
			{
				return true;
			}
			if (this.CheckChainRecursive(player, this.GetByID(num), target))
			{
				result = true;
			}
		}
		return result;
	}

	// Token: 0x060057DA RID: 22490 RVA: 0x001F1CBC File Offset: 0x001EFEBC
	public bool PlayerCanUnlock(global::BasePlayer player, global::TechTreeData.NodeInstance node)
	{
		object obj = Interface.CallHook("CanUnlockTechTreeNode", player, node, this);
		if (obj is bool)
		{
			return (bool)obj;
		}
		return this.PlayerHasPathForUnlock(player, node) && !this.HasPlayerUnlocked(player, node);
	}

	// Token: 0x060057DB RID: 22491 RVA: 0x001F1D00 File Offset: 0x001EFF00
	public bool HasPlayerUnlocked(global::BasePlayer player, global::TechTreeData.NodeInstance node)
	{
		if (node.IsGroup())
		{
			bool result = true;
			foreach (int id in node.outputs)
			{
				global::TechTreeData.NodeInstance byID = this.GetByID(id);
				if (!this.HasPlayerUnlocked(player, byID))
				{
					result = false;
				}
			}
			return result;
		}
		return player.blueprints.HasUnlocked(node.itemDef);
	}

	// Token: 0x060057DC RID: 22492 RVA: 0x001F1D80 File Offset: 0x001EFF80
	public void GetNodesRequiredToUnlock(global::BasePlayer player, global::TechTreeData.NodeInstance node, List<global::TechTreeData.NodeInstance> foundNodes)
	{
		foundNodes.Add(node);
		if (node == this.GetEntryNode())
		{
			return;
		}
		if (node.inputs.Count == 1)
		{
			this.GetNodesRequiredToUnlock(player, this.GetByID(node.inputs[0]), foundNodes);
			return;
		}
		List<global::TechTreeData.NodeInstance> list = Pool.Get<List<global::TechTreeData.NodeInstance>>();
		int num = int.MaxValue;
		foreach (int id in node.inputs)
		{
			List<global::TechTreeData.NodeInstance> list2 = Pool.Get<List<global::TechTreeData.NodeInstance>>();
			this.GetNodesRequiredToUnlock(player, this.GetByID(id), list2);
			int num2 = 0;
			foreach (global::TechTreeData.NodeInstance nodeInstance in list2)
			{
				if (!(nodeInstance.itemDef == null) && !this.HasPlayerUnlocked(player, nodeInstance))
				{
					int num3;
					num2 += global::Workbench.ScrapForResearch(nodeInstance.itemDef, 0, out num3);
				}
			}
			if (num2 < num)
			{
				list.Clear();
				list.AddRange(list2);
				num = num2;
			}
			Pool.FreeUnmanaged<global::TechTreeData.NodeInstance>(ref list2);
		}
		foundNodes.AddRange(list);
		Pool.FreeUnmanaged<global::TechTreeData.NodeInstance>(ref list);
	}

	// Token: 0x060057DD RID: 22493 RVA: 0x001F1EC4 File Offset: 0x001F00C4
	public bool IsAllowedInEra(Era era)
	{
		return this.AllowedEras == null || this.AllowedEras.Count == 0 || this.AllowedEras.Contains(era);
	}

	// Token: 0x060057DE RID: 22494 RVA: 0x001F1EEC File Offset: 0x001F00EC
	public bool IsAllowedInGameMode(bool isServer)
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(isServer);
		if (activeGameMode == null)
		{
			return !this.RequireGameMode;
		}
		return activeGameMode.IsAllowed(this);
	}

	// Token: 0x040045C2 RID: 17858
	public string shortname;

	// Token: 0x040045C3 RID: 17859
	public int nextID;

	// Token: 0x040045C4 RID: 17860
	public int techTreeLevel;

	// Token: 0x040045C5 RID: 17861
	public global::SoundDefinition openSound;

	// Token: 0x040045C6 RID: 17862
	public global::SoundDefinition closeSound;

	// Token: 0x040045C7 RID: 17863
	public List<Era> AllowedEras;

	// Token: 0x040045C8 RID: 17864
	[Tooltip("If true, this tech tree will only appear in a gamemode if it is assigned as allowed on the gamemode asset.")]
	public bool RequireGameMode;

	// Token: 0x040045C9 RID: 17865
	private Dictionary<int, global::TechTreeData.NodeInstance> _idToNode;

	// Token: 0x040045CA RID: 17866
	private global::TechTreeData.NodeInstance _entryNode;

	// Token: 0x040045CB RID: 17867
	public List<global::TechTreeData.NodeInstance> nodes = new List<global::TechTreeData.NodeInstance>();

	// Token: 0x02000B68 RID: 2920
	[Serializable]
	public class NodeInstance
	{
		// Token: 0x060057E0 RID: 22496 RVA: 0x001F1F30 File Offset: 0x001F0130
		public bool IsGroup()
		{
			return this.itemDef == null && this.groupName != "Entry" && !string.IsNullOrEmpty(this.groupName);
		}

		// Token: 0x040045CC RID: 17868
		public int id;

		// Token: 0x040045CD RID: 17869
		public global::ItemDefinition itemDef;

		// Token: 0x040045CE RID: 17870
		public Vector2 graphPosition;

		// Token: 0x040045CF RID: 17871
		public List<int> outputs = new List<int>();

		// Token: 0x040045D0 RID: 17872
		public List<int> inputs = new List<int>();

		// Token: 0x040045D1 RID: 17873
		public string groupName;

		// Token: 0x040045D2 RID: 17874
		public int costOverride = -1;
	}
}
