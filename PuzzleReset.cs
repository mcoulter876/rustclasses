using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using ConVar;
using Facepunch;
using Facepunch.Rust;
using Rust;
using UnityEngine;

// Token: 0x02000A35 RID: 2613
public class PuzzleReset : FacepunchBehaviour
{
	// Token: 0x17000672 RID: 1650
	// (get) Token: 0x060052E8 RID: 21224 RVA: 0x001DA5F4 File Offset: 0x001D87F4
	private bool canUseRadiationReset
	{
		get
		{
			return this.radiationReset && ConVar.Server.monumentPuzzleResetRadiation;
		}
	}

	// Token: 0x17000673 RID: 1651
	// (get) Token: 0x060052E9 RID: 21225 RVA: 0x001DA608 File Offset: 0x001D8808
	// (set) Token: 0x060052EA RID: 21226 RVA: 0x001DA610 File Offset: 0x001D8810
	public float lastNormalizedRadiation { get; private set; }

	// Token: 0x060052EB RID: 21227 RVA: 0x001DA61C File Offset: 0x001D881C
	public float GetResetSpacing()
	{
		return this.timeBetweenResets * (this.scaleWithServerPopulation ? (1f - global::SpawnHandler.PlayerLerp(ConVar.Spawn.min_rate, ConVar.Spawn.max_rate)) : 1f);
	}

	// Token: 0x060052EC RID: 21228 RVA: 0x001DA64C File Offset: 0x001D884C
	private void OnEnable()
	{
		global::PuzzleReset.AllResets.Add(this);
	}

	// Token: 0x060052ED RID: 21229 RVA: 0x001DA65C File Offset: 0x001D885C
	private void OnDisable()
	{
		global::PuzzleReset.AllResets.Remove(this);
	}

	// Token: 0x060052EE RID: 21230 RVA: 0x001DA66C File Offset: 0x001D886C
	public void Start()
	{
		if (this.timeBetweenResets != float.PositiveInfinity)
		{
			this.ResetTimer();
		}
	}

	// Token: 0x060052EF RID: 21231 RVA: 0x001DA684 File Offset: 0x001D8884
	public void ResetTimer()
	{
		this.ResetTimeCounters();
		base.CancelInvoke(new Action(this.ResetTick));
		base.InvokeRandomized(new Action(this.ResetTick), UnityEngine.Random.Range(0f, 1f), this.resetTickTime, 0.5f);
	}

	// Token: 0x060052F0 RID: 21232 RVA: 0x001DA6D8 File Offset: 0x001D88D8
	private void ResetTimeCounters()
	{
		this.resetTimeElapsed = 0f;
		this.timePausedUnlooted = 0f;
		this.timeSpentBlocked = 0f;
		this.timeSpentEmptyWithRads = 0f;
		this.timeSpentBlockedWithRads = 0f;
		this.currentResetTotalTime = 0f;
		this.hasPlayerEnteredRange = false;
	}

	// Token: 0x060052F1 RID: 21233 RVA: 0x001DA730 File Offset: 0x001D8930
	public bool PassesResetCheck()
	{
		if (!this.playersBlockReset)
		{
			return true;
		}
		if (!this.CheckSleepingAIZForPlayers)
		{
			return !this.PlayersWithinDistance();
		}
		if (this.radiationReset && this.radiationZone != null && this.lastNormalizedRadiation > 0f)
		{
			return !this.radiationZone.HasPlayersInRange();
		}
		bool flag = this.AIZSleeping();
		if (!flag)
		{
			this.TryDDrawAIZone();
		}
		return flag;
	}

	// Token: 0x060052F2 RID: 21234 RVA: 0x001DA79C File Offset: 0x001D899C
	private void TryDDrawAIZone()
	{
		global::AIInformationZone aizone = this.GetAIZone();
		if (ConVar.Server.drawpuzzleresets && aizone != null)
		{
			if (aizone.wakeTriggers.Count == 0)
			{
				Debug.LogWarning("Trying to draw AIZone for PuzzleReset but it has no TriggerWakeAIZ!");
				return;
			}
			global::TriggerWakeAIZ triggerWakeAIZ = aizone.wakeTriggers[0];
			if (aizone.wakeTriggers.Count > 1)
			{
				Debug.LogWarning("Trying to draw AIZone for PuzzleReset but it has multiple TriggerWakeAIZs! Defaulting to first one found");
			}
			if (triggerWakeAIZ.entityContents == null)
			{
				Debug.LogWarning("Trying to draw AIZone for PuzzleReset but TriggerWakeAIZ has null entity contents");
				return;
			}
			foreach (global::BasePlayer basePlayer in triggerWakeAIZ.entityContents.OfType<global::BasePlayer>())
			{
				if (basePlayer.IsAdmin && aizone.areaBox.Contains(basePlayer.transform.position))
				{
					basePlayer.SendConsoleCommand(global::DDrawCommand.Box(aizone.areaBox.position, 10f, Color.green, aizone.areaBox.extents * 2f, aizone.areaBox.rotation, false, true), Array.Empty<object>());
					basePlayer.SendConsoleCommand(global::DDrawCommand.Box(aizone.areaBox.position, 10f, Color.yellow, global::PuzzleReset.ScaleSizeByConVar(aizone.areaBox.extents * 2f), aizone.areaBox.rotation, false, true), Array.Empty<object>());
				}
			}
		}
	}

	// Token: 0x060052F3 RID: 21235 RVA: 0x001DA918 File Offset: 0x001D8B18
	private void DDrawLootedStatus()
	{
		if (this.playerDetectionOrigin == null)
		{
			return;
		}
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (basePlayer.IsAdmin && this.IsPlayerInRange(basePlayer))
			{
				string text = string.Format("Looted: {0}", this.hasBeenLooted);
				if (this.hasBeenLooted)
				{
					text = text + "\nGroup: " + (this.lootedSpawnGroupName ?? "Unknown");
				}
				basePlayer.SendConsoleCommand(global::DDrawCommand.Text(this.playerDetectionOrigin.transform.position, 10f, Color.green, text, false, false), Array.Empty<object>());
			}
		}
	}

	// Token: 0x060052F4 RID: 21236 RVA: 0x001DA9EC File Offset: 0x001D8BEC
	public global::AIInformationZone GetAIZone()
	{
		if (this.zone != null)
		{
			if (!this.zone.PointInside(base.transform.position))
			{
				this.zone = global::AIInformationZone.GetForPoint(base.transform.position, true);
			}
		}
		else
		{
			this.zone = global::AIInformationZone.GetForPoint(base.transform.position, true);
		}
		return this.zone;
	}

	// Token: 0x060052F5 RID: 21237 RVA: 0x001DAA58 File Offset: 0x001D8C58
	public List<global::SpawnGroup> GetSpawnGroups()
	{
		if (this._cachedSpawnGroups != null)
		{
			return this._cachedSpawnGroups;
		}
		this._cachedSpawnGroups = new List<global::SpawnGroup>();
		global::Vis.Components<global::SpawnGroup>(base.transform.position, 1f, this._cachedSpawnGroups, 262144, QueryTriggerInteraction.Collide);
		return this._cachedSpawnGroups;
	}

	// Token: 0x060052F6 RID: 21238 RVA: 0x001DAAA8 File Offset: 0x001D8CA8
	private bool AIZSleeping()
	{
		global::AIInformationZone aizone = this.GetAIZone();
		return !(aizone == null) && aizone.Sleeping;
	}

	// Token: 0x060052F7 RID: 21239 RVA: 0x001DAAD0 File Offset: 0x001D8CD0
	private bool PlayersWithinDistance()
	{
		return global::PuzzleReset.AnyPlayersWithinDistance(this.playerDetectionOrigin, this.playerDetectionRadius, this.minimumHeightOffset, this.ignoreAboveGroundPlayers);
	}

	// Token: 0x060052F8 RID: 21240 RVA: 0x001DAAF0 File Offset: 0x001D8CF0
	public static bool AnyPlayersWithinDistance(Transform origin, float radius, float heightOffset, bool ignoreAboveGroundPlayers = false)
	{
		float num = origin.position.y - radius + heightOffset;
		foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
		{
			if (!basePlayer.IsSleeping() && basePlayer.IsAlive() && !basePlayer.isInvisible && basePlayer.transform.position.y >= num && Vector3.Distance(basePlayer.transform.position, origin.position) < radius && (!ignoreAboveGroundPlayers || basePlayer.IsUnderground(true)))
			{
				if (ConVar.Server.drawpuzzleresets && basePlayer.IsAdmin)
				{
					float duration = 10f;
					basePlayer.SendConsoleCommand(global::DDrawCommand.Sphere(origin.position, duration, Color.green, radius, false, true), Array.Empty<object>());
					basePlayer.SendConsoleCommand(global::DDrawCommand.Sphere(origin.position, duration, Color.yellow, global::PuzzleReset.ScaleRadiusByConVar(radius), false, true), Array.Empty<object>());
					if (heightOffset > 0f)
					{
						Vector3 a = origin.position + new Vector3(0f, -radius + heightOffset, 0f);
						basePlayer.SendConsoleCommand(global::DDrawCommand.Line(a + new Vector3(radius, 0f, 0f), a - new Vector3(radius, 0f, 0f), duration, Color.red, false, true), Array.Empty<object>());
						basePlayer.SendConsoleCommand(global::DDrawCommand.Line(a + new Vector3(0f, 0f, radius), a - new Vector3(0f, 0f, radius), duration, Color.red, false, true), Array.Empty<object>());
					}
				}
				return true;
			}
		}
		return false;
	}

	// Token: 0x060052F9 RID: 21241 RVA: 0x001DACE0 File Offset: 0x001D8EE0
	public void ResetTick()
	{
		float num = this.resetTickTime * ConVar.Debugging.puzzleResetTimeMultiplier;
		this.currentResetTotalTime += num;
		if (this.pauseUntilLooted && ConVar.Server.pauseunlootedpuzzles)
		{
			global::SpawnGroup spawnGroup;
			this.hasBeenLooted = this.HasPuzzleBeenPartialLooted(out spawnGroup);
			this.lootedSpawnGroupName = ((spawnGroup == null) ? null : spawnGroup.name);
			if (ConVar.Server.drawpuzzleresets)
			{
				this.DDrawLootedStatus();
			}
			if (!this.hasBeenLooted)
			{
				this.timePausedUnlooted += num;
				return;
			}
		}
		if (this.canUseRadiationReset)
		{
			bool flag = !this.PassesResetCheck();
			if (flag)
			{
				this.hasPlayerEnteredRange = true;
			}
			if (!this.hasPlayerEnteredRange)
			{
				num = 0f;
			}
			this.resetTimeElapsed += num;
			if (flag)
			{
				this.timeSpentBlocked += num;
				this.timeSpentBlockedWithRads += num;
				this.hasPlayerEnteredRange = true;
			}
			else if (this.lastNormalizedRadiation > 0f)
			{
				this.timeSpentEmptyWithRads += num;
			}
		}
		else if (this.PassesResetCheck())
		{
			this.resetTimeElapsed += num;
		}
		else
		{
			this.timeSpentBlocked += num;
		}
		float resetSpacing = this.GetResetSpacing();
		if (this.resetTimeElapsed > resetSpacing && (!this.canUseRadiationReset || this.timeSpentEmptyWithRads > ConVar.Server.monumentPuzzleResetRadiationPlayerEmptyTime))
		{
			this.DoReset();
			this.ResetTimeCounters();
		}
		float num2 = resetSpacing - this.resetTimeElapsed;
		if (this.canUseRadiationReset && (num2 < ConVar.Server.monumentPuzzleResetRadiationPreResetTime || ConVar.Server.monumentpuzzleresetradiationoverride))
		{
			this.SetRadiusRadiationAmount(ConVar.Server.monumentpuzzleresetradiationoverride ? 0.95f : (1f - Mathf.Clamp01(num2 / ConVar.Server.monumentPuzzleResetRadiationPreResetTime)));
			if (ConVar.Server.monumentPuzzleResetWarnings && this.radiationZone != null)
			{
				using (PooledList<global::BasePlayer> pooledList = Facepunch.Pool.Get<PooledList<global::BasePlayer>>())
				{
					this.<ResetTick>g__NotifyRadiationZone|53_0(this.radiationZone.InnerRadiation, pooledList);
					this.<ResetTick>g__NotifyRadiationZone|53_0(this.radiationZone.OuterRadiation, pooledList);
				}
			}
		}
	}

	// Token: 0x060052FA RID: 21242 RVA: 0x001DAEDC File Offset: 0x001D90DC
	private bool HasPuzzleBeenPartialLooted(out global::SpawnGroup lootedSpawnGroup)
	{
		lootedSpawnGroup = null;
		if (this.GetSpawnGroups().Count == 0)
		{
			return true;
		}
		foreach (global::SpawnGroup spawnGroup in this.GetSpawnGroups())
		{
			if (!(spawnGroup == null) && !spawnGroup.WantsTimedSpawn() && spawnGroup.resetBehavior != global::SpawnGroupResetBehavior.Exclude && (!spawnGroup.DoesGroupContainNPCs() || spawnGroup.resetBehavior == global::SpawnGroupResetBehavior.Include))
			{
				if (spawnGroup.ObjectsActive < Mathf.Min(spawnGroup.maxPopulation, spawnGroup.SpawnPointCount))
				{
					lootedSpawnGroup = spawnGroup;
					return true;
				}
				foreach (global::SpawnPointInstance spawnPointInstance in spawnGroup.SpawnInstances)
				{
					global::LootContainer lootContainer = spawnPointInstance.Entity as global::LootContainer;
					if (lootContainer != null && lootContainer.HasBeenLooted)
					{
						lootedSpawnGroup = spawnGroup;
						return true;
					}
				}
			}
		}
		return false;
	}

	// Token: 0x060052FB RID: 21243 RVA: 0x001DAFE8 File Offset: 0x001D91E8
	public void CleanupSleepers()
	{
		if (this.playerDetectionOrigin == null || global::BasePlayer.sleepingPlayerList == null)
		{
			return;
		}
		for (int i = global::BasePlayer.sleepingPlayerList.Count - 1; i >= 0; i--)
		{
			global::BasePlayer basePlayer = global::BasePlayer.sleepingPlayerList[i];
			if (!(basePlayer == null) && basePlayer.IsSleeping() && Vector3.Distance(basePlayer.transform.position, this.playerDetectionOrigin.position) <= this.playerDetectionRadius && (!this.ignoreAboveGroundPlayers || basePlayer.IsUnderground(true)))
			{
				basePlayer.Hurt(1000f, Rust.DamageType.Suicide, basePlayer, false);
			}
		}
	}

	// Token: 0x060052FC RID: 21244 RVA: 0x001DB084 File Offset: 0x001D9284
	public void DoReset()
	{
		this.SetRadiusRadiationAmount(0f);
		this.CleanupSleepers();
		global::IOEntity component = base.GetComponent<global::IOEntity>();
		if (component != null)
		{
			global::PuzzleReset.ResetIOEntRecursive(component, UnityEngine.Time.frameCount);
			component.MarkDirty();
		}
		else if (this.resetPositions != null)
		{
			foreach (Vector3 position in this.resetPositions)
			{
				Vector3 position2 = base.transform.TransformPoint(position);
				List<global::IOEntity> list = Facepunch.Pool.Get<List<global::IOEntity>>();
				global::Vis.Entities<global::IOEntity>(position2, 0.5f, list, 1235288065, QueryTriggerInteraction.Ignore);
				foreach (global::IOEntity ioentity in list)
				{
					if (ioentity.IsRootEntity() && ioentity.isServer)
					{
						global::PuzzleReset.ResetIOEntRecursive(ioentity, UnityEngine.Time.frameCount);
						ioentity.MarkDirty();
					}
				}
				Facepunch.Pool.FreeUnmanaged<global::IOEntity>(ref list);
			}
		}
		foreach (global::SpawnGroup spawnGroup in this.GetSpawnGroups())
		{
			if (!(spawnGroup == null))
			{
				spawnGroup.Clear();
				spawnGroup.DelayedSpawn();
			}
		}
		foreach (GameObject gameObject in this.resetObjects)
		{
			if (gameObject != null)
			{
				gameObject.SendMessage("OnPuzzleReset", SendMessageOptions.DontRequireReceiver);
			}
		}
		if (this.broadcastResetMessage)
		{
			foreach (global::BasePlayer basePlayer in global::BasePlayer.activePlayerList)
			{
				if (!basePlayer.IsNpc && basePlayer.IsConnected && !basePlayer.IsInTutorial)
				{
					basePlayer.ShowToast(global::GameTip.Styles.Server_Event, this.resetPhrase, false, Array.Empty<string>());
				}
			}
		}
		Facepunch.Rust.Analytics.Azure.OnPuzzleReset(this, this.currentResetTotalTime, this.timeSpentBlocked, this.timeSpentBlockedWithRads, this.timePausedUnlooted);
	}

	// Token: 0x060052FD RID: 21245 RVA: 0x001DB2A0 File Offset: 0x001D94A0
	public void DebugApplyPuzzleResetTime(float time)
	{
		float num = this.resetTickTime;
		this.resetTickTime = time;
		this.ResetTick();
		this.resetTickTime = num;
	}

	// Token: 0x060052FE RID: 21246 RVA: 0x001DB2C8 File Offset: 0x001D94C8
	public static void ResetIOEntRecursive(global::IOEntity target, int resetIndex)
	{
		if (target.lastResetIndex == resetIndex)
		{
			return;
		}
		target.lastResetIndex = resetIndex;
		target.ResetIOState();
		foreach (global::IOEntity.IOSlot ioslot in target.outputs)
		{
			if (ioslot.connectedTo.Get(true) != null && ioslot.connectedTo.Get(true) != target)
			{
				global::PuzzleReset.ResetIOEntRecursive(ioslot.connectedTo.Get(true), resetIndex);
			}
		}
	}

	// Token: 0x060052FF RID: 21247 RVA: 0x001DB340 File Offset: 0x001D9540
	private void SetRadiusRadiationAmount(float normalisedAmount)
	{
		if (!this.canUseRadiationReset)
		{
			normalisedAmount = 0f;
		}
		this.InitialiseRadiationTriggers();
		if (this.radiationZone == null)
		{
			return;
		}
		this.radiationZone.gameObject.SetActive(normalisedAmount > 0f);
		this.radiationZone.SetRadiationLevel(normalisedAmount * ConVar.Server.monumentPuzzleResetRadiationAmount, normalisedAmount * 10f);
		this.radiationZone.SetBypassArmor(true);
		this.radiationZone.SetIgnoreAboveGroundPlayers(this.ignoreAboveGroundPlayers);
		this.lastNormalizedRadiation = normalisedAmount;
		if (normalisedAmount >= 1f && this.radiationZone.InnerRadiation.entityContents != null)
		{
			using (PooledList<global::BaseEntity> pooledList = Facepunch.Pool.Get<PooledList<global::BaseEntity>>())
			{
				pooledList.AddRange(this.radiationZone.InnerRadiation.entityContents);
				foreach (global::BaseEntity baseEntity in pooledList)
				{
					global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
					if (basePlayer != null && (!this.ignoreAboveGroundPlayers || basePlayer.IsUnderground(true)))
					{
						basePlayer.Hurt(25f, Rust.DamageType.Radiation, null, false);
					}
				}
			}
		}
	}

	// Token: 0x06005300 RID: 21248 RVA: 0x001DB478 File Offset: 0x001D9678
	private void InitialiseRadiationTriggers()
	{
		if (!this.canUseRadiationReset)
		{
			return;
		}
		if (this.radiationZone == null)
		{
			if (this.CheckSleepingAIZForPlayers)
			{
				if (this.GetAIZone() != null)
				{
					GameObject gameObject = global::GameManager.server.CreatePrefab(global::PuzzleReset.TwoTierRadBoxPath, base.transform, true, true);
					this.radiationZone = gameObject.GetComponent<global::TwoTierRadiationZone>();
				}
			}
			else
			{
				GameObject gameObject2 = global::GameManager.server.CreatePrefab(global::PuzzleReset.TwoTierRadSpherePath, base.transform, true, true);
				this.radiationZone = gameObject2.GetComponent<global::TwoTierRadiationZone>();
				if (this.playerDetectionOrigin != null)
				{
					gameObject2.transform.localPosition = this.playerDetectionOrigin.localPosition;
					gameObject2.transform.localRotation = this.playerDetectionOrigin.localRotation;
					gameObject2.transform.localScale = Vector3.one;
				}
			}
		}
		if (this.CheckSleepingAIZForPlayers)
		{
			Vector3 size = global::PuzzleReset.ScaleSizeByConVar(this.zone.areaBox.extents * 2f);
			Vector3 center = base.transform.InverseTransformPoint(this.zone.areaBox.position);
			this.radiationZone.Apply(new Bounds(center, this.zone.areaBox.extents * 2f), new Bounds(center, size));
			this.radiationZone.transform.rotation = this.zone.areaBox.rotation;
			return;
		}
		float num = this.playerDetectionRadius;
		float num2 = global::PuzzleReset.ScaleRadiusByConVar(this.playerDetectionRadius);
		float num3 = num2 - num;
		this.radiationZone.transform.localPosition = this.playerDetectionOrigin.localPosition;
		this.radiationZone.Apply(num, num2);
		this.radiationZone.InnerRadiation.MinLocalHeight = -num + this.minimumHeightOffset;
		float num4 = this.playerDetectionRadius;
		this.radiationZone.OuterRadiation.MinLocalHeight = -num2 + num3 + this.minimumHeightOffset;
		this.radiationZone.InnerRadiation.ApplyLocalHeightCheck = true;
		this.radiationZone.OuterRadiation.ApplyLocalHeightCheck = true;
	}

	// Token: 0x06005301 RID: 21249 RVA: 0x001DB68C File Offset: 0x001D988C
	public bool IsPlayerInRange(global::BasePlayer bp)
	{
		if (this.CheckSleepingAIZForPlayers)
		{
			if (this.GetAIZone().areaBox.Contains(bp.transform.position))
			{
				return true;
			}
		}
		else
		{
			float num = this.playerDetectionOrigin.position.y - this.playerDetectionRadius + this.minimumHeightOffset;
			if (bp.transform.position.y < num)
			{
				return false;
			}
			if (bp.Distance(this.playerDetectionOrigin.position) <= this.playerDetectionRadius)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06005302 RID: 21250 RVA: 0x001DB714 File Offset: 0x001D9914
	public void GetDebugInfo(List<string> readout)
	{
		float resetSpacing = this.GetResetSpacing();
		readout.Add(string.Format("Reset time: {0}/{1}", this.resetTimeElapsed, resetSpacing));
		if (this.canUseRadiationReset)
		{
			float num = resetSpacing - ConVar.Server.monumentPuzzleResetRadiationPreResetTime - this.resetTimeElapsed;
			if (num > 0f)
			{
				readout.Add(string.Format("Rads begin in {0}", num));
			}
			else
			{
				readout.Add(string.Format("Rads active: {0}", this.lastNormalizedRadiation));
				readout.Add(string.Format("Time spent empty with rads:{0}/{1}", this.timeSpentEmptyWithRads, ConVar.Server.monumentPuzzleResetRadiationPlayerEmptyTime));
			}
			if (!this.hasPlayerEnteredRange)
			{
				readout.Add("No player has entered range, will not tick");
				return;
			}
			readout.Add("Player has entered range, ticking...");
		}
	}

	// Token: 0x06005303 RID: 21251 RVA: 0x001DB7E4 File Offset: 0x001D99E4
	public global::MonumentInfo GetClosestMonumentInfo()
	{
		if (global::TerrainMeta.Path != null && global::TerrainMeta.Path.Monuments != null)
		{
			float num = float.MaxValue;
			global::MonumentInfo result = null;
			foreach (global::MonumentInfo monumentInfo in global::TerrainMeta.Path.Monuments)
			{
				float num2 = Vector3.Distance(base.transform.position, monumentInfo.transform.position);
				if (num2 < num)
				{
					num = num2;
					result = monumentInfo;
				}
			}
			return result;
		}
		return null;
	}

	// Token: 0x06005304 RID: 21252 RVA: 0x001DB880 File Offset: 0x001D9A80
	private static float ScaleRadiusByConVar(float radius)
	{
		return Mathf.Min(radius * ConVar.Server.monumentPuzzleResetRadiationRadiusMultiplier, radius + ConVar.Server.monumentPuzzleResetRadiationMaxRadiusIncrease);
	}

	// Token: 0x06005305 RID: 21253 RVA: 0x001DB898 File Offset: 0x001D9A98
	private static Vector3 ScaleSizeByConVar(Vector3 size)
	{
		size.x = Mathf.Min(size.x * ConVar.Server.monumentPuzzleResetRadiationRadiusMultiplier, size.x + ConVar.Server.monumentPuzzleResetRadiationMaxRadiusIncrease * 2f);
		size.y = Mathf.Min(size.y * ConVar.Server.monumentPuzzleResetRadiationRadiusMultiplier, size.y + ConVar.Server.monumentPuzzleResetRadiationMaxRadiusIncrease * 2f);
		size.z = Mathf.Min(size.z * ConVar.Server.monumentPuzzleResetRadiationRadiusMultiplier, size.z + ConVar.Server.monumentPuzzleResetRadiationMaxRadiusIncrease * 2f);
		return size;
	}

	// Token: 0x06005308 RID: 21256 RVA: 0x001DB978 File Offset: 0x001D9B78
	[CompilerGenerated]
	private void <ResetTick>g__NotifyRadiationZone|53_0(global::TriggerRadiation r, List<global::BasePlayer> sentPlayers)
	{
		if (r.entityContents == null)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity in r.entityContents)
		{
			global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
			if (basePlayer != null && !basePlayer.IsNpc && !sentPlayers.Contains(basePlayer) && (!this.ignoreAboveGroundPlayers || basePlayer.IsUnderground(true)))
			{
				sentPlayers.Add(basePlayer);
				basePlayer.ShowToast(global::GameTip.Styles.Error, global::PuzzleReset.BlockedWarningPhrase, false, Array.Empty<string>());
			}
		}
	}

	// Token: 0x040040DC RID: 16604
	public global::SpawnGroup[] respawnGroups;

	// Token: 0x040040DD RID: 16605
	public global::IOEntity[] resetEnts;

	// Token: 0x040040DE RID: 16606
	public GameObject[] resetObjects;

	// Token: 0x040040DF RID: 16607
	public bool playersBlockReset;

	// Token: 0x040040E0 RID: 16608
	public bool CheckSleepingAIZForPlayers;

	// Token: 0x040040E1 RID: 16609
	public float playerDetectionRadius;

	// Token: 0x040040E2 RID: 16610
	public Transform playerDetectionOrigin;

	// Token: 0x040040E3 RID: 16611
	public bool ignoreAboveGroundPlayers;

	// Token: 0x040040E4 RID: 16612
	public float timeBetweenResets = 30f;

	// Token: 0x040040E5 RID: 16613
	public bool scaleWithServerPopulation;

	// Token: 0x040040E6 RID: 16614
	public bool pauseUntilLooted;

	// Token: 0x040040E7 RID: 16615
	[Tooltip("Ignore players below this height")]
	public float minimumHeightOffset;

	// Token: 0x040040E8 RID: 16616
	private float timeSpentBlocked;

	// Token: 0x040040E9 RID: 16617
	[HideInInspector]
	public Vector3[] resetPositions;

	// Token: 0x040040EA RID: 16618
	public bool broadcastResetMessage;

	// Token: 0x040040EB RID: 16619
	public Translate.Phrase resetPhrase;

	// Token: 0x040040EC RID: 16620
	private List<global::SpawnGroup> _cachedSpawnGroups;

	// Token: 0x040040ED RID: 16621
	public bool radiationReset;

	// Token: 0x040040EE RID: 16622
	public static Translate.Phrase BlockedWarningPhrase = new Translate.Phrase("monument.blocked.warning", "This monument is resetting, please leave the area!");

	// Token: 0x040040EF RID: 16623
	private global::AIInformationZone zone;

	// Token: 0x040040F0 RID: 16624
	private global::TwoTierRadiationZone radiationZone;

	// Token: 0x040040F2 RID: 16626
	public static ListHashSet<global::PuzzleReset> AllResets = new ListHashSet<global::PuzzleReset>();

	// Token: 0x040040F3 RID: 16627
	private float currentResetTotalTime;

	// Token: 0x040040F4 RID: 16628
	private float timePausedUnlooted;

	// Token: 0x040040F5 RID: 16629
	public float resetTimeElapsed;

	// Token: 0x040040F6 RID: 16630
	private float timeSpentEmptyWithRads;

	// Token: 0x040040F7 RID: 16631
	private float timeSpentBlockedWithRads;

	// Token: 0x040040F8 RID: 16632
	private bool hasBeenLooted;

	// Token: 0x040040F9 RID: 16633
	private float resetTickTime = 10f;

	// Token: 0x040040FA RID: 16634
	private bool hasPlayerEnteredRange;

	// Token: 0x040040FB RID: 16635
	private string lootedSpawnGroupName;

	// Token: 0x040040FC RID: 16636
	private static string TwoTierRadSpherePath = "assets/prefabs/io/electric/generators/twotierradiationsphere.prefab";

	// Token: 0x040040FD RID: 16637
	private static string TwoTierRadBoxPath = "assets/prefabs/io/electric/generators/twotierradiationbox.prefab";
}
