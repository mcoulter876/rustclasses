using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Network;
using Newtonsoft.Json;
using Oxide.Core;
using ProtoBuf;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000205 RID: 517
public class IndustrialConveyor : global::IndustrialEntity
{
	// Token: 0x06002339 RID: 9017 RVA: 0x000D9BB4 File Offset: 0x000D7DB4
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("IndustrialConveyor.OnRpcMessage", 0))
		{
			if (rpc == 617569194U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RPC_ChangeFilters ");
				}
				using (TimeWarning.New("RPC_ChangeFilters", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(617569194U, "RPC_ChangeFilters", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.MaxDistance.Test(617569194U, "RPC_ChangeFilters", this, player, 3f, false))
						{
							return true;
						}
					}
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
							this.RPC_ChangeFilters(msg2);
						}
					}
					catch (Exception exception)
					{
						UnityEngine.Debug.LogException(exception);
						player.Kick("RPC Error in RPC_ChangeFilters", true);
					}
				}
				return true;
			}
			if (rpc == 3731379386U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - Server_RequestUpToDateFilters ");
				}
				using (TimeWarning.New("Server_RequestUpToDateFilters", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(3731379386U, "Server_RequestUpToDateFilters", this, player, 1UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(3731379386U, "Server_RequestUpToDateFilters", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg3 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.Server_RequestUpToDateFilters(msg3);
						}
					}
					catch (Exception exception2)
					{
						UnityEngine.Debug.LogException(exception2);
						player.Kick("RPC Error in Server_RequestUpToDateFilters", true);
					}
				}
				return true;
			}
			if (rpc == 4167839872U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					UnityEngine.Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SvSwitch ");
				}
				using (TimeWarning.New("SvSwitch", 0))
				{
					using (TimeWarning.New("Conditions", 0))
					{
						if (!global::BaseEntity.RPC_Server.CallsPerSecond.Test(4167839872U, "SvSwitch", this, player, 2UL))
						{
							return true;
						}
						if (!global::BaseEntity.RPC_Server.IsVisible.Test(4167839872U, "SvSwitch", this, player, 3f))
						{
							return true;
						}
					}
					try
					{
						using (TimeWarning.New("Call", 0))
						{
							global::BaseEntity.RPCMessage msg4 = new global::BaseEntity.RPCMessage
							{
								connection = msg.connection,
								player = player,
								read = msg.read
							};
							this.SvSwitch(msg4);
						}
					}
					catch (Exception exception3)
					{
						UnityEngine.Debug.LogException(exception3);
						player.Kick("RPC Error in SvSwitch", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x0600233A RID: 9018 RVA: 0x000DA08C File Offset: 0x000D828C
	public override void OnFlagsChanged(global::BaseEntity.Flags old, global::BaseEntity.Flags next)
	{
		base.OnFlagsChanged(old, next);
		bool flag = next.HasFlag(global::BaseEntity.Flags.On);
		if (old.HasFlag(global::BaseEntity.Flags.On) != flag && base.isServer)
		{
			float conveyorMoveFrequency = ConVar.Server.conveyorMoveFrequency;
			if (flag && conveyorMoveFrequency > 0f)
			{
				base.InvokeRandomized(new Action(this.ScheduleMove), conveyorMoveFrequency, conveyorMoveFrequency, conveyorMoveFrequency * 0.5f);
				return;
			}
			base.CancelInvoke(new Action(this.ScheduleMove));
		}
	}

	// Token: 0x0600233B RID: 9019 RVA: 0x000DA110 File Offset: 0x000D8310
	private void ScheduleMove()
	{
		global::IndustrialEntity.Queue.Add(this);
	}

	// Token: 0x0600233C RID: 9020 RVA: 0x000DA120 File Offset: 0x000D8320
	private global::Item GetItemToMove(global::IIndustrialStorage storage, out global::IndustrialConveyor.ItemFilter associatedFilter, int slot, global::ItemContainer targetContainer = null)
	{
		associatedFilter = default(global::IndustrialConveyor.ItemFilter);
		ValueTuple<global::IndustrialConveyor.ItemFilter, int> valueTuple = default(ValueTuple<global::IndustrialConveyor.ItemFilter, int>);
		if (storage == null || storage.Container == null)
		{
			return null;
		}
		if (storage.Container.IsEmpty())
		{
			return null;
		}
		Vector2i vector2i = storage.OutputSlotRange(slot);
		foreach (global::Item item in storage.Container.itemList)
		{
			if (item.position >= vector2i.x && item.position <= vector2i.y)
			{
				valueTuple = default(ValueTuple<global::IndustrialConveyor.ItemFilter, int>);
				if (item != null && (this.filterItems.Count == 0 || this.FilterHasItem(item, out valueTuple)))
				{
					associatedFilter = valueTuple.Item1;
					if (targetContainer == null || !(associatedFilter.TargetItem != null) || associatedFilter.MaxAmountInOutput <= 0 || targetContainer.GetTotalItemAmount(item, vector2i.x, vector2i.y) < associatedFilter.MaxAmountInOutput)
					{
						return item;
					}
				}
			}
		}
		return null;
	}

	// Token: 0x0600233D RID: 9021 RVA: 0x000DA238 File Offset: 0x000D8438
	private bool FilterHasItem(global::Item item, [TupleElementNames(new string[]
	{
		"filter",
		"index"
	})] out ValueTuple<global::IndustrialConveyor.ItemFilter, int> filter)
	{
		filter = default(ValueTuple<global::IndustrialConveyor.ItemFilter, int>);
		bool result;
		using (TimeWarning.New("FilterHasItem", 0))
		{
			if (this.quickItemFilterLookup.TryGetValue(item.info, out filter))
			{
				result = true;
			}
			else if (this.quickItemCategoryLookup.TryGetValue(item.info.category, out filter))
			{
				result = true;
			}
			else if (item.IsBlueprint() && this.quickItemBlueprintLookup.TryGetValue(item.blueprintTargetDef, out filter))
			{
				result = true;
			}
			else
			{
				result = false;
			}
		}
		return result;
	}

	// Token: 0x0600233E RID: 9022 RVA: 0x000DA2CC File Offset: 0x000D84CC
	private bool FilterMatches(global::IndustrialConveyor.ItemFilter filter, global::Item item)
	{
		if (item.IsBlueprint() && filter.IsBlueprint && item.blueprintTargetDef == filter.TargetItem)
		{
			return true;
		}
		if (filter.TargetItem == item.info && !filter.IsBlueprint)
		{
			return true;
		}
		if (filter.TargetItem != null && item.info.isRedirectOf == filter.TargetItem)
		{
			return true;
		}
		if (filter.TargetCategory != null)
		{
			global::ItemCategory category = item.info.category;
			global::ItemCategory? targetCategory = filter.TargetCategory;
			if (category == targetCategory.GetValueOrDefault() & targetCategory != null)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x0600233F RID: 9023 RVA: 0x000DA37C File Offset: 0x000D857C
	private bool FilterContainerInput(global::IIndustrialStorage storage, int slot)
	{
		global::IIndustrialStorage industrialStorage = this.workerOutput;
		global::IndustrialConveyor.ItemFilter itemFilter;
		return this.GetItemToMove(storage, out itemFilter, slot, (industrialStorage != null) ? industrialStorage.Container : null) != null;
	}

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06002340 RID: 9024 RVA: 0x000DA3A8 File Offset: 0x000D85A8
	// (set) Token: 0x06002341 RID: 9025 RVA: 0x000DA3B0 File Offset: 0x000D85B0
	public bool strictMode { get; private set; }

	// Token: 0x06002342 RID: 9026 RVA: 0x000DA3BC File Offset: 0x000D85BC
	private int GetBufferRemainingForFilter(global::IndustrialConveyor.ItemFilter f)
	{
		int result;
		using (TimeWarning.New("GetBufferRemainingForFilter", 0))
		{
			foreach (global::IndustrialConveyor.ActiveBufferTransfer activeBufferTransfer in this.activeBuffers)
			{
				if (f.Equals(activeBufferTransfer.ForFilter))
				{
					return activeBufferTransfer.Remaining;
				}
			}
			result = 0;
		}
		return result;
	}

	// Token: 0x06002343 RID: 9027 RVA: 0x000DA448 File Offset: 0x000D8648
	private void DeductBufferRemaining(global::IndustrialConveyor.ItemFilter f, int amount)
	{
		using (TimeWarning.New("DeductBufferRemaining", 0))
		{
			for (int i = this.activeBuffers.Count - 1; i >= 0; i--)
			{
				global::IndustrialConveyor.ActiveBufferTransfer activeBufferTransfer = this.activeBuffers[i];
				if (f.Equals(activeBufferTransfer.ForFilter))
				{
					activeBufferTransfer.Remaining -= amount;
					if (activeBufferTransfer.Remaining <= 0)
					{
						this.activeBuffers.RemoveAt(i);
						i--;
					}
					else
					{
						this.activeBuffers[i] = activeBufferTransfer;
					}
				}
			}
		}
	}

	// Token: 0x06002344 RID: 9028 RVA: 0x000DA4E8 File Offset: 0x000D86E8
	private void ClearBufferForFilter(global::IndustrialConveyor.ItemFilter f)
	{
		using (TimeWarning.New("ClearBufferForFilter", 0))
		{
			for (int i = this.activeBuffers.Count - 1; i >= 0; i--)
			{
				global::IndustrialConveyor.ActiveBufferTransfer activeBufferTransfer = this.activeBuffers[i];
				if (f.Equals(activeBufferTransfer.ForFilter))
				{
					this.activeBuffers.RemoveAt(i);
				}
			}
		}
	}

	// Token: 0x06002345 RID: 9029 RVA: 0x000DA560 File Offset: 0x000D8760
	private void LoadContainerIntoItemList(List<global::Item> targetList, global::ItemContainer container)
	{
		targetList.Clear();
		for (int i = 0; i < container.capacity; i++)
		{
			targetList.Add(null);
		}
		foreach (global::Item item in container.itemList)
		{
			if (item != null && item.position >= 0 && item.position < targetList.Count)
			{
				targetList[item.position] = item;
			}
		}
	}

	// Token: 0x06002346 RID: 9030 RVA: 0x000DA5F4 File Offset: 0x000D87F4
	protected override void RunJob()
	{
		base.RunJob();
		this.RunConveyor();
	}

	// Token: 0x06002347 RID: 9031 RVA: 0x000DA604 File Offset: 0x000D8804
	public void RunConveyor()
	{
		global::IndustrialConveyor.<>c__DisplayClass53_0 CS$<>8__locals1;
		CS$<>8__locals1.<>4__this = this;
		if (ConVar.Server.conveyorMoveFrequency <= 0f)
		{
			return;
		}
		if (this.filterFunc == null)
		{
			this.filterFunc = new Func<global::IIndustrialStorage, int, bool>(this.FilterContainerInput);
		}
		global::IndustrialConveyor.notifyContainerMoveEnd.Clear();
		if (this.refreshInputOutputs)
		{
			this.refreshInputOutputs = false;
			this.splitInputs.Clear();
			this.splitOutputs.Clear();
			List<global::IOEntity> list = Facepunch.Pool.Get<List<global::IOEntity>>();
			base.FindContainerSource(this.splitInputs, 32, true, list, -1, 0);
			list.Clear();
			base.FindContainerSource(this.splitOutputs, 32, false, list, -1, this.MaxStackSizePerMove);
			Facepunch.Pool.FreeUnmanaged<global::IOEntity>(ref list);
			this.multiFrameTransferInProcess = false;
			this.multiFrameInputIndex = 0;
			this.multiFrameOutputIndex = 0;
		}
		using (TimeWarning.New("ParseFilter", 0))
		{
			if (this.filtersNeedParsing)
			{
				this.quickItemFilterLookup.Clear();
				this.quickItemCategoryLookup.Clear();
				this.quickItemBlueprintLookup.Clear();
				for (int i = 0; i < this.filterItems.Count; i++)
				{
					global::IndustrialConveyor.ItemFilter itemFilter = this.filterItems[i];
					if (!itemFilter.IsBlueprint && itemFilter.TargetItem != null)
					{
						this.quickItemFilterLookup.Add(itemFilter.TargetItem, new ValueTuple<global::IndustrialConveyor.ItemFilter, int>(itemFilter, i));
					}
					if (itemFilter.TargetCategory != null)
					{
						this.quickItemCategoryLookup.Add(itemFilter.TargetCategory.Value, new ValueTuple<global::IndustrialConveyor.ItemFilter, int>(itemFilter, i));
					}
					if (itemFilter.IsBlueprint)
					{
						this.quickItemBlueprintLookup.Add(itemFilter.TargetItem, new ValueTuple<global::IndustrialConveyor.ItemFilter, int>(itemFilter, i));
					}
				}
				this.filtersNeedParsing = false;
			}
		}
		CS$<>8__locals1.hasItems = this.CheckIfAnyInputPassesFilters(this.splitInputs);
		if (this.lastFilterState != null)
		{
			bool hasItems = CS$<>8__locals1.hasItems;
			bool? flag = this.lastFilterState;
			if (hasItems == flag.GetValueOrDefault() & flag != null)
			{
				goto IL_1F7;
			}
		}
		if (!CS$<>8__locals1.hasItems)
		{
			this.<RunConveyor>g__UpdateFilterPassthroughs|53_0(ref CS$<>8__locals1);
		}
		IL_1F7:
		if (!CS$<>8__locals1.hasItems)
		{
			return;
		}
		this.transferStopWatch.Restart();
		global::IndustrialConveyor.<>c__DisplayClass53_1 CS$<>8__locals2;
		CS$<>8__locals2.transfer = Facepunch.Pool.Get<IndustrialConveyorTransfer>();
		try
		{
			bool flag2 = false;
			bool flag3 = false;
			CS$<>8__locals2.transfer.ItemTransfers = Facepunch.Pool.Get<List<IndustrialConveyorTransfer.ItemTransfer>>();
			CS$<>8__locals2.transfer.inputEntities = Facepunch.Pool.Get<List<NetworkableId>>();
			CS$<>8__locals2.transfer.outputEntities = Facepunch.Pool.Get<List<NetworkableId>>();
			List<int> list2 = Facepunch.Pool.Get<List<int>>();
			global::IndustrialConveyor.filterPassList.Clear();
			global::IndustrialConveyor.item2ContainerLookup.Clear();
			foreach (global::IOEntity.ContainerInputOutput containerInputOutput in this.splitInputs)
			{
				global::IIndustrialStorage storage = containerInputOutput.Storage;
				global::ItemContainer container = storage.Container;
				if (container != null && !container.IsEmpty())
				{
					Vector2i vector2i = storage.OutputSlotRange(containerInputOutput.SlotIndex);
					foreach (global::Item item in container.itemList)
					{
						if (!global::IndustrialConveyor.filterPassList.ContainsKey(item))
						{
							bool flag4 = item.position >= vector2i.x && item.position <= vector2i.y;
							ValueTuple<global::IndustrialConveyor.ItemFilter, int> value = default(ValueTuple<global::IndustrialConveyor.ItemFilter, int>);
							if (this.filterItems.Count > 0 && flag4)
							{
								if (this.mode == global::IndustrialConveyor.ConveyorMode.Any || this.mode == global::IndustrialConveyor.ConveyorMode.And)
								{
									flag4 = this.FilterHasItem(item, out value);
								}
								if (this.mode == global::IndustrialConveyor.ConveyorMode.Not)
								{
									flag4 = !this.FilterHasItem(item, out value);
								}
							}
							if (flag4)
							{
								global::IndustrialConveyor.filterPassList.Add(item, value);
								global::IndustrialConveyor.item2ContainerLookup.Add(item, containerInputOutput);
							}
						}
					}
				}
			}
			if (global::IndustrialConveyor.filterPassList.Count == 0)
			{
				using (TimeWarning.New("EarlyAbortPreFilter", 0))
				{
					return;
				}
			}
			int num = 0;
			int count = this.splitOutputs.Count;
			bool flag5 = false;
			foreach (global::IOEntity.ContainerInputOutput containerInputOutput2 in this.splitOutputs)
			{
				using (TimeWarning.New("RunOutput", 0))
				{
					this.workerOutput = containerInputOutput2.Storage;
					if (this.workerOutput != null && this.workerOutput.Container != null)
					{
						if (this.multiFrameTransferInProcess && this.multiFrameOutputIndex > num)
						{
							num++;
						}
						else
						{
							int num2 = 0;
							this.LoadContainerIntoItemList(global::IndustrialConveyor.outputItemSortedList, containerInputOutput2.Storage.Container);
							foreach (KeyValuePair<global::Item, ValueTuple<global::IndustrialConveyor.ItemFilter, int>> keyValuePair in global::IndustrialConveyor.filterPassList)
							{
								using (TimeWarning.New("AttemptMoveFilteredItem", 0))
								{
									int num3 = 0;
									num2++;
									if (!this.multiFrameTransferInProcess || num2 >= this.multiFrameInputIndex)
									{
										if (this.multiFrameTransferInProcess)
										{
											this.multiFrameTransferInProcess = false;
										}
										if (keyValuePair.Key.parent != containerInputOutput2.Storage.Container)
										{
											global::ItemContainer container2 = containerInputOutput2.Storage.Container;
											global::ItemContainer container3 = global::IndustrialConveyor.item2ContainerLookup[keyValuePair.Key].Storage.Container;
											global::IOEntity.ContainerInputOutput containerInputOutput3 = global::IndustrialConveyor.item2ContainerLookup[keyValuePair.Key];
											ValueTuple<global::IndustrialConveyor.ItemFilter, int> value2 = keyValuePair.Value;
											global::IndustrialConveyor.notifyContainerMoveEnd.TryAdd(containerInputOutput3);
											containerInputOutput3.Storage.OnStorageItemTransferBegin();
											Vector2i vector2i2 = containerInputOutput3.Storage.OutputSlotRange(containerInputOutput3.SlotIndex);
											bool flag6 = !container2.IsFull(false);
											using (TimeWarning.New("OutSlot", 0))
											{
												Vector2i vector2i3 = containerInputOutput2.Storage.InputSlotRange(containerInputOutput2.SlotIndex);
												global::Item key = keyValuePair.Key;
												if (key.parent == containerInputOutput3.Storage.Container)
												{
													if (key != null)
													{
														bool flag7 = true;
														if (flag7 && key.info.stackable == 1 && !flag6)
														{
															flag7 = false;
														}
														if (flag7 && key.info.stackable > 1 && !flag6 && !container2.HasAnyWithSpace(key.info))
														{
															flag7 = false;
														}
														if (!flag7)
														{
															continue;
														}
														bool flag8 = this.mode == global::IndustrialConveyor.ConveyorMode.And || this.mode == global::IndustrialConveyor.ConveyorMode.Any;
														using (TimeWarning.New("MinMaxCheck_CountInOutput", 0))
														{
															if (flag8 && value2.Item1.TargetItem != null && value2.Item1.MaxAmountInOutput > 0 && containerInputOutput2.Storage.Container.GetTotalItemAmount(key, vector2i3.x, vector2i3.y) >= value2.Item1.MaxAmountInOutput)
															{
																flag2 = true;
																continue;
															}
														}
														int num4 = (int)((float)Mathf.Min(this.MaxStackSizePerMove, key.info.stackable) / (float)count);
														using (TimeWarning.New("MinMax_Amounts", 0))
														{
															if (flag8 && value2.Item1.MinAmountInInput > 0)
															{
																if (value2.Item1.TargetItem != null && global::IndustrialConveyor.<RunConveyor>g__FilterMatchItem|53_1(value2.Item1, key))
																{
																	int totalItemAmount = container3.GetTotalItemAmount(key, vector2i2.x, vector2i2.y);
																	num4 = Mathf.Min(num4, totalItemAmount - value2.Item1.MinAmountInInput);
																}
																else if (value2.Item1.TargetCategory != null)
																{
																	num4 = Mathf.Min(num4, container3.GetTotalCategoryAmount(value2.Item1.TargetCategory.Value, vector2i3.x, vector2i3.y) - value2.Item1.MinAmountInInput);
																}
																if (num4 == 0)
																{
																	continue;
																}
															}
															if (key.amount == 1 || (num4 <= 0 && key.amount > 0))
															{
																num4 = 1;
															}
															if (flag8 && value2.Item1.BufferAmount > 0)
															{
																num4 = Mathf.Min(num4, this.GetBufferRemainingForFilter(value2.Item1));
															}
															if (flag8 && value2.Item1.MaxAmountInOutput > 0)
															{
																if (value2.Item1.TargetItem != null && global::IndustrialConveyor.<RunConveyor>g__FilterMatchItem|53_1(value2.Item1, key))
																{
																	num4 = Mathf.Min(num4, value2.Item1.MaxAmountInOutput - container2.GetTotalItemAmount(key, vector2i3.x, vector2i3.y));
																}
																else if (value2.Item1.TargetCategory != null)
																{
																	num4 = Mathf.Min(num4, value2.Item1.MaxAmountInOutput - container2.GetTotalCategoryAmount(value2.Item1.TargetCategory.Value, vector2i3.x, vector2i3.y));
																}
																if ((float)num4 <= 0f)
																{
																	flag2 = true;
																}
															}
														}
														float num5 = (float)Mathf.Min(key.amount, num4);
														if (num5 > 0f && num5 < 1f)
														{
															num5 = 1f;
														}
														num4 = (int)num5;
														if (num4 <= 0)
														{
															continue;
														}
														int num6;
														if (!container2.QuickIndustrialPreCheck(key, vector2i3, 0, out num6))
														{
															continue;
														}
														using (TimeWarning.New("OnStorageItemTransferBegin", 0))
														{
															containerInputOutput2.Storage.OnStorageItemTransferBegin();
														}
														using (TimeWarning.New("NotifyContainerMoveEnd", 0))
														{
															global::IndustrialConveyor.notifyContainerMoveEnd.TryAdd(containerInputOutput2);
														}
														bool flag9 = false;
														int amount = key.amount;
														global::Item item2 = (num6 == -1) ? null : global::IndustrialConveyor.outputItemSortedList[num6];
														if (ConVar.Server.industrialAllowQuickMove && num6 >= 0 && item2 != null && !item2.IsRemoved() && item2.info.itemid == key.info.itemid && item2 != key && key.CanStack(item2))
														{
															int num7 = Mathf.Min(num4, item2.info.stackable - item2.amount);
															item2.amount += num7;
															key.UseItem(num7);
															amount = num7;
															item2.MarkDirty();
															flag9 = true;
															if (key.amount <= 0)
															{
																flag3 = true;
															}
														}
														global::Item item3 = null;
														if (!flag9 && key.amount > num4)
														{
															item3 = key.SplitItem(num4);
															amount = item3.amount;
														}
														using (TimeWarning.New("AttemptMove", 0))
														{
															if (!flag9)
															{
																for (int j = vector2i3.x; j <= vector2i3.y; j++)
																{
																	global::Item item4 = (j == -1) ? null : global::IndustrialConveyor.outputItemSortedList[j];
																	if (item4 == null || (item4.info.itemid == key.info.itemid && item4.condition == key.condition && item4.amount < item4.info.stackable))
																	{
																		using (TimeWarning.New("MoveToContainer", 0))
																		{
																			if ((item3 ?? key).MoveToContainer(container2, j, true, false, null, false))
																			{
																				flag9 = true;
																				flag6 = !container2.IsFull(false);
																				break;
																			}
																			flag6 = !container2.IsFull(false);
																		}
																	}
																}
															}
														}
														this.DeductBufferRemaining(value2.Item1, amount);
														using (TimeWarning.New("ItemCleanup", 0))
														{
															if (!flag9 && item3 != null)
															{
																key.amount += item3.amount;
																key.MarkDirty();
																item3.Remove(0f);
																item3 = null;
															}
														}
														using (TimeWarning.New("UpdateTransfers", 0))
														{
															if (flag9)
															{
																num3++;
																using (TimeWarning.New("AddTransfer", 0))
																{
																	if (item3 != null)
																	{
																		global::IndustrialConveyor.<RunConveyor>g__AddTransfer|53_2(item3.info.itemid, amount, containerInputOutput3.Storage.IndustrialEntity, containerInputOutput2.Storage.IndustrialEntity, ref CS$<>8__locals2);
																	}
																	else
																	{
																		global::IndustrialConveyor.<RunConveyor>g__AddTransfer|53_2(key.info.itemid, amount, containerInputOutput3.Storage.IndustrialEntity, containerInputOutput2.Storage.IndustrialEntity, ref CS$<>8__locals2);
																	}
																}
																using (TimeWarning.New("UpdateHashes", 0))
																{
																	this.LoadContainerIntoItemList(global::IndustrialConveyor.inputItemSortedList, container3);
																	this.LoadContainerIntoItemList(global::IndustrialConveyor.outputItemSortedList, container2);
																	goto IL_C52;
																}
															}
															if (!list2.Contains(num))
															{
																list2.Add(num);
															}
														}
														IL_C52:
														if (this.strictMode && this.transferStopWatch.Elapsed.TotalMilliseconds >= (double)(ConVar.Server.industrialFrameBudgetMs * 3f) && !this.isFirstTransfer)
														{
															flag5 = true;
															this.multiFrameTransferInProcess = true;
															this.multiFrameOutputIndex = num;
															this.multiFrameInputIndex = num2;
															break;
														}
														if (num3 >= ConVar.Server.maxItemStacksMovedPerTickIndustrial)
														{
															break;
														}
													}
													if (flag5)
													{
														break;
													}
												}
											}
										}
									}
								}
							}
							if (flag5)
							{
								break;
							}
							if (this.strictMode && !flag5 && this.transferStopWatch.Elapsed.TotalMilliseconds >= (double)(ConVar.Server.industrialFrameBudgetMs * 3f) && !this.isFirstTransfer)
							{
								this.multiFrameTransferInProcess = true;
								this.multiFrameOutputIndex = num;
								this.multiFrameInputIndex = 0;
								break;
							}
							num++;
						}
					}
				}
			}
			if ((CS$<>8__locals2.transfer.ItemTransfers.Count == 0 & CS$<>8__locals1.hasItems) && flag2)
			{
				CS$<>8__locals1.hasItems = false;
			}
			if (this.lastFilterState != null)
			{
				bool hasItems2 = CS$<>8__locals1.hasItems;
				bool? flag = this.lastFilterState;
				if (hasItems2 == flag.GetValueOrDefault() & flag != null)
				{
					goto IL_DC9;
				}
			}
			this.<RunConveyor>g__UpdateFilterPassthroughs|53_0(ref CS$<>8__locals1);
			IL_DC9:
			double totalMilliseconds = this.transferStopWatch.Elapsed.TotalMilliseconds;
			if (ConVar.Server.industrialTransferStrictTimeLimits && !this.strictMode)
			{
				if (totalMilliseconds >= (double)(ConVar.Server.industrialFrameBudgetMs * 3f))
				{
					using (TimeWarning.New("EnterStrictMode", 0))
					{
						this.strictMode = true;
						this.strictModeUntil = 120f;
						goto IL_E6C;
					}
				}
				using (TimeWarning.New("NoStrictModeNecessary", 0))
				{
					goto IL_E6C;
				}
			}
			if (this.strictMode && this.strictModeUntil < 0f)
			{
				this.strictMode = false;
			}
			IL_E6C:
			Facepunch.Pool.FreeUnmanaged<int>(ref list2);
			if (flag3)
			{
				global::ItemManager.DoRemoves(false);
			}
			if (CS$<>8__locals2.transfer.ItemTransfers.Count > 0)
			{
				List<Connection> list3 = Facepunch.Pool.Get<List<Connection>>();
				global::BaseNetworkable.GetCloseConnections(base.transform.position, 30f, list3);
				base.ClientRPC(global::RpcTarget.Players("ReceiveItemTransferDetails", list3), CS$<>8__locals2.transfer);
				Facepunch.Pool.FreeUnmanaged<Connection>(ref list3);
			}
			this.isFirstTransfer = false;
		}
		finally
		{
			if (CS$<>8__locals2.transfer != null)
			{
				((IDisposable)CS$<>8__locals2.transfer).Dispose();
			}
		}
		if (this.multiFrameTransferInProcess && this.multiFrameOutputIndex == this.splitOutputs.Count)
		{
			this.multiFrameTransferInProcess = false;
		}
		foreach (global::IOEntity.ContainerInputOutput containerInputOutput4 in global::IndustrialConveyor.notifyContainerMoveEnd)
		{
			containerInputOutput4.Storage.OnStorageItemTransferEnd();
		}
	}

	// Token: 0x06002348 RID: 9032 RVA: 0x000DB788 File Offset: 0x000D9988
	protected override void OnIndustrialNetworkChanged()
	{
		base.OnIndustrialNetworkChanged();
		this.refreshInputOutputs = true;
	}

	// Token: 0x06002349 RID: 9033 RVA: 0x000DB798 File Offset: 0x000D9998
	public override void PostServerLoad()
	{
		base.PostServerLoad();
		this.refreshInputOutputs = true;
		this.filtersNeedParsing = true;
	}

	// Token: 0x0600234A RID: 9034 RVA: 0x000DB7B0 File Offset: 0x000D99B0
	private bool CheckIfAnyInputPassesFilters(List<global::IOEntity.ContainerInputOutput> inputs)
	{
		if (this.filterItems.Count == 0)
		{
			using (List<global::IOEntity.ContainerInputOutput>.Enumerator enumerator = inputs.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					global::IOEntity.ContainerInputOutput containerInputOutput = enumerator.Current;
					global::IndustrialConveyor.ItemFilter itemFilter;
					if (this.GetItemToMove(containerInputOutput.Storage, out itemFilter, containerInputOutput.SlotIndex, null) != null)
					{
						return true;
					}
				}
				return false;
			}
		}
		int num = 0;
		int num2 = 0;
		if (this.mode == global::IndustrialConveyor.ConveyorMode.And)
		{
			num2 = this.activeBuffers.Count;
		}
		for (int i = 0; i < this.filterItems.Count; i++)
		{
			global::IndustrialConveyor.ItemFilter itemFilter2 = this.filterItems[i];
			int num3 = 0;
			int num4 = 0;
			foreach (global::IOEntity.ContainerInputOutput containerInputOutput2 in inputs)
			{
				if (containerInputOutput2.Storage.Container != null)
				{
					Vector2i vector2i = containerInputOutput2.Storage.OutputSlotRange(containerInputOutput2.SlotIndex);
					foreach (global::Item item in containerInputOutput2.Storage.Container.itemList)
					{
						if (item != null && item.position >= vector2i.x && item.position <= vector2i.y)
						{
							bool flag = this.FilterMatches(itemFilter2, item);
							if (this.mode == global::IndustrialConveyor.ConveyorMode.Not)
							{
								flag = !flag;
							}
							if (flag)
							{
								if (itemFilter2.BufferAmount > 0)
								{
									num3 += item.amount;
									if (this.GetBufferRemainingForFilter(itemFilter2) > 0)
									{
										num++;
										break;
									}
									if (num3 >= itemFilter2.BufferAmount + itemFilter2.MinAmountInInput)
									{
										if (this.mode != global::IndustrialConveyor.ConveyorMode.And)
										{
											this.activeBuffers.Add(new global::IndustrialConveyor.ActiveBufferTransfer
											{
												ForFilter = itemFilter2,
												Remaining = itemFilter2.BufferAmount
											});
											this.filterItems[i] = itemFilter2;
										}
										num++;
										break;
									}
								}
								if (itemFilter2.MinAmountInInput > 0)
								{
									num4 += item.amount;
									if (num4 > itemFilter2.MinAmountInInput + itemFilter2.BufferAmount)
									{
										num++;
										break;
									}
								}
								if (itemFilter2.BufferAmount == 0 && itemFilter2.MinAmountInInput == 0)
								{
									num++;
									break;
								}
							}
						}
					}
					if ((this.mode == global::IndustrialConveyor.ConveyorMode.Any || this.mode == global::IndustrialConveyor.ConveyorMode.Not) && num > 0)
					{
						return true;
					}
					if (itemFilter2.MinAmountInInput > 0)
					{
						num4 = 0;
					}
				}
			}
			if (this.GetBufferRemainingForFilter(itemFilter2) > 0 && num3 == 0)
			{
				this.ClearBufferForFilter(itemFilter2);
				this.filterItems[i] = itemFilter2;
			}
		}
		if (this.mode == global::IndustrialConveyor.ConveyorMode.And && num > 0 && (num == this.filterItems.Count || num == num2))
		{
			if (num2 == 0)
			{
				for (int j = 0; j < this.filterItems.Count; j++)
				{
					this.activeBuffers.Add(new global::IndustrialConveyor.ActiveBufferTransfer
					{
						ForFilter = this.filterItems[j],
						Remaining = this.filterItems[j].BufferAmount
					});
				}
			}
			return true;
		}
		return false;
	}

	// Token: 0x0600234B RID: 9035 RVA: 0x000DBB4C File Offset: 0x000D9D4C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		if (this.filterItems.Count == 0)
		{
			return;
		}
		info.msg.industrialConveyor = Facepunch.Pool.Get<ProtoBuf.IndustrialConveyor>();
		info.msg.industrialConveyor.filters = Facepunch.Pool.Get<List<ProtoBuf.IndustrialConveyor.ItemFilter>>();
		info.msg.industrialConveyor.conveyorMode = (int)this.mode;
		foreach (global::IndustrialConveyor.ItemFilter itemFilter in this.filterItems)
		{
			ProtoBuf.IndustrialConveyor.ItemFilter itemFilter2 = Facepunch.Pool.Get<ProtoBuf.IndustrialConveyor.ItemFilter>();
			itemFilter.CopyTo(itemFilter2);
			info.msg.industrialConveyor.filters.Add(itemFilter2);
		}
	}

	// Token: 0x0600234C RID: 9036 RVA: 0x000DBC0C File Offset: 0x000D9E0C
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server]
	[global::BaseEntity.RPC_Server.MaxDistance(3f)]
	private void RPC_ChangeFilters(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == null || !msg.player.CanBuild())
		{
			return;
		}
		this.mode = (global::IndustrialConveyor.ConveyorMode)msg.read.Int32();
		this.filterItems.Clear();
		using (ProtoBuf.IndustrialConveyor.ItemFilterList itemFilterList = msg.read.Proto<ProtoBuf.IndustrialConveyor.ItemFilterList>(null))
		{
			if (itemFilterList.filters != null)
			{
				if (Interface.CallHook("OnConveyorFiltersChange", this, msg.player, itemFilterList) != null)
				{
					return;
				}
				int num = Mathf.Min(itemFilterList.filters.Count, 60);
				int num2 = 0;
				while (num2 < num && this.filterItems.Count < 30)
				{
					global::IndustrialConveyor.ItemFilter itemFilter = new global::IndustrialConveyor.ItemFilter(itemFilterList.filters[num2]);
					if (itemFilter.TargetItem != null || itemFilter.TargetCategory != null)
					{
						this.filterItems.Add(itemFilter);
					}
					num2++;
				}
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
				this.filtersNeedParsing = true;
			}
		}
	}

	// Token: 0x0600234D RID: 9037 RVA: 0x000DBD14 File Offset: 0x000D9F14
	public void SetFilters(List<global::IndustrialConveyor.ItemFilter> newFilter)
	{
		this.filterItems.Clear();
		this.filterItems.AddRange(newFilter);
		base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
	}

	// Token: 0x0600234E RID: 9038 RVA: 0x000DBD34 File Offset: 0x000D9F34
	[global::BaseEntity.RPC_Server.CallsPerSecond(2UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void SvSwitch(global::BaseEntity.RPCMessage msg)
	{
		if (Interface.CallHook("OnSwitchToggle", this, msg.player) != null)
		{
			return;
		}
		this.SetSwitch(!base.IsOn());
		Interface.CallHook("OnSwitchToggled", this, msg.player);
	}

	// Token: 0x0600234F RID: 9039 RVA: 0x000DBD6C File Offset: 0x000D9F6C
	public virtual void SetSwitch(bool wantsOn)
	{
		if (wantsOn == base.IsOn())
		{
			return;
		}
		base.SetFlag(global::BaseEntity.Flags.On, wantsOn, false, true);
		base.SetFlag(global::BaseEntity.Flags.Busy, true, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
		base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
		if (!wantsOn)
		{
			this.lastFilterState = null;
		}
		this.ensureOutputsUpdated = true;
		base.Invoke(new Action(this.Unbusy), 0.5f);
		this.activeBuffers.Clear();
		base.SendNetworkUpdateImmediate();
		this.MarkDirty();
	}

	// Token: 0x06002350 RID: 9040 RVA: 0x000DBDFC File Offset: 0x000D9FFC
	public void Unbusy()
	{
		base.SetFlag(global::BaseEntity.Flags.Busy, false, false, true);
	}

	// Token: 0x06002351 RID: 9041 RVA: 0x000DBE0C File Offset: 0x000DA00C
	public override void UpdateHasPower(int inputAmount, int inputSlot)
	{
	}

	// Token: 0x06002352 RID: 9042 RVA: 0x000DBE10 File Offset: 0x000DA010
	public override void IOStateChanged(int inputAmount, int inputSlot)
	{
		base.IOStateChanged(inputAmount, inputSlot);
		if (inputSlot == 1)
		{
			bool flag = inputAmount >= this.ConsumptionAmount() && inputAmount > 0;
			if (this.IsPowered() && base.IsOn() && !flag)
			{
				this.wasOnWhenPowerLost = true;
			}
			base.SetFlag(global::BaseEntity.Flags.Reserved8, flag, false, true);
			if (!flag)
			{
				base.SetFlag(global::BaseEntity.Flags.Reserved9, false, false, true);
				base.SetFlag(global::BaseEntity.Flags.Reserved10, false, false, true);
			}
			this.currentEnergy = inputAmount;
			this.ensureOutputsUpdated = true;
			if (inputAmount <= 0 && base.IsOn())
			{
				this.SetSwitch(false);
			}
			if (inputAmount > 0 && this.wasOnWhenPowerLost && !base.IsOn())
			{
				this.SetSwitch(true);
				this.wasOnWhenPowerLost = false;
			}
			this.MarkDirty();
		}
		if (inputSlot == 2 && !base.IsOn() && inputAmount > 0 && this.IsPowered())
		{
			this.SetSwitch(true);
		}
		if (inputSlot == 3 && base.IsOn() && inputAmount > 0)
		{
			this.SetSwitch(false);
		}
	}

	// Token: 0x06002353 RID: 9043 RVA: 0x000DBF04 File Offset: 0x000DA104
	public override int GetPassthroughAmount(int outputSlot = 0)
	{
		int result = Mathf.Min(1, this.GetCurrentEnergy());
		if (outputSlot == 2)
		{
			if (!base.HasFlag(global::BaseEntity.Flags.Reserved10))
			{
				return 0;
			}
			return result;
		}
		else if (outputSlot == 3)
		{
			if (!base.HasFlag(global::BaseEntity.Flags.Reserved9))
			{
				return 0;
			}
			return result;
		}
		else
		{
			if (outputSlot == 1)
			{
				return this.GetCurrentEnergy();
			}
			return 0;
		}
	}

	// Token: 0x06002354 RID: 9044 RVA: 0x000DBF54 File Offset: 0x000DA154
	public override bool ShouldDrainBattery(global::IOEntity battery)
	{
		return base.IsOn();
	}

	// Token: 0x06002355 RID: 9045 RVA: 0x000DBF5C File Offset: 0x000DA15C
	public override bool WantsPower(int inputIndex)
	{
		return inputIndex == 1;
	}

	// Token: 0x06002356 RID: 9046 RVA: 0x000DBF64 File Offset: 0x000DA164
	[global::BaseEntity.RPC_Server.CallsPerSecond(1UL)]
	[global::BaseEntity.RPC_Server.IsVisible(3f)]
	[global::BaseEntity.RPC_Server]
	private void Server_RequestUpToDateFilters(global::BaseEntity.RPCMessage msg)
	{
		if (!base.IsOn())
		{
			return;
		}
		using (ProtoBuf.IndustrialConveyor.ItemFilterList itemFilterList = Facepunch.Pool.Get<ProtoBuf.IndustrialConveyor.ItemFilterList>())
		{
			itemFilterList.filters = Facepunch.Pool.Get<List<ProtoBuf.IndustrialConveyor.ItemFilter>>();
			foreach (global::IndustrialConveyor.ItemFilter f in this.filterItems)
			{
				ProtoBuf.IndustrialConveyor.ItemFilter itemFilter = Facepunch.Pool.Get<ProtoBuf.IndustrialConveyor.ItemFilter>();
				f.CopyTo(itemFilter);
				itemFilter.bufferTransferRemaining = this.GetBufferRemainingForFilter(f);
				itemFilterList.filters.Add(itemFilter);
			}
			base.ClientRPC(global::RpcTarget.Player("Client_ReceiveBufferInfo", msg.player), itemFilterList);
		}
	}

	// Token: 0x06002357 RID: 9047 RVA: 0x000DC020 File Offset: 0x000DA220
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		this.filterItems.Clear();
		ProtoBuf.IndustrialConveyor industrialConveyor = info.msg.industrialConveyor;
		if (((industrialConveyor != null) ? industrialConveyor.filters : null) != null)
		{
			this.mode = (global::IndustrialConveyor.ConveyorMode)info.msg.industrialConveyor.conveyorMode;
			foreach (ProtoBuf.IndustrialConveyor.ItemFilter from in info.msg.industrialConveyor.filters)
			{
				global::IndustrialConveyor.ItemFilter itemFilter = new global::IndustrialConveyor.ItemFilter(from);
				if (itemFilter.TargetItem != null || itemFilter.TargetCategory != null)
				{
					this.filterItems.Add(itemFilter);
				}
			}
		}
	}

	// Token: 0x0600235A RID: 9050 RVA: 0x000DC1C4 File Offset: 0x000DA3C4
	[CompilerGenerated]
	internal static bool <RunConveyor>g__FilterMatchItem|53_1(global::IndustrialConveyor.ItemFilter filter, global::Item item)
	{
		return filter.TargetItem != null && (filter.TargetItem == item.info || (item.IsBlueprint() == filter.IsBlueprint && filter.TargetItem == item.blueprintTargetDef));
	}

	// Token: 0x0600235B RID: 9051 RVA: 0x000DC218 File Offset: 0x000DA418
	[CompilerGenerated]
	internal static void <RunConveyor>g__AddTransfer|53_2(int itemId, int amount, global::BaseEntity fromEntity, global::BaseEntity toEntity, ref global::IndustrialConveyor.<>c__DisplayClass53_1 A_4)
	{
		if (A_4.transfer == null || A_4.transfer.ItemTransfers == null)
		{
			return;
		}
		if (fromEntity != null && !A_4.transfer.inputEntities.Contains(fromEntity.net.ID))
		{
			A_4.transfer.inputEntities.Add(fromEntity.net.ID);
		}
		if (toEntity != null && !A_4.transfer.outputEntities.Contains(toEntity.net.ID))
		{
			A_4.transfer.outputEntities.Add(toEntity.net.ID);
		}
		for (int i = 0; i < A_4.transfer.ItemTransfers.Count; i++)
		{
			IndustrialConveyorTransfer.ItemTransfer itemTransfer = A_4.transfer.ItemTransfers[i];
			if (itemTransfer.itemId == itemId)
			{
				itemTransfer.amount += amount;
				A_4.transfer.ItemTransfers[i] = itemTransfer;
				return;
			}
		}
		IndustrialConveyorTransfer.ItemTransfer item = new IndustrialConveyorTransfer.ItemTransfer
		{
			itemId = itemId,
			amount = amount
		};
		A_4.transfer.ItemTransfers.Add(item);
	}

	// Token: 0x0600235C RID: 9052 RVA: 0x000DC348 File Offset: 0x000DA548
	[CompilerGenerated]
	private void <RunConveyor>g__UpdateFilterPassthroughs|53_0(ref global::IndustrialConveyor.<>c__DisplayClass53_0 A_1)
	{
		this.lastFilterState = new bool?(A_1.hasItems);
		base.SetFlag(global::BaseEntity.Flags.Reserved9, A_1.hasItems, false, false);
		base.SetFlag(global::BaseEntity.Flags.Reserved10, !A_1.hasItems, false, true);
		this.ensureOutputsUpdated = true;
		this.MarkDirty();
	}

	// Token: 0x040011FC RID: 4604
	public int MaxStackSizePerMove = 128;

	// Token: 0x040011FD RID: 4605
	public global::GameObjectRef FilterDialog;

	// Token: 0x040011FE RID: 4606
	private const float ScreenUpdateRange = 30f;

	// Token: 0x040011FF RID: 4607
	public const global::BaseEntity.Flags FilterPassFlag = global::BaseEntity.Flags.Reserved9;

	// Token: 0x04001200 RID: 4608
	public const global::BaseEntity.Flags FilterFailFlag = global::BaseEntity.Flags.Reserved10;

	// Token: 0x04001201 RID: 4609
	public const int MaxContainerDepth = 32;

	// Token: 0x04001202 RID: 4610
	public global::SoundDefinition transferItemSoundDef;

	// Token: 0x04001203 RID: 4611
	public global::SoundDefinition transferItemStartSoundDef;

	// Token: 0x04001204 RID: 4612
	public List<global::IndustrialConveyor.ItemFilter> filterItems = new List<global::IndustrialConveyor.ItemFilter>();

	// Token: 0x04001205 RID: 4613
	public global::IndustrialConveyor.ConveyorMode mode;

	// Token: 0x04001206 RID: 4614
	public const int MAX_FILTER_SIZE = 30;

	// Token: 0x04001207 RID: 4615
	public SpriteRenderer IconTransferSprite;

	// Token: 0x04001208 RID: 4616
	private bool refreshInputOutputs;

	// Token: 0x04001209 RID: 4617
	private global::IIndustrialStorage workerOutput;

	// Token: 0x0400120A RID: 4618
	private Func<global::IIndustrialStorage, int, bool> filterFunc;

	// Token: 0x0400120B RID: 4619
	private List<global::IOEntity.ContainerInputOutput> splitOutputs = new List<global::IOEntity.ContainerInputOutput>();

	// Token: 0x0400120C RID: 4620
	private List<global::IOEntity.ContainerInputOutput> splitInputs = new List<global::IOEntity.ContainerInputOutput>();

	// Token: 0x0400120D RID: 4621
	private bool? lastFilterState;

	// Token: 0x0400120E RID: 4622
	private Stopwatch transferStopWatch = new Stopwatch();

	// Token: 0x0400120F RID: 4623
	private bool multiFrameTransferInProcess;

	// Token: 0x04001210 RID: 4624
	private int multiFrameOutputIndex;

	// Token: 0x04001211 RID: 4625
	private int multiFrameInputIndex;

	// Token: 0x04001212 RID: 4626
	private bool isFirstTransfer = true;

	// Token: 0x04001214 RID: 4628
	private TimeUntil strictModeUntil;

	// Token: 0x04001215 RID: 4629
	private static List<global::Item> inputItemSortedList = new List<global::Item>(64);

	// Token: 0x04001216 RID: 4630
	private static List<global::Item> outputItemSortedList = new List<global::Item>(64);

	// Token: 0x04001217 RID: 4631
	private static ListHashSet<global::IOEntity.ContainerInputOutput> notifyContainerMoveEnd = new ListHashSet<global::IOEntity.ContainerInputOutput>(64);

	// Token: 0x04001218 RID: 4632
	[TupleElementNames(new string[]
	{
		"filter",
		"index"
	})]
	private static Dictionary<global::Item, ValueTuple<global::IndustrialConveyor.ItemFilter, int>> filterPassList = new Dictionary<global::Item, ValueTuple<global::IndustrialConveyor.ItemFilter, int>>(256);

	// Token: 0x04001219 RID: 4633
	private static Dictionary<global::Item, global::IOEntity.ContainerInputOutput> item2ContainerLookup = new Dictionary<global::Item, global::IOEntity.ContainerInputOutput>(256);

	// Token: 0x0400121A RID: 4634
	private bool filtersNeedParsing = true;

	// Token: 0x0400121B RID: 4635
	[TupleElementNames(new string[]
	{
		"filter",
		"index"
	})]
	private Dictionary<global::ItemDefinition, ValueTuple<global::IndustrialConveyor.ItemFilter, int>> quickItemFilterLookup = new Dictionary<global::ItemDefinition, ValueTuple<global::IndustrialConveyor.ItemFilter, int>>(32);

	// Token: 0x0400121C RID: 4636
	[TupleElementNames(new string[]
	{
		"filter",
		"index"
	})]
	private Dictionary<global::ItemCategory, ValueTuple<global::IndustrialConveyor.ItemFilter, int>> quickItemCategoryLookup = new Dictionary<global::ItemCategory, ValueTuple<global::IndustrialConveyor.ItemFilter, int>>(32);

	// Token: 0x0400121D RID: 4637
	[TupleElementNames(new string[]
	{
		"filter",
		"index"
	})]
	private Dictionary<global::ItemDefinition, ValueTuple<global::IndustrialConveyor.ItemFilter, int>> quickItemBlueprintLookup = new Dictionary<global::ItemDefinition, ValueTuple<global::IndustrialConveyor.ItemFilter, int>>(32);

	// Token: 0x0400121E RID: 4638
	private List<global::IndustrialConveyor.ActiveBufferTransfer> activeBuffers = new List<global::IndustrialConveyor.ActiveBufferTransfer>();

	// Token: 0x0400121F RID: 4639
	private bool wasOnWhenPowerLost;

	// Token: 0x02000206 RID: 518
	public enum ConveyorMode
	{
		// Token: 0x04001221 RID: 4641
		Any,
		// Token: 0x04001222 RID: 4642
		And,
		// Token: 0x04001223 RID: 4643
		Not
	}

	// Token: 0x02000207 RID: 519
	public struct ActiveBufferTransfer
	{
		// Token: 0x04001224 RID: 4644
		public global::IndustrialConveyor.ItemFilter ForFilter;

		// Token: 0x04001225 RID: 4645
		public int Remaining;
	}

	// Token: 0x02000208 RID: 520
	[JsonModel]
	public struct ItemFilter : IEquatable<global::IndustrialConveyor.ItemFilter>
	{
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600235D RID: 9053 RVA: 0x000DC39C File Offset: 0x000DA59C
		// (set) Token: 0x0600235E RID: 9054 RVA: 0x000DC3C0 File Offset: 0x000DA5C0
		public string TargetItemName
		{
			get
			{
				if (!(this.TargetItem != null))
				{
					return string.Empty;
				}
				return this.TargetItem.shortname;
			}
			set
			{
				this.TargetItem = global::ItemManager.FindItemDefinition(value);
			}
		}

		// Token: 0x0600235F RID: 9055 RVA: 0x000DC3D0 File Offset: 0x000DA5D0
		public void CopyTo(ProtoBuf.IndustrialConveyor.ItemFilter target)
		{
			if (this.TargetItem != null)
			{
				target.itemDef = this.TargetItem.itemid;
			}
			target.maxAmountInDestination = this.MaxAmountInOutput;
			if (this.TargetCategory != null)
			{
				target.itemCategory = (int)this.TargetCategory.Value;
			}
			else
			{
				target.itemCategory = -1;
			}
			target.isBlueprint = (this.IsBlueprint ? 1 : 0);
			target.bufferAmount = this.BufferAmount;
			target.retainMinimum = this.MinAmountInInput;
		}

		// Token: 0x06002360 RID: 9056 RVA: 0x000DC45C File Offset: 0x000DA65C
		public ItemFilter(ProtoBuf.IndustrialConveyor.ItemFilter from)
		{
			this = new global::IndustrialConveyor.ItemFilter
			{
				TargetItem = global::ItemManager.FindItemDefinition(from.itemDef),
				MaxAmountInOutput = from.maxAmountInDestination
			};
			if (from.itemCategory >= 0)
			{
				this.TargetCategory = new global::ItemCategory?((global::ItemCategory)from.itemCategory);
			}
			else
			{
				this.TargetCategory = null;
			}
			this.IsBlueprint = (from.isBlueprint == 1);
			this.BufferAmount = from.bufferAmount;
			this.MinAmountInInput = from.retainMinimum;
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000DC4E8 File Offset: 0x000DA6E8
		public bool Equals(global::IndustrialConveyor.ItemFilter other)
		{
			if (object.Equals(this.TargetItem, other.TargetItem))
			{
				global::ItemCategory? targetCategory = this.TargetCategory;
				global::ItemCategory? targetCategory2 = other.TargetCategory;
				if ((targetCategory.GetValueOrDefault() == targetCategory2.GetValueOrDefault() & targetCategory != null == (targetCategory2 != null)) && this.MaxAmountInOutput == other.MaxAmountInOutput && this.BufferAmount == other.BufferAmount && this.MinAmountInInput == other.MinAmountInInput)
				{
					return this.IsBlueprint == other.IsBlueprint;
				}
			}
			return false;
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x000DC574 File Offset: 0x000DA774
		public override bool Equals(object obj)
		{
			if (obj is global::IndustrialConveyor.ItemFilter)
			{
				global::IndustrialConveyor.ItemFilter other = (global::IndustrialConveyor.ItemFilter)obj;
				return this.Equals(other);
			}
			return false;
		}

		// Token: 0x06002363 RID: 9059 RVA: 0x000DC59C File Offset: 0x000DA79C
		public override int GetHashCode()
		{
			return HashCode.Combine<global::ItemDefinition, global::ItemCategory?, int, int, int, bool>(this.TargetItem, this.TargetCategory, this.MaxAmountInOutput, this.BufferAmount, this.MinAmountInInput, this.IsBlueprint);
		}

		// Token: 0x04001226 RID: 4646
		[JsonIgnore]
		public global::ItemDefinition TargetItem;

		// Token: 0x04001227 RID: 4647
		public global::ItemCategory? TargetCategory;

		// Token: 0x04001228 RID: 4648
		public int MaxAmountInOutput;

		// Token: 0x04001229 RID: 4649
		public int BufferAmount;

		// Token: 0x0400122A RID: 4650
		public int MinAmountInInput;

		// Token: 0x0400122B RID: 4651
		public bool IsBlueprint;
	}
}
