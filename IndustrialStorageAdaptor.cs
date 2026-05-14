using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x0200020C RID: 524
public class IndustrialStorageAdaptor : global::IndustrialEntity, global::IIndustrialStorage
{
	// Token: 0x0600239B RID: 9115 RVA: 0x000DD444 File Offset: 0x000DB644
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("IndustrialStorageAdaptor.OnRpcMessage", 0))
		{
			if (rpc == 3920035167U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - UpdatedStorageSettings ");
				}
				using (TimeWarning.New("UpdatedStorageSettings", 0))
				{
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg2 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.UpdatedStorageSettings(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in UpdatedStorageSettings", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x0600239C RID: 9116 RVA: 0x000DD578 File Offset: 0x000DB778
	public bool sortingEnabled
	{
		get
		{
			return this.currentSortSettings.enabled;
		}
	}

	// Token: 0x0600239D RID: 9117 RVA: 0x000DD588 File Offset: 0x000DB788
	private void SaveSorting(global::BaseNetworkable.SaveInfo info)
	{
		if (this.sortingEnabled)
		{
			info.msg.storageAdaptor = Facepunch.Pool.Get<StorageAdaptor>();
			ProtoBuf.SortSettings sortSettings = Facepunch.Pool.Get<ProtoBuf.SortSettings>();
			this.currentSortSettings.SaveTo(sortSettings);
			info.msg.storageAdaptor.sortingSettings = sortSettings;
		}
	}

	// Token: 0x0600239E RID: 9118 RVA: 0x000DD5D0 File Offset: 0x000DB7D0
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		return this.GetCurrentEnergy();
	}

	// Token: 0x0600239F RID: 9119 RVA: 0x000DD5D8 File Offset: 0x000DB7D8
	public void RequestSort()
	{
		using (TimeWarning.New("RequestSort", 0))
		{
			if (!this.ignoreRequest && this.IsPowered())
			{
				if (this.addToQueueAction == null)
				{
					this.addToQueueAction = new Action(this.AddToQueue);
				}
				if (base.IsInvoking(this.addToQueueAction))
				{
					base.CancelInvoke(this.addToQueueAction);
				}
				base.Invoke(this.addToQueueAction, 1f);
			}
		}
	}

	// Token: 0x060023A0 RID: 9120 RVA: 0x000DD664 File Offset: 0x000DB864
	private void AddToQueue()
	{
		global::IndustrialStorageAdaptor.SortQueue.Add(this);
	}

	// Token: 0x060023A1 RID: 9121 RVA: 0x000DD674 File Offset: 0x000DB874
	private bool ApplySorting()
	{
		global::ItemContainer container = this.Container;
		if (!this.sortingEnabled)
		{
			return false;
		}
		if (!ConVar.Server.allowSorting)
		{
			return false;
		}
		bool flag;
		if (this.cachedParent != null)
		{
			global::StorageContainer storageContainer = this.cachedParent as global::StorageContainer;
			if (storageContainer != null)
			{
				flag = storageContainer.allowSorting;
				goto IL_40;
			}
		}
		flag = false;
		IL_40:
		if (!flag)
		{
			return false;
		}
		if (container == null || container.itemList == null || container.itemList.Count == 0)
		{
			return false;
		}
		List<global::Item> list = Facepunch.Pool.GetList<global::Item>();
		if (this.currentSortSettings.stack)
		{
			foreach (global::Item item in container.itemList)
			{
				if (item.amount < item.info.stackable)
				{
					list.Add(item);
				}
			}
			for (int i = 0; i < container.itemList.Count; i++)
			{
				global::Item item2 = container.itemList[i];
				if (item2.amount > 0 && item2.amount < item2.info.stackable)
				{
					int num = -1;
					for (int j = 0; j < list.Count; j++)
					{
						if (list[j].CanStack(item2))
						{
							num = j;
							break;
						}
					}
					if (num != -1)
					{
						int num2 = Mathf.Clamp(item2.amount, 0, list[num].info.stackable - list[num].amount);
						list[num].amount += num2;
						item2.UseItem(num2);
					}
				}
			}
			list.Clear();
		}
		foreach (global::Item item3 in container.itemList)
		{
			list.Add(item3);
		}
		switch (this.currentSortSettings.mode)
		{
		case global::IndustrialStorageAdaptor.SortSettings.SortMode.Name:
			using (TimeWarning.New("NameComparer", 0))
			{
				global::IndustrialStorageAdaptor.nameComparer.language = this.currentSortSettings.translateLanguage;
				list.Sort(global::IndustrialStorageAdaptor.nameComparer);
				goto IL_30B;
			}
			break;
		case global::IndustrialStorageAdaptor.SortSettings.SortMode.Count:
			break;
		case global::IndustrialStorageAdaptor.SortSettings.SortMode.Condition:
			goto IL_26B;
		case global::IndustrialStorageAdaptor.SortSettings.SortMode.Category:
			goto IL_294;
		case global::IndustrialStorageAdaptor.SortSettings.SortMode.Custom:
			goto IL_2BA;
		default:
			goto IL_30B;
		}
		using (TimeWarning.New("CountComparer", 0))
		{
			list.Sort(global::IndustrialStorageAdaptor.countComparer);
			goto IL_30B;
		}
		IL_26B:
		using (TimeWarning.New("ConditionComparer", 0))
		{
			list.Sort(global::IndustrialStorageAdaptor.conditionComparer);
			goto IL_30B;
		}
		IL_294:
		using (TimeWarning.New("CategoryComparer", 0))
		{
			list.Sort(global::IndustrialStorageAdaptor.categoryComparer);
			goto IL_30B;
		}
		IL_2BA:
		using (TimeWarning.New("CustomListComparer", 0))
		{
			list.Sort(global::IndustrialStorageAdaptor.slotComparer);
			global::IndustrialStorageAdaptor.customListComparer.compareList = this.currentSortSettings.customList;
			list.Sort(global::IndustrialStorageAdaptor.customListComparer);
			global::IndustrialStorageAdaptor.customListComparer.compareList = null;
		}
		IL_30B:
		if (this.currentSortSettings.reverse)
		{
			using (TimeWarning.New("Reverse", 0))
			{
				list.Reverse();
			}
		}
		bool result = false;
		for (int k = 0; k < list.Count; k++)
		{
			if (list[k].position != k)
			{
				list[k].position = k;
				result = true;
			}
		}
		Facepunch.Pool.FreeList<global::Item>(ref list);
		try
		{
			this.ignoreRequest = true;
			container.MarkDirty();
		}
		finally
		{
			this.ignoreRequest = false;
		}
		return result;
	}

	// Token: 0x060023A2 RID: 9122 RVA: 0x000DDA84 File Offset: 0x000DBC84
	[global::BaseEntity.RPC_Server]
	public void UpdatedStorageSettings(global::BaseEntity.RPCMessage msg)
	{
		using (ProtoBuf.SortSettings sortSettings = msg.read.Proto<ProtoBuf.SortSettings>(null))
		{
			if (sortSettings == null)
			{
				this.currentSortSettings = default(global::IndustrialStorageAdaptor.SortSettings);
			}
			else
			{
				this.currentSortSettings.LoadFrom(sortSettings);
			}
		}
		this.Container.MarkDirty();
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x060023A3 RID: 9123 RVA: 0x000DDAEC File Offset: 0x000DBCEC
	private void LoadSorting(global::BaseNetworkable.LoadInfo info)
	{
		if (info.msg.storageAdaptor != null && info.msg.storageAdaptor.sortingSettings != null)
		{
			if (this.currentSortSettings.enabled)
			{
				this.currentSortSettings = default(global::IndustrialStorageAdaptor.SortSettings);
			}
			this.currentSortSettings.LoadFrom(info.msg.storageAdaptor.sortingSettings);
			return;
		}
		this.currentSortSettings = default(global::IndustrialStorageAdaptor.SortSettings);
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x060023A4 RID: 9124 RVA: 0x000DDB5C File Offset: 0x000DBD5C
	public global::BaseEntity cachedParent
	{
		get
		{
			if (this._cachedParent == null)
			{
				this._cachedParent = base.GetParentEntity();
			}
			return this._cachedParent;
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x060023A5 RID: 9125 RVA: 0x000DDB80 File Offset: 0x000DBD80
	public global::ItemContainer Container
	{
		get
		{
			if (this.cachedContainer == null)
			{
				global::StorageContainer storageContainer = this.cachedParent as global::StorageContainer;
				this.cachedContainer = ((storageContainer != null) ? storageContainer.inventory : null);
				if (this.cachedContainer == null)
				{
					global::ContainerIOEntity containerIOEntity = this.cachedParent as global::ContainerIOEntity;
					this.cachedContainer = ((containerIOEntity != null) ? containerIOEntity.inventory : null);
				}
			}
			return this.cachedContainer;
		}
	}

	// Token: 0x060023A6 RID: 9126 RVA: 0x000DDBE0 File Offset: 0x000DBDE0
	public override void ServerInit()
	{
		base.ServerInit();
		this._cachedParent = null;
		this.cachedContainer = null;
	}

	// Token: 0x060023A7 RID: 9127 RVA: 0x000DDBF8 File Offset: 0x000DBDF8
	public Vector2i InputSlotRange(int slotIndex)
	{
		if (this.cachedParent != null)
		{
			global::IIndustrialStorage industrialStorage = this.cachedParent as global::IIndustrialStorage;
			if (industrialStorage != null)
			{
				return industrialStorage.InputSlotRange(slotIndex);
			}
			global::Locker locker = this.cachedParent as global::Locker;
			if (locker != null)
			{
				Vector3 localPosition = base.transform.localPosition;
				return locker.GetIndustrialSlotRange(localPosition);
			}
		}
		if (this.Container != null)
		{
			return new Vector2i(0, this.Container.capacity - 1);
		}
		return new Vector2i(0, 0);
	}

	// Token: 0x060023A8 RID: 9128 RVA: 0x000DDC70 File Offset: 0x000DBE70
	public Vector2i OutputSlotRange(int slotIndex)
	{
		if (this.cachedParent != null)
		{
			if (this.cachedParent is global::DropBox && this.Container != null)
			{
				return new Vector2i(0, this.Container.capacity - 1);
			}
			global::IIndustrialStorage industrialStorage = this.cachedParent as global::IIndustrialStorage;
			if (industrialStorage != null)
			{
				return industrialStorage.OutputSlotRange(slotIndex);
			}
			global::Locker locker = this.cachedParent as global::Locker;
			if (locker != null)
			{
				Vector3 localPosition = base.transform.localPosition;
				return locker.GetIndustrialSlotRange(localPosition);
			}
		}
		if (this.Container != null)
		{
			return new Vector2i(0, this.Container.capacity - 1);
		}
		return new Vector2i(0, 0);
	}

	// Token: 0x060023A9 RID: 9129 RVA: 0x000DDD14 File Offset: 0x000DBF14
	public void OnStorageItemTransferBegin()
	{
		if (this.cachedParent != null)
		{
			global::IIndustrialStorageCallbackReceiver industrialStorageCallbackReceiver = this.cachedParent as global::IIndustrialStorageCallbackReceiver;
			if (industrialStorageCallbackReceiver != null)
			{
				using (TimeWarning.New("IIndustrialStorageCallbackReceiver::OnIndustrialItemTransferBegins", 0))
				{
					industrialStorageCallbackReceiver.OnIndustrialItemTransferBegins();
				}
			}
		}
	}

	// Token: 0x060023AA RID: 9130 RVA: 0x000DDD6C File Offset: 0x000DBF6C
	public void OnStorageItemTransferEnd()
	{
		if (this.cachedParent != null)
		{
			global::IIndustrialStorageCallbackReceiver industrialStorageCallbackReceiver = this.cachedParent as global::IIndustrialStorageCallbackReceiver;
			if (industrialStorageCallbackReceiver != null)
			{
				industrialStorageCallbackReceiver.OnIndustrialItemTransferEnd();
			}
		}
	}

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x060023AB RID: 9131 RVA: 0x000DDD9C File Offset: 0x000DBF9C
	public global::BaseEntity IndustrialEntity
	{
		get
		{
			return this;
		}
	}

	// Token: 0x060023AC RID: 9132 RVA: 0x000DDDA0 File Offset: 0x000DBFA0
	public override void OnParentChanging(global::BaseEntity oldParent, global::BaseEntity newParent)
	{
		base.OnParentChanging(oldParent, newParent);
		if (newParent != null)
		{
			this.cachedContainer = null;
		}
	}

	// Token: 0x060023AD RID: 9133 RVA: 0x000DDDBC File Offset: 0x000DBFBC
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		this.SaveSorting(info);
	}

	// Token: 0x060023AE RID: 9134 RVA: 0x000DDDCC File Offset: 0x000DBFCC
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		if (inputSlot == 1)
		{
			this.cachedPassthroughPower = inputAmount;
			this.UpdateHasPower(inputAmount, inputSlot);
			base.MarkDirtyForceUpdateOutputs();
		}
	}

	// Token: 0x060023AF RID: 9135 RVA: 0x000DDDF0 File Offset: 0x000DBFF0
	public override int GetCurrentEnergy()
	{
		return Mathf.Clamp(this.cachedPassthroughPower - this.ConsumptionAmount(), 0, this.cachedPassthroughPower);
	}

	// Token: 0x060023B0 RID: 9136 RVA: 0x000DDE0C File Offset: 0x000DC00C
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.LoadSorting(info);
	}

	// Token: 0x060023B1 RID: 9137 RVA: 0x000DDE1C File Offset: 0x000DC01C
	public override int ConsumptionAmount()
	{
		return 1;
	}

	// Token: 0x060023B2 RID: 9138 RVA: 0x000DDE20 File Offset: 0x000DC020
	public void ClientNotifyItemAddRemoved(bool add)
	{
		if (add)
		{
			this.GreenLight.SetActive(false);
			this.GreenLight.SetActive(true);
			return;
		}
		this.RedLight.SetActive(false);
		this.RedLight.SetActive(true);
	}

	// Token: 0x04001249 RID: 4681
	public global::IndustrialStorageAdaptor.SortSettings currentSortSettings;

	// Token: 0x0400124A RID: 4682
	private static global::IndustrialStorageAdaptor.NameComparer nameComparer = new global::IndustrialStorageAdaptor.NameComparer();

	// Token: 0x0400124B RID: 4683
	private static global::IndustrialStorageAdaptor.CountComparer countComparer = new global::IndustrialStorageAdaptor.CountComparer();

	// Token: 0x0400124C RID: 4684
	private static global::IndustrialStorageAdaptor.ConditionComparer conditionComparer = new global::IndustrialStorageAdaptor.ConditionComparer();

	// Token: 0x0400124D RID: 4685
	private static global::IndustrialStorageAdaptor.CategoryComparer categoryComparer = new global::IndustrialStorageAdaptor.CategoryComparer();

	// Token: 0x0400124E RID: 4686
	private static global::IndustrialStorageAdaptor.CustomListComparer customListComparer = new global::IndustrialStorageAdaptor.CustomListComparer();

	// Token: 0x0400124F RID: 4687
	private static global::IndustrialStorageAdaptor.SlotComparer slotComparer = new global::IndustrialStorageAdaptor.SlotComparer();

	// Token: 0x04001250 RID: 4688
	public static global::IndustrialStorageAdaptor.SortingQueue SortQueue = new global::IndustrialStorageAdaptor.SortingQueue();

	// Token: 0x04001251 RID: 4689
	private Action addToQueueAction;

	// Token: 0x04001252 RID: 4690
	private bool ignoreRequest;

	// Token: 0x04001253 RID: 4691
	public GameObject GreenLight;

	// Token: 0x04001254 RID: 4692
	public GameObject RedLight;

	// Token: 0x04001255 RID: 4693
	public global::BaseEntity _cachedParent;

	// Token: 0x04001256 RID: 4694
	public global::ItemContainer cachedContainer;

	// Token: 0x04001257 RID: 4695
	private int cachedPassthroughPower;

	// Token: 0x0200020D RID: 525
	public struct SortSettings
	{
		// Token: 0x060023B5 RID: 9141 RVA: 0x000DDEB4 File Offset: 0x000DC0B4
		public void SaveTo(ProtoBuf.SortSettings settings)
		{
			settings.enabled = this.enabled;
			settings.sortMode = (int)this.mode;
			settings.reverse = this.reverse;
			settings.stack = this.stack;
			settings.translateLanguage = this.translateLanguage;
			if (this.customList != null)
			{
				settings.customList = Facepunch.Pool.GetList<string>();
				foreach (string item in this.customList)
				{
					settings.customList.Add(item);
				}
			}
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x000DDF5C File Offset: 0x000DC15C
		public void LoadFrom(ProtoBuf.SortSettings settings)
		{
			this.enabled = settings.enabled;
			this.mode = (global::IndustrialStorageAdaptor.SortSettings.SortMode)settings.sortMode;
			this.reverse = settings.reverse;
			this.stack = settings.stack;
			this.translateLanguage = settings.translateLanguage;
			if (settings.customList != null)
			{
				if (this.customList == null)
				{
					this.customList = new List<string>();
				}
				else
				{
					this.customList.Clear();
				}
				using (List<string>.Enumerator enumerator = settings.customList.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						string item = enumerator.Current;
						this.customList.Add(item);
					}
					return;
				}
			}
			this.customList = null;
		}

		// Token: 0x04001258 RID: 4696
		public bool enabled;

		// Token: 0x04001259 RID: 4697
		public global::IndustrialStorageAdaptor.SortSettings.SortMode mode;

		// Token: 0x0400125A RID: 4698
		public bool reverse;

		// Token: 0x0400125B RID: 4699
		public bool stack;

		// Token: 0x0400125C RID: 4700
		public string translateLanguage;

		// Token: 0x0400125D RID: 4701
		public List<string> customList;

		// Token: 0x0200020E RID: 526
		public enum SortMode
		{
			// Token: 0x0400125F RID: 4703
			Name,
			// Token: 0x04001260 RID: 4704
			Count,
			// Token: 0x04001261 RID: 4705
			Condition,
			// Token: 0x04001262 RID: 4706
			Category,
			// Token: 0x04001263 RID: 4707
			Custom,
			// Token: 0x04001264 RID: 4708
			LAST = 4
		}
	}

	// Token: 0x0200020F RID: 527
	public class NameComparer : IComparer<global::Item>
	{
		// Token: 0x060023B7 RID: 9143 RVA: 0x000DE020 File Offset: 0x000DC220
		public int Compare(global::Item x, global::Item y)
		{
			if (x == y)
			{
				return 0;
			}
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
			return string.Compare(this.<Compare>g__GetStringForItem|1_0(x), this.<Compare>g__GetStringForItem|1_0(y), StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x000DE05C File Offset: 0x000DC25C
		[CompilerGenerated]
		private string <Compare>g__GetStringForItem|1_0(global::Item i)
		{
			if (i.IsBlueprint())
			{
				return Translate.GetServerTranslation(i.blueprintTargetDef.displayName.token, this.language);
			}
			return Translate.GetServerTranslation(i.info.displayName.token, this.language);
		}

		// Token: 0x04001265 RID: 4709
		public string language = string.Empty;
	}

	// Token: 0x02000210 RID: 528
	public class SlotComparer : IComparer<global::Item>
	{
		// Token: 0x060023BA RID: 9146 RVA: 0x000DE0A8 File Offset: 0x000DC2A8
		public int Compare(global::Item x, global::Item y)
		{
			return global::IndustrialStorageAdaptor.SlotComparer.CompareStatic(x, y);
		}

		// Token: 0x060023BB RID: 9147 RVA: 0x000DE0B4 File Offset: 0x000DC2B4
		public static int CompareStatic(global::Item x, global::Item y)
		{
			if (x == y)
			{
				return 0;
			}
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
			return x.position.CompareTo(y.position);
		}
	}

	// Token: 0x02000211 RID: 529
	public class CountComparer : IComparer<global::Item>
	{
		// Token: 0x060023BD RID: 9149 RVA: 0x000DE0E0 File Offset: 0x000DC2E0
		public int Compare(global::Item x, global::Item y)
		{
			if (x == y)
			{
				return 0;
			}
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
			if (x.amount > y.amount)
			{
				return 1;
			}
			if (x.amount < y.amount)
			{
				return -1;
			}
			return global::IndustrialStorageAdaptor.SlotComparer.CompareStatic(x, y);
		}
	}

	// Token: 0x02000212 RID: 530
	public class ConditionComparer : IComparer<global::Item>
	{
		// Token: 0x060023BF RID: 9151 RVA: 0x000DE124 File Offset: 0x000DC324
		public int Compare(global::Item x, global::Item y)
		{
			if (x == y)
			{
				return 0;
			}
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
			if (!x.hasCondition || !y.hasCondition)
			{
				if (x.hasCondition == y.hasCondition)
				{
					return global::IndustrialStorageAdaptor.SlotComparer.CompareStatic(x, y);
				}
				if (!x.hasCondition)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				if (x.condition > y.condition)
				{
					return 1;
				}
				if (x.condition < y.condition)
				{
					return -1;
				}
				return global::IndustrialStorageAdaptor.SlotComparer.CompareStatic(x, y);
			}
		}
	}

	// Token: 0x02000213 RID: 531
	public class CategoryComparer : IComparer<global::Item>
	{
		// Token: 0x060023C1 RID: 9153 RVA: 0x000DE1A4 File Offset: 0x000DC3A4
		public int Compare(global::Item x, global::Item y)
		{
			if (x == y)
			{
				return 0;
			}
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
			global::ItemCategory category = x.info.category;
			global::ItemCategory category2 = y.info.category;
			if (category > category2)
			{
				return 1;
			}
			if (category < category2)
			{
				return -1;
			}
			return global::IndustrialStorageAdaptor.SlotComparer.CompareStatic(x, y);
		}
	}

	// Token: 0x02000214 RID: 532
	public class CustomListComparer : IComparer<global::Item>
	{
		// Token: 0x060023C3 RID: 9155 RVA: 0x000DE1F4 File Offset: 0x000DC3F4
		public int Compare(global::Item x, global::Item y)
		{
			if (x == y)
			{
				return 0;
			}
			if (y == null)
			{
				return 1;
			}
			if (x == null)
			{
				return -1;
			}
			int num = this.compareList.IndexOf(x.IsBlueprint() ? ("bp" + x.blueprintTargetDef.shortname) : x.info.shortname);
			int num2 = this.compareList.IndexOf(y.IsBlueprint() ? ("bp" + y.blueprintTargetDef.shortname) : y.info.shortname);
			if (num == -1 || num2 == -1)
			{
				if (num == num2)
				{
					return 0;
				}
				if (num <= num2)
				{
					return 1;
				}
				return -1;
			}
			else
			{
				if (num > num2)
				{
					return 1;
				}
				if (num < num2)
				{
					return -1;
				}
				return 0;
			}
		}

		// Token: 0x04001266 RID: 4710
		public List<string> compareList;
	}

	// Token: 0x02000215 RID: 533
	public class SortingQueue : ObjectWorkQueue<global::IndustrialStorageAdaptor>
	{
		// Token: 0x060023C5 RID: 9157 RVA: 0x000DE2A8 File Offset: 0x000DC4A8
		protected override void RunJob(global::IndustrialStorageAdaptor entity)
		{
			entity.ApplySorting();
		}
	}
}
