using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ConVar;
using Facepunch;
using Network;
using Oxide.Core;
using ProtoBuf;
using Rust;
using UnityEngine;
using UnityEngine.Assertions;

// Token: 0x02000090 RID: 144
public class BaseAIBrain : global::EntityComponent<global::BaseEntity>, global::IAISleepable, IAIDesign, global::IAIGroupable, global::IAIEventListener, global::IPet
{
	// Token: 0x06000FB8 RID: 4024 RVA: 0x00055678 File Offset: 0x00053878
	public override bool OnRpcMessage(global::BasePlayer player, uint rpc, Message msg)
	{
		using (TimeWarning.New("BaseAIBrain.OnRpcMessage", 0))
		{
			if (rpc == 66191493U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - RequestAIDesign ");
				}
				using (TimeWarning.New("RequestAIDesign", 0))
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
							this.RequestAIDesign(msg2);
						}
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
						player.Kick("RPC Error in RequestAIDesign", true);
					}
				}
				return true;
			}
			if (rpc == 2122228512U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - StopAIDesign ");
				}
				using (TimeWarning.New("StopAIDesign", 0))
				{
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
							this.StopAIDesign(msg3);
						}
					}
					catch (Exception exception2)
					{
						Debug.LogException(exception2);
						player.Kick("RPC Error in StopAIDesign", true);
					}
				}
				return true;
			}
			if (rpc == 657290375U && player != null)
			{
				Assert.IsTrue(player.isServer, "SV_RPC Message is using a clientside player!");
				if (ConVar.Global.developer > 2)
				{
					Debug.Log("SV_RPCMessage: " + ((player != null) ? player.ToString() : null) + " - SubmitAIDesign ");
				}
				using (TimeWarning.New("SubmitAIDesign", 0))
				{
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
							this.SubmitAIDesign(msg4);
						}
					}
					catch (Exception exception3)
					{
						Debug.LogException(exception3);
						player.Kick("RPC Error in SubmitAIDesign", true);
					}
				}
				return true;
			}
		}
		return base.OnRpcMessage(player, rpc, msg);
	}

	// Token: 0x1700007A RID: 122
	// (get) Token: 0x06000FB9 RID: 4025 RVA: 0x00055A0C File Offset: 0x00053C0C
	// (set) Token: 0x06000FBA RID: 4026 RVA: 0x00055A14 File Offset: 0x00053C14
	public global::BaseAIBrain.BasicAIState CurrentState { get; set; }

	// Token: 0x1700007B RID: 123
	// (get) Token: 0x06000FBB RID: 4027 RVA: 0x00055A20 File Offset: 0x00053C20
	// (set) Token: 0x06000FBC RID: 4028 RVA: 0x00055A28 File Offset: 0x00053C28
	public global::AIThinkMode ThinkMode { get; set; } = global::AIThinkMode.Interval;

	// Token: 0x1700007C RID: 124
	// (get) Token: 0x06000FBD RID: 4029 RVA: 0x00055A34 File Offset: 0x00053C34
	// (set) Token: 0x06000FBE RID: 4030 RVA: 0x00055A3C File Offset: 0x00053C3C
	public float Age { get; set; }

	// Token: 0x06000FBF RID: 4031 RVA: 0x00055A48 File Offset: 0x00053C48
	public void ForceSetAge(float age)
	{
		this.Age = age;
	}

	// Token: 0x1700007D RID: 125
	// (get) Token: 0x06000FC0 RID: 4032 RVA: 0x00055A54 File Offset: 0x00053C54
	// (set) Token: 0x06000FC1 RID: 4033 RVA: 0x00055A5C File Offset: 0x00053C5C
	public global::AIBrainSenses Senses { get; set; } = new global::AIBrainSenses();

	// Token: 0x1700007E RID: 126
	// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x00055A68 File Offset: 0x00053C68
	// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x00055A70 File Offset: 0x00053C70
	public global::BasePathFinder PathFinder { get; set; }

	// Token: 0x1700007F RID: 127
	// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x00055A7C File Offset: 0x00053C7C
	// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x00055A84 File Offset: 0x00053C84
	public global::AIEvents Events { get; set; }

	// Token: 0x17000080 RID: 128
	// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00055A90 File Offset: 0x00053C90
	// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x00055A98 File Offset: 0x00053C98
	public global::AIDesign AIDesign { get; set; }

	// Token: 0x17000081 RID: 129
	// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x00055AA4 File Offset: 0x00053CA4
	// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x00055AAC File Offset: 0x00053CAC
	public global::BasePlayer DesigningPlayer { get; set; }

	// Token: 0x17000082 RID: 130
	// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00055AB8 File Offset: 0x00053CB8
	// (set) Token: 0x06000FCB RID: 4043 RVA: 0x00055AC0 File Offset: 0x00053CC0
	public global::BasePlayer OwningPlayer { get; set; }

	// Token: 0x17000083 RID: 131
	// (get) Token: 0x06000FCC RID: 4044 RVA: 0x00055ACC File Offset: 0x00053CCC
	// (set) Token: 0x06000FCD RID: 4045 RVA: 0x00055AD4 File Offset: 0x00053CD4
	public bool IsGroupLeader { get; set; }

	// Token: 0x17000084 RID: 132
	// (get) Token: 0x06000FCE RID: 4046 RVA: 0x00055AE0 File Offset: 0x00053CE0
	// (set) Token: 0x06000FCF RID: 4047 RVA: 0x00055AE8 File Offset: 0x00053CE8
	public bool IsGrouped { get; set; }

	// Token: 0x17000085 RID: 133
	// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00055AF4 File Offset: 0x00053CF4
	// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x00055AFC File Offset: 0x00053CFC
	public global::IAIGroupable GroupLeader { get; set; }

	// Token: 0x06000FD2 RID: 4050 RVA: 0x00055B08 File Offset: 0x00053D08
	public int LoadedDesignIndex()
	{
		return this.loadedDesignIndex;
	}

	// Token: 0x17000086 RID: 134
	// (get) Token: 0x06000FD3 RID: 4051 RVA: 0x00055B10 File Offset: 0x00053D10
	// (set) Token: 0x06000FD4 RID: 4052 RVA: 0x00055B18 File Offset: 0x00053D18
	public global::BaseNavigator Navigator { get; set; }

	// Token: 0x06000FD5 RID: 4053 RVA: 0x00055B24 File Offset: 0x00053D24
	public void SetEnabled(bool flag)
	{
		this.disabled = !flag;
	}

	// Token: 0x06000FD6 RID: 4054 RVA: 0x00055B30 File Offset: 0x00053D30
	public void SetThinkMode(global::AIThinkMode mode)
	{
		this.ThinkMode = mode;
	}

	// Token: 0x06000FD7 RID: 4055 RVA: 0x00055B3C File Offset: 0x00053D3C
	bool IAIDesign.CanPlayerDesignAI(global::BasePlayer player)
	{
		return this.PlayerCanDesignAI(player);
	}

	// Token: 0x06000FD8 RID: 4056 RVA: 0x00055B48 File Offset: 0x00053D48
	private bool PlayerCanDesignAI(global::BasePlayer player)
	{
		return ConVar.AI.allowdesigning && !(player == null) && this.UseAIDesign && !(this.DesigningPlayer != null) && player.IsDeveloper;
	}

	// Token: 0x06000FD9 RID: 4057 RVA: 0x00055B84 File Offset: 0x00053D84
	[global::BaseEntity.RPC_Server]
	private void RequestAIDesign(global::BaseEntity.RPCMessage msg)
	{
		if (!this.UseAIDesign)
		{
			return;
		}
		if (msg.player == null)
		{
			return;
		}
		if (this.AIDesign == null)
		{
			return;
		}
		if (!this.PlayerCanDesignAI(msg.player))
		{
			return;
		}
		msg.player.designingAIEntity = this.GetBaseEntity();
		msg.player.ClientRPC(global::RpcTarget.Player("StartDesigningAI", msg.player), this.AIDesign.ToProto(this.currentStateContainerID));
		this.DesigningPlayer = msg.player;
		this.SetOwningPlayer(msg.player);
	}

	// Token: 0x06000FDA RID: 4058 RVA: 0x00055C18 File Offset: 0x00053E18
	[global::BaseEntity.RPC_Server]
	private void SubmitAIDesign(global::BaseEntity.RPCMessage msg)
	{
		ProtoBuf.AIDesign aidesign = msg.read.Proto<ProtoBuf.AIDesign>(null);
		if (!this.LoadAIDesign(aidesign, msg.player, this.loadedDesignIndex))
		{
			return;
		}
		this.SaveDesign();
		if (aidesign.scope == 2)
		{
			return;
		}
		global::BaseEntity baseEntity = this.GetBaseEntity();
		global::BaseEntity[] array = global::BaseEntity.Util.FindTargets(baseEntity.ShortPrefabName, false);
		if (array == null || array.Length == 0)
		{
			return;
		}
		foreach (global::BaseEntity baseEntity2 in array)
		{
			if (!(baseEntity2 == null) && !(baseEntity2 == baseEntity))
			{
				List<global::EntityComponentBase> components = baseEntity2.Components;
				if (components != null)
				{
					foreach (global::EntityComponentBase entityComponentBase in components)
					{
						IAIDesign iaidesign = entityComponentBase as IAIDesign;
						if (iaidesign != null)
						{
							iaidesign.LoadAIDesign(aidesign, null);
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x06000FDB RID: 4059 RVA: 0x00055D04 File Offset: 0x00053F04
	public void StopDesigning()
	{
		this.ClearDesigningPlayer();
	}

	// Token: 0x06000FDC RID: 4060 RVA: 0x00055D0C File Offset: 0x00053F0C
	public void LoadAIDesign(ProtoBuf.AIDesign design, global::BasePlayer player)
	{
		this.LoadAIDesign(design, player, this.loadedDesignIndex);
	}

	// Token: 0x06000FDD RID: 4061 RVA: 0x00055D20 File Offset: 0x00053F20
	public bool LoadDefaultAIDesign()
	{
		return this.loadedDesignIndex == 0 || this.LoadAIDesignAtIndex(0);
	}

	// Token: 0x06000FDE RID: 4062 RVA: 0x00055D34 File Offset: 0x00053F34
	public bool LoadAIDesignAtIndex(int index)
	{
		return this.Designs != null && index >= 0 && index < this.Designs.Count && this.LoadAIDesign(global::AIDesigns.GetByNameOrInstance(this.Designs[index].Filename, this.InstanceSpecificDesign), null, index);
	}

	// Token: 0x06000FDF RID: 4063 RVA: 0x00055D84 File Offset: 0x00053F84
	public virtual void OnAIDesignLoadedAtIndex(int index)
	{
	}

	// Token: 0x06000FE0 RID: 4064 RVA: 0x00055D88 File Offset: 0x00053F88
	protected bool LoadAIDesign(ProtoBuf.AIDesign design, global::BasePlayer player, int index)
	{
		if (design == null)
		{
			Debug.LogError(this.GetBaseEntity().gameObject.name + " failed to load AI design!");
			return false;
		}
		if (player != null)
		{
			global::AIDesignScope scope = (global::AIDesignScope)design.scope;
			if (scope == global::AIDesignScope.Default && !player.IsDeveloper)
			{
				return false;
			}
			if (scope == global::AIDesignScope.EntityServerWide && !player.IsDeveloper && !player.IsAdmin)
			{
				return false;
			}
		}
		if (this.AIDesign == null)
		{
			return false;
		}
		this.AIDesign.Load(design, base.baseEntity);
		global::AIStateContainer defaultStateContainer = this.AIDesign.GetDefaultStateContainer();
		if (defaultStateContainer != null)
		{
			this.SwitchToState(defaultStateContainer.State, defaultStateContainer.ID);
		}
		this.loadedDesignIndex = index;
		this.OnAIDesignLoadedAtIndex(this.loadedDesignIndex);
		return true;
	}

	// Token: 0x06000FE1 RID: 4065 RVA: 0x00055E40 File Offset: 0x00054040
	public void SaveDesign()
	{
		if (this.AIDesign == null)
		{
			return;
		}
		ProtoBuf.AIDesign aidesign = this.AIDesign.ToProto(this.currentStateContainerID);
		string text = "cfg/ai/";
		string text2 = this.Designs[this.loadedDesignIndex].Filename;
		switch (this.AIDesign.Scope)
		{
		case global::AIDesignScope.Default:
			text += text2;
			try
			{
				using (FileStream fileStream = File.Create(text))
				{
					aidesign.WriteToStream(fileStream, false, 2097152);
				}
				global::AIDesigns.RefreshCache(text2, aidesign);
				return;
			}
			catch (Exception)
			{
				Debug.LogWarning("Error trying to save default AI Design: " + text);
				return;
			}
			break;
		case global::AIDesignScope.EntityServerWide:
			break;
		case global::AIDesignScope.EntityInstance:
			return;
		default:
			return;
		}
		text2 += "_custom";
		text += text2;
		try
		{
			using (FileStream fileStream2 = File.Create(text))
			{
				aidesign.WriteToStream(fileStream2, false, 2097152);
			}
			global::AIDesigns.RefreshCache(text2, aidesign);
		}
		catch (Exception)
		{
			Debug.LogWarning("Error trying to save server-wide AI Design: " + text);
		}
	}

	// Token: 0x06000FE2 RID: 4066 RVA: 0x00055F74 File Offset: 0x00054174
	[global::BaseEntity.RPC_Server]
	private void StopAIDesign(global::BaseEntity.RPCMessage msg)
	{
		if (msg.player == this.DesigningPlayer)
		{
			this.ClearDesigningPlayer();
		}
	}

	// Token: 0x06000FE3 RID: 4067 RVA: 0x00055F90 File Offset: 0x00054190
	private void ClearDesigningPlayer()
	{
		this.DesigningPlayer = null;
	}

	// Token: 0x06000FE4 RID: 4068 RVA: 0x00055F9C File Offset: 0x0005419C
	public void SetOwningPlayer(global::BasePlayer owner)
	{
		this.OwningPlayer = owner;
		this.Events.Memory.Entity.Set(this.OwningPlayer, 5);
		if (this != null && ((global::IPet)this).IsPet())
		{
			((global::IPet)this).SetPetOwner(owner);
			owner.Pet = this;
		}
	}

	// Token: 0x06000FE5 RID: 4069 RVA: 0x00055FE8 File Offset: 0x000541E8
	public virtual bool ShouldServerThink()
	{
		return this.ThinkMode != global::AIThinkMode.None && (this.ThinkMode == global::AIThinkMode.Interval && UnityEngine.Time.time > this.lastThinkTime + this.thinkRate);
	}

	// Token: 0x06000FE6 RID: 4070 RVA: 0x00056018 File Offset: 0x00054218
	public virtual void DoThink()
	{
		float delta = UnityEngine.Time.time - this.lastThinkTime;
		this.Think(delta);
	}

	// Token: 0x06000FE7 RID: 4071 RVA: 0x0005603C File Offset: 0x0005423C
	public List<global::AIState> GetStateList()
	{
		return this.states.Keys.ToList<global::AIState>();
	}

	// Token: 0x06000FE8 RID: 4072 RVA: 0x00056050 File Offset: 0x00054250
	public bool Blinded()
	{
		return UnityEngine.Time.time < this.unblindTime;
	}

	// Token: 0x06000FE9 RID: 4073 RVA: 0x00056060 File Offset: 0x00054260
	public void SetBlinded(float duration)
	{
		if (!this.CanBeBlinded)
		{
			return;
		}
		if (this.Blinded())
		{
			return;
		}
		this.unblindTime = UnityEngine.Time.time + duration;
		if (this.HasState(global::AIState.Blinded) && this.AIDesign != null)
		{
			global::BaseAIBrain.BasicAIState basicAIState = this.states[global::AIState.Blinded];
			global::AIStateContainer firstStateContainerOfType = this.AIDesign.GetFirstStateContainerOfType(global::AIState.Blinded);
			if (basicAIState != null && firstStateContainerOfType != null)
			{
				this.SwitchToState(basicAIState, firstStateContainerOfType.ID);
			}
		}
	}

	// Token: 0x06000FEA RID: 4074 RVA: 0x000560D0 File Offset: 0x000542D0
	public void Start()
	{
		this.AddStates();
		this.InitializeAI();
	}

	// Token: 0x06000FEB RID: 4075 RVA: 0x000560E0 File Offset: 0x000542E0
	public virtual void AddStates()
	{
		this.states = new Dictionary<global::AIState, global::BaseAIBrain.BasicAIState>();
	}

	// Token: 0x06000FEC RID: 4076 RVA: 0x000560F0 File Offset: 0x000542F0
	public virtual void InitializeAI()
	{
		global::BaseEntity baseEntity = this.GetBaseEntity();
		baseEntity.HasBrain = true;
		this.Navigator = base.GetComponent<global::BaseNavigator>();
		if (this.UseAIDesign)
		{
			this.AIDesign = new global::AIDesign();
			this.AIDesign.SetAvailableStates(this.GetStateList());
			if (this.Events == null)
			{
				this.Events = new global::AIEvents();
			}
			bool senseFriendlies = this.MaxGroupSize > 0;
			this.Senses.Init(baseEntity, this, this.MemoryDuration, this.SenseRange, this.TargetLostRange, this.VisionCone, this.CheckVisionCone, this.CheckLOS, this.IgnoreNonVisionSneakers, this.ListenRange, this.HostileTargetsOnly, senseFriendlies, this.IgnoreSafeZonePlayers, this.SenseTypes, this.RefreshKnownLOS);
			if (this.DefaultDesignSO == null && this.Designs.Count == 0)
			{
				Debug.LogWarning("Brain on " + base.gameObject.name + " is trying to load a null AI design!");
				return;
			}
			this.Events.Memory.Position.Set(base.transform.position, 4);
			if (this.Designs.Count == 0)
			{
				this.Designs.Add(this.DefaultDesignSO);
			}
			this.loadedDesignIndex = 0;
			this.LoadAIDesign(global::AIDesigns.GetByNameOrInstance(this.Designs[this.loadedDesignIndex].Filename, this.InstanceSpecificDesign), null, this.loadedDesignIndex);
			global::AIInformationZone forPoint = global::AIInformationZone.GetForPoint(base.transform.position, false);
			if (forPoint != null)
			{
				forPoint.RegisterSleepableEntity(this);
			}
		}
		global::BaseEntity.Query.Server.AddBrain(baseEntity);
		this.StartMovementTick();
	}

	// Token: 0x06000FED RID: 4077 RVA: 0x00056294 File Offset: 0x00054494
	public global::BaseEntity GetBrainBaseEntity()
	{
		return this.GetBaseEntity();
	}

	// Token: 0x06000FEE RID: 4078 RVA: 0x0005629C File Offset: 0x0005449C
	public virtual void OnDestroy()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		if (global::BaseEntity.Query.Server != null)
		{
			global::BaseEntity.Query.Server.RemoveBrain(this.GetBaseEntity());
		}
		global::AIInformationZone aiinformationZone = null;
		global::HumanNPC humanNPC = this.GetBaseEntity() as global::HumanNPC;
		if (humanNPC != null)
		{
			aiinformationZone = humanNPC.VirtualInfoZone;
		}
		if (aiinformationZone == null)
		{
			aiinformationZone = global::AIInformationZone.GetForPoint(base.transform.position, true);
		}
		if (aiinformationZone != null)
		{
			aiinformationZone.UnregisterSleepableEntity(this);
		}
		this.LeaveGroup();
		this.StopMovementTick();
	}

	// Token: 0x06000FEF RID: 4079 RVA: 0x00056320 File Offset: 0x00054520
	private void StartMovementTick()
	{
		this.lastMovementTickTime = UnityEngine.Time.realtimeSinceStartup;
		base.CancelInvoke(new Action(this.TickMovement));
		base.InvokeRandomized(new Action(this.TickMovement), this.MovementTickStartDelay, 0.1f, 0.010000001f);
	}

	// Token: 0x06000FF0 RID: 4080 RVA: 0x0005636C File Offset: 0x0005456C
	private void StopMovementTick()
	{
		base.CancelInvoke(new Action(this.TickMovement));
	}

	// Token: 0x06000FF1 RID: 4081 RVA: 0x00056380 File Offset: 0x00054580
	public void TickMovement()
	{
		if (global::BasePet.queuedMovementsAllowed && this.UseQueuedMovementUpdates && this.Navigator != null)
		{
			if (global::BasePet.onlyQueueBaseNavMovements && this.Navigator.CurrentNavigationType != global::BaseNavigator.NavigationType.Base)
			{
				this.DoMovementTick();
				return;
			}
			global::BasePet basePet = this.GetBaseEntity() as global::BasePet;
			if (basePet != null && !basePet.inQueue)
			{
				global::BasePet._movementProcessQueue.Enqueue(basePet);
				basePet.inQueue = true;
				return;
			}
		}
		else
		{
			this.DoMovementTick();
		}
	}

	// Token: 0x06000FF2 RID: 4082 RVA: 0x000563FC File Offset: 0x000545FC
	public void DoMovementTick()
	{
		float delta = UnityEngine.Time.realtimeSinceStartup - this.lastMovementTickTime;
		this.lastMovementTickTime = UnityEngine.Time.realtimeSinceStartup;
		if (this.Navigator != null)
		{
			this.Navigator.Think(delta);
		}
	}

	// Token: 0x06000FF3 RID: 4083 RVA: 0x0005643C File Offset: 0x0005463C
	public void AddState(global::BaseAIBrain.BasicAIState newState)
	{
		if (this.states.ContainsKey(newState.StateType))
		{
			Debug.LogWarning("Trying to add duplicate state: " + newState.StateType.ToString() + " to " + this.GetBaseEntity().PrefabName);
			return;
		}
		newState.brain = this;
		newState.Reset();
		this.states.Add(newState.StateType, newState);
	}

	// Token: 0x06000FF4 RID: 4084 RVA: 0x000564B0 File Offset: 0x000546B0
	public bool HasState(global::AIState state)
	{
		return this.states.ContainsKey(state);
	}

	// Token: 0x06000FF5 RID: 4085 RVA: 0x000564C0 File Offset: 0x000546C0
	public bool SwitchToState(global::AIState newState, int stateContainerID = -1)
	{
		if (!this.HasState(newState))
		{
			return false;
		}
		bool flag = this.SwitchToState(this.states[newState], stateContainerID);
		if (flag)
		{
			this.OnStateChanged();
		}
		return flag;
	}

	// Token: 0x06000FF6 RID: 4086 RVA: 0x000564EC File Offset: 0x000546EC
	private bool SwitchToState(global::BaseAIBrain.BasicAIState newState, int stateContainerID = -1)
	{
		if (newState == null || !newState.CanEnter())
		{
			return false;
		}
		if (this.CurrentState != null)
		{
			if (!this.CurrentState.CanLeave())
			{
				return false;
			}
			if (this.CurrentState == newState && !this.UseAIDesign)
			{
				return false;
			}
			object obj = Interface.CallHook("OnAIBrainStateSwitch", this, this.CurrentState, newState);
			if (obj != null)
			{
				return obj is bool && (bool)obj;
			}
			this.CurrentState.StateLeave(this, this.GetBaseEntity());
		}
		this.AddEvents(stateContainerID);
		this.CurrentState = newState;
		this.CurrentState.StateEnter(this, this.GetBaseEntity());
		this.currentStateContainerID = stateContainerID;
		Interface.CallHook("OnAIBrainStateSwitched", this, this.CurrentState);
		return true;
	}

	// Token: 0x06000FF7 RID: 4087 RVA: 0x000565A8 File Offset: 0x000547A8
	protected virtual void OnStateChanged()
	{
		if (this.SendClientCurrentState)
		{
			global::BaseEntity baseEntity = this.GetBaseEntity();
			if (baseEntity != null)
			{
				baseEntity.ClientRPC(global::RpcTarget.NetworkGroup("ClientChangeState"), (int)((this.CurrentState != null) ? this.CurrentState.StateType : global::AIState.None));
			}
		}
	}

	// Token: 0x06000FF8 RID: 4088 RVA: 0x000565F4 File Offset: 0x000547F4
	private void AddEvents(int stateContainerID)
	{
		if (!this.UseAIDesign)
		{
			return;
		}
		if (this.AIDesign == null)
		{
			return;
		}
		this.Events.Init(this, this.AIDesign.GetStateContainerByID(stateContainerID), base.baseEntity, this.Senses);
	}

	// Token: 0x06000FF9 RID: 4089 RVA: 0x0005662C File Offset: 0x0005482C
	public virtual void Think(float delta)
	{
		if (this == null || !ConVar.AI.think)
		{
			return;
		}
		this.lastThinkTime = UnityEngine.Time.time;
		if (this.sleeping || this.disabled)
		{
			return;
		}
		this.Age += delta;
		if (this.UseAIDesign)
		{
			this.Senses.Update();
			this.UpdateGroup();
		}
		if (this.CurrentState != null)
		{
			this.UpdateAgressionTimer(delta);
			global::StateStatus stateStatus = this.CurrentState.StateThink(delta, this, this.GetBaseEntity());
			if (this.Events != null)
			{
				this.Events.Tick(delta, stateStatus);
			}
		}
		if (!this.UseAIDesign && (this.CurrentState == null || this.CurrentState.CanLeave()))
		{
			float num = 0f;
			global::BaseAIBrain.BasicAIState basicAIState = null;
			foreach (global::BaseAIBrain.BasicAIState basicAIState2 in this.states.Values)
			{
				if (basicAIState2 != null && basicAIState2.CanEnter())
				{
					float weight = basicAIState2.GetWeight();
					if (weight > num)
					{
						num = weight;
						basicAIState = basicAIState2;
					}
				}
			}
			if (basicAIState != this.CurrentState)
			{
				this.SwitchToState(basicAIState, -1);
			}
		}
	}

	// Token: 0x06000FFA RID: 4090 RVA: 0x00056768 File Offset: 0x00054968
	private void UpdateAgressionTimer(float delta)
	{
		if (this.CurrentState == null)
		{
			this.Senses.TimeInAgressiveState = 0f;
			return;
		}
		if (this.CurrentState.AgrresiveState)
		{
			this.Senses.TimeInAgressiveState += delta;
			return;
		}
		this.Senses.TimeInAgressiveState = 0f;
	}

	// Token: 0x06000FFB RID: 4091 RVA: 0x000567C0 File Offset: 0x000549C0
	bool global::IAISleepable.AllowedToSleep()
	{
		return this.AllowedToSleep;
	}

	// Token: 0x06000FFC RID: 4092 RVA: 0x000567C8 File Offset: 0x000549C8
	void global::IAISleepable.SleepAI()
	{
		if (this.sleeping)
		{
			return;
		}
		this.sleeping = true;
		if (this.Navigator != null)
		{
			this.Navigator.Pause();
		}
		this.StopMovementTick();
	}

	// Token: 0x06000FFD RID: 4093 RVA: 0x000567FC File Offset: 0x000549FC
	void global::IAISleepable.WakeAI()
	{
		if (!this.sleeping)
		{
			return;
		}
		this.sleeping = false;
		if (this.Navigator != null)
		{
			this.Navigator.Resume();
		}
		this.StartMovementTick();
	}

	// Token: 0x06000FFE RID: 4094 RVA: 0x00056830 File Offset: 0x00054A30
	private void UpdateGroup()
	{
		if (!ConVar.AI.groups)
		{
			return;
		}
		if (this.MaxGroupSize <= 0)
		{
			return;
		}
		if (!this.InGroup() && this.Senses.Memory.Friendlies.Count > 0)
		{
			global::IAIGroupable iaigroupable = null;
			foreach (global::BaseEntity baseEntity in this.Senses.Memory.Friendlies)
			{
				if (!(baseEntity == null))
				{
					global::IAIGroupable component = baseEntity.GetComponent<global::IAIGroupable>();
					if (component != null)
					{
						if (component.InGroup() && component.AddMember(this))
						{
							break;
						}
						if (iaigroupable == null && !component.InGroup())
						{
							iaigroupable = component;
						}
					}
				}
			}
			if (!this.InGroup() && iaigroupable != null)
			{
				this.AddMember(iaigroupable);
			}
		}
	}

	// Token: 0x06000FFF RID: 4095 RVA: 0x00056908 File Offset: 0x00054B08
	public bool AddMember(global::IAIGroupable member)
	{
		if (this.InGroup() && !this.IsGroupLeader)
		{
			return this.GroupLeader.AddMember(member);
		}
		if (this.MaxGroupSize <= 0)
		{
			return false;
		}
		if (this.groupMembers.Contains(member))
		{
			return true;
		}
		if (this.groupMembers.Count + 1 >= this.MaxGroupSize)
		{
			return false;
		}
		this.groupMembers.Add(member);
		this.IsGrouped = true;
		this.IsGroupLeader = true;
		this.GroupLeader = this;
		global::BaseEntity baseEntity = this.GetBaseEntity();
		this.Events.Memory.Entity.Set(baseEntity, 6);
		member.JoinGroup(this, baseEntity);
		return true;
	}

	// Token: 0x06001000 RID: 4096 RVA: 0x000569AC File Offset: 0x00054BAC
	public void JoinGroup(global::IAIGroupable leader, global::BaseEntity leaderEntity)
	{
		this.Events.Memory.Entity.Set(leaderEntity, 6);
		this.GroupLeader = leader;
		this.IsGroupLeader = false;
		this.IsGrouped = true;
	}

	// Token: 0x06001001 RID: 4097 RVA: 0x000569DC File Offset: 0x00054BDC
	public void SetGroupRoamRootPosition(Vector3 rootPos)
	{
		if (this.IsGroupLeader)
		{
			foreach (global::IAIGroupable iaigroupable in this.groupMembers)
			{
				iaigroupable.SetGroupRoamRootPosition(rootPos);
			}
		}
		this.Events.Memory.Position.Set(rootPos, 5);
	}

	// Token: 0x06001002 RID: 4098 RVA: 0x00056A4C File Offset: 0x00054C4C
	public bool InGroup()
	{
		return this.IsGrouped;
	}

	// Token: 0x06001003 RID: 4099 RVA: 0x00056A54 File Offset: 0x00054C54
	public void LeaveGroup()
	{
		if (!this.InGroup())
		{
			return;
		}
		if (!this.IsGroupLeader)
		{
			if (this.GroupLeader != null)
			{
				this.GroupLeader.RemoveMember(base.GetComponent<global::IAIGroupable>());
			}
			return;
		}
		if (this.groupMembers.Count == 0)
		{
			return;
		}
		global::IAIGroupable iaigroupable = this.groupMembers[0];
		if (iaigroupable == null)
		{
			return;
		}
		this.RemoveMember(iaigroupable);
		for (int i = this.groupMembers.Count - 1; i >= 0; i--)
		{
			global::IAIGroupable iaigroupable2 = this.groupMembers[i];
			if (iaigroupable2 != null && iaigroupable2 != iaigroupable)
			{
				this.RemoveMember(iaigroupable2);
				iaigroupable.AddMember(iaigroupable2);
			}
		}
		this.groupMembers.Clear();
	}

	// Token: 0x06001004 RID: 4100 RVA: 0x00056AF8 File Offset: 0x00054CF8
	public void RemoveMember(global::IAIGroupable member)
	{
		if (member == null)
		{
			return;
		}
		if (!this.IsGroupLeader)
		{
			return;
		}
		if (!this.groupMembers.Contains(member))
		{
			return;
		}
		this.groupMembers.Remove(member);
		member.SetUngrouped();
		if (this.groupMembers.Count == 0)
		{
			this.SetUngrouped();
		}
	}

	// Token: 0x06001005 RID: 4101 RVA: 0x00056B48 File Offset: 0x00054D48
	public void SetUngrouped()
	{
		this.IsGrouped = false;
		this.IsGroupLeader = false;
		this.GroupLeader = null;
	}

	// Token: 0x06001006 RID: 4102 RVA: 0x00056B60 File Offset: 0x00054D60
	public override void LoadComponent(global::BaseNetworkable.LoadInfo info)
	{
		base.LoadComponent(info);
	}

	// Token: 0x06001007 RID: 4103 RVA: 0x00056B6C File Offset: 0x00054D6C
	public override void SaveComponent(global::BaseNetworkable.SaveInfo info)
	{
		base.SaveComponent(info);
		if (this.SendClientCurrentState && this.CurrentState != null)
		{
			info.msg.brainComponent = Facepunch.Pool.Get<BrainComponent>();
			info.msg.brainComponent.currentState = (int)this.CurrentState.StateType;
		}
	}

	// Token: 0x06001008 RID: 4104 RVA: 0x00056BBC File Offset: 0x00054DBC
	private void SendStateChangeEvent(int previousStateID, int newStateID, int sourceEventID)
	{
		if (this.DesigningPlayer != null)
		{
			this.DesigningPlayer.ClientRPC(global::RpcTarget.Player("OnDebugAIEventTriggeredStateChange", this.DesigningPlayer), previousStateID, newStateID, sourceEventID);
		}
	}

	// Token: 0x06001009 RID: 4105 RVA: 0x00056BEC File Offset: 0x00054DEC
	public void EventTriggeredStateChange(int newStateContainerID, int sourceEventID)
	{
		if (this.AIDesign == null)
		{
			return;
		}
		if (newStateContainerID == -1)
		{
			return;
		}
		global::AIStateContainer stateContainerByID = this.AIDesign.GetStateContainerByID(newStateContainerID);
		int previousStateID = this.currentStateContainerID;
		this.SwitchToState(stateContainerByID.State, newStateContainerID);
		this.SendStateChangeEvent(previousStateID, this.currentStateContainerID, sourceEventID);
	}

	// Token: 0x0600100A RID: 4106 RVA: 0x00056C38 File Offset: 0x00054E38
	public bool IsPet()
	{
		return this.Pet;
	}

	// Token: 0x0600100B RID: 4107 RVA: 0x00056C40 File Offset: 0x00054E40
	public void SetPetOwner(global::BasePlayer player)
	{
		global::BaseEntity baseEntity = this.GetBaseEntity();
		player.PetEntity = baseEntity;
		baseEntity.OwnerID = player.userID;
		global::BasePet.ActivePetByOwnerID[player.userID] = (baseEntity as global::BasePet);
	}

	// Token: 0x0600100C RID: 4108 RVA: 0x00056C88 File Offset: 0x00054E88
	public bool IsOwnedBy(global::BasePlayer player)
	{
		return !(this.OwningPlayer == null) && !(player == null) && this != null && this.OwningPlayer == player;
	}

	// Token: 0x0600100D RID: 4109 RVA: 0x00056CB8 File Offset: 0x00054EB8
	public bool IssuePetCommand(global::PetCommandType cmd, int param, Ray? ray)
	{
		if (ray != null)
		{
			int layerMask = 10551296;
			RaycastHit raycastHit;
			if (UnityEngine.Physics.Raycast(ray.Value, out raycastHit, 75f, layerMask))
			{
				this.Events.Memory.Position.Set(raycastHit.point, 6);
			}
			else
			{
				this.Events.Memory.Position.Set(base.transform.position, 6);
			}
		}
		switch (cmd)
		{
		case global::PetCommandType.LoadDesign:
			if (param < 0 || param >= this.Designs.Count)
			{
				return false;
			}
			this.LoadAIDesign(global::AIDesigns.GetByNameOrInstance(this.Designs[param].Filename, this.InstanceSpecificDesign), null, param);
			return true;
		case global::PetCommandType.SetState:
		{
			global::AIStateContainer stateContainerByID = this.AIDesign.GetStateContainerByID(param);
			return stateContainerByID != null && this.SwitchToState(stateContainerByID.State, param);
		}
		case global::PetCommandType.Destroy:
			this.GetBaseEntity().Kill(global::BaseNetworkable.DestroyMode.None);
			return true;
		default:
			return false;
		}
	}

	// Token: 0x040003BA RID: 954
	public bool SendClientCurrentState;

	// Token: 0x040003BB RID: 955
	public bool UseQueuedMovementUpdates;

	// Token: 0x040003BC RID: 956
	public bool AllowedToSleep = true;

	// Token: 0x040003BD RID: 957
	public global::AIDesignSO DefaultDesignSO;

	// Token: 0x040003BE RID: 958
	public List<global::AIDesignSO> Designs = new List<global::AIDesignSO>();

	// Token: 0x040003BF RID: 959
	public ProtoBuf.AIDesign InstanceSpecificDesign;

	// Token: 0x040003C0 RID: 960
	public float SenseRange = 10f;

	// Token: 0x040003C1 RID: 961
	public float AttackRangeMultiplier = 1f;

	// Token: 0x040003C2 RID: 962
	public float TargetLostRange = 40f;

	// Token: 0x040003C3 RID: 963
	public float VisionCone = -0.8f;

	// Token: 0x040003C4 RID: 964
	public bool CheckVisionCone;

	// Token: 0x040003C5 RID: 965
	public bool CheckLOS;

	// Token: 0x040003C6 RID: 966
	public bool IgnoreNonVisionSneakers = true;

	// Token: 0x040003C7 RID: 967
	public float IgnoreSneakersMaxDistance = 4f;

	// Token: 0x040003C8 RID: 968
	public float IgnoreNonVisionMaxDistance = 15f;

	// Token: 0x040003C9 RID: 969
	public float ListenRange;

	// Token: 0x040003CA RID: 970
	public global::EntityType SenseTypes;

	// Token: 0x040003CB RID: 971
	public bool HostileTargetsOnly;

	// Token: 0x040003CC RID: 972
	public bool IgnoreSafeZonePlayers;

	// Token: 0x040003CD RID: 973
	public int MaxGroupSize;

	// Token: 0x040003CE RID: 974
	public float MemoryDuration = 10f;

	// Token: 0x040003CF RID: 975
	public bool RefreshKnownLOS;

	// Token: 0x040003D0 RID: 976
	public bool CanBeBlinded = true;

	// Token: 0x040003D1 RID: 977
	public float BlindDurationMultiplier = 1f;

	// Token: 0x040003D2 RID: 978
	public float MovementTickStartDelay = 1f;

	// Token: 0x040003D4 RID: 980
	public global::AIState ClientCurrentState;

	// Token: 0x040003D5 RID: 981
	public Vector3 mainInterestPoint;

	// Token: 0x040003DA RID: 986
	public bool UseAIDesign;

	// Token: 0x040003E2 RID: 994
	public bool Pet;

	// Token: 0x040003E3 RID: 995
	public List<global::IAIGroupable> groupMembers = new List<global::IAIGroupable>();

	// Token: 0x040003E4 RID: 996
	[Header("Healing")]
	public bool CanUseHealingItems;

	// Token: 0x040003E5 RID: 997
	public float HealChance = 0.5f;

	// Token: 0x040003E6 RID: 998
	public float HealBelowHealthFraction = 0.5f;

	// Token: 0x040003E7 RID: 999
	protected int loadedDesignIndex;

	// Token: 0x040003E9 RID: 1001
	public int currentStateContainerID = -1;

	// Token: 0x040003EA RID: 1002
	private float lastMovementTickTime;

	// Token: 0x040003EB RID: 1003
	public bool sleeping;

	// Token: 0x040003EC RID: 1004
	private bool disabled;

	// Token: 0x040003ED RID: 1005
	public Dictionary<global::AIState, global::BaseAIBrain.BasicAIState> states;

	// Token: 0x040003EE RID: 1006
	protected float thinkRate = 0.25f;

	// Token: 0x040003EF RID: 1007
	protected float lastThinkTime;

	// Token: 0x040003F0 RID: 1008
	protected float unblindTime;

	// Token: 0x02000091 RID: 145
	public class BasicAIState
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x00056E84 File Offset: 0x00055084
		// (set) Token: 0x06001010 RID: 4112 RVA: 0x00056E8C File Offset: 0x0005508C
		public global::AIState StateType { get; private set; }

		// Token: 0x06001011 RID: 4113 RVA: 0x00056E98 File Offset: 0x00055098
		public virtual void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			this.TimeInState = 0f;
		}

		// Token: 0x06001012 RID: 4114 RVA: 0x00056EA8 File Offset: 0x000550A8
		public virtual global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			this.TimeInState += delta;
			return global::StateStatus.Running;
		}

		// Token: 0x06001013 RID: 4115 RVA: 0x00056EBC File Offset: 0x000550BC
		public virtual void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			this.TimeInState = 0f;
			this._lastStateExitTime = UnityEngine.Time.time;
		}

		// Token: 0x06001014 RID: 4116 RVA: 0x00056ED4 File Offset: 0x000550D4
		public virtual bool CanInterrupt()
		{
			return true;
		}

		// Token: 0x06001015 RID: 4117 RVA: 0x00056ED8 File Offset: 0x000550D8
		public virtual bool CanEnter()
		{
			return true;
		}

		// Token: 0x06001016 RID: 4118 RVA: 0x00056EDC File Offset: 0x000550DC
		public virtual bool CanLeave()
		{
			return this.CanInterrupt();
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00056EE4 File Offset: 0x000550E4
		public virtual float GetWeight()
		{
			return 0f;
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00056EEC File Offset: 0x000550EC
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x00056EF4 File Offset: 0x000550F4
		public float TimeInState { get; private set; }

		// Token: 0x0600101A RID: 4122 RVA: 0x00056F00 File Offset: 0x00055100
		public float TimeSinceState()
		{
			return UnityEngine.Time.time - this._lastStateExitTime;
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600101B RID: 4123 RVA: 0x00056F10 File Offset: 0x00055110
		// (set) Token: 0x0600101C RID: 4124 RVA: 0x00056F18 File Offset: 0x00055118
		public bool AgrresiveState { get; protected set; }

		// Token: 0x0600101D RID: 4125 RVA: 0x00056F24 File Offset: 0x00055124
		public BasicAIState(global::AIState state)
		{
			this.StateType = state;
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00056F34 File Offset: 0x00055134
		public void Reset()
		{
			this.TimeInState = 0f;
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00056F44 File Offset: 0x00055144
		public bool IsInState()
		{
			return this.brain != null && this.brain.CurrentState != null && this.brain.CurrentState == this;
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00056F74 File Offset: 0x00055174
		public virtual void DrawGizmos()
		{
		}

		// Token: 0x040003F2 RID: 1010
		[NonSerialized]
		public global::BaseAIBrain brain;

		// Token: 0x040003F4 RID: 1012
		protected float _lastStateExitTime;
	}

	// Token: 0x02000092 RID: 146
	public class BaseAttackState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001021 RID: 4129 RVA: 0x00056F78 File Offset: 0x00055178
		public BaseAttackState() : base(global::AIState.Attack)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x00056F8C File Offset: 0x0005518C
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.attack = (entity as global::IAIAttack);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				Vector3 aimDirection = global::BaseAIBrain.BaseAttackState.GetAimDirection(brain.Navigator.transform.position, baseEntity.transform.position);
				brain.Navigator.SetFacingDirectionOverride(aimDirection);
				if (this.attack.CanAttack(baseEntity))
				{
					this.StartAttacking(baseEntity);
				}
				brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			}
		}

		// Token: 0x06001023 RID: 4131 RVA: 0x0005703C File Offset: 0x0005523C
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.ClearFacingDirectionOverride();
			brain.Navigator.Stop();
			this.StopAttacking();
		}

		// Token: 0x06001024 RID: 4132 RVA: 0x00057064 File Offset: 0x00055264
		private void StopAttacking()
		{
			this.attack.StopAttacking();
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x00057074 File Offset: 0x00055274
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (this.attack == null)
			{
				return global::StateStatus.Error;
			}
			if (baseEntity == null)
			{
				brain.Navigator.ClearFacingDirectionOverride();
				this.StopAttacking();
				return global::StateStatus.Finished;
			}
			if (brain.Senses.ignoreSafeZonePlayers)
			{
				global::BasePlayer basePlayer = baseEntity as global::BasePlayer;
				if (basePlayer != null && basePlayer.InSafeZone())
				{
					return global::StateStatus.Error;
				}
			}
			if (!brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0.25f, 0f))
			{
				return global::StateStatus.Error;
			}
			Vector3 aimDirection = global::BaseAIBrain.BaseAttackState.GetAimDirection(brain.Navigator.transform.position, baseEntity.transform.position);
			brain.Navigator.SetFacingDirectionOverride(aimDirection);
			if (this.attack.CanAttack(baseEntity))
			{
				this.StartAttacking(baseEntity);
			}
			else
			{
				this.StopAttacking();
			}
			return global::StateStatus.Running;
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x0005716C File Offset: 0x0005536C
		private static Vector3 GetAimDirection(Vector3 from, Vector3 target)
		{
			return Vector3Ex.Direction2D(target, from);
		}

		// Token: 0x06001027 RID: 4135 RVA: 0x00057178 File Offset: 0x00055378
		private void StartAttacking(global::BaseEntity entity)
		{
			this.attack.StartAttacking(entity);
		}

		// Token: 0x040003F6 RID: 1014
		private global::IAIAttack attack;
	}

	// Token: 0x02000093 RID: 147
	public class BaseBlindedState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001028 RID: 4136 RVA: 0x00057188 File Offset: 0x00055388
		public BaseBlindedState() : base(global::AIState.Blinded)
		{
		}
	}

	// Token: 0x02000094 RID: 148
	public class BaseChaseState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001029 RID: 4137 RVA: 0x00057194 File Offset: 0x00055394
		public BaseChaseState() : base(global::AIState.Chase)
		{
			base.AgrresiveState = true;
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x000571A4 File Offset: 0x000553A4
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			}
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x00057208 File Offset: 0x00055408
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x00057218 File Offset: 0x00055418
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0005722C File Offset: 0x0005542C
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				this.Stop();
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.SetDestination(baseEntity.transform.position, global::BaseNavigator.NavigationSpeed.Fast, 0.25f, 0f))
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}
	}

	// Token: 0x02000095 RID: 149
	public class BaseCooldownState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x0600102E RID: 4142 RVA: 0x000572AC File Offset: 0x000554AC
		public BaseCooldownState() : base(global::AIState.Cooldown)
		{
		}
	}

	// Token: 0x02000096 RID: 150
	public class BaseDismountedState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x0600102F RID: 4143 RVA: 0x000572B8 File Offset: 0x000554B8
		public BaseDismountedState() : base(global::AIState.Dismounted)
		{
		}
	}

	// Token: 0x02000097 RID: 151
	public class BaseFleeState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001030 RID: 4144 RVA: 0x000572C4 File Offset: 0x000554C4
		public BaseFleeState() : base(global::AIState.Flee)
		{
		}

		// Token: 0x06001031 RID: 4145 RVA: 0x000572DC File Offset: 0x000554DC
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity != null)
			{
				this.stopFleeDistance = UnityEngine.Random.Range(80f, 100f) + Mathf.Clamp(Vector3Ex.Distance2D(brain.Navigator.transform.position, baseEntity.transform.position), 0f, 50f);
			}
			this.FleeFrom(brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot), entity);
		}

		// Token: 0x06001032 RID: 4146 RVA: 0x00057388 File Offset: 0x00055588
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06001033 RID: 4147 RVA: 0x00057398 File Offset: 0x00055598
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06001034 RID: 4148 RVA: 0x000573AC File Offset: 0x000555AC
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				return global::StateStatus.Finished;
			}
			if (Vector3Ex.Distance2D(brain.Navigator.transform.position, baseEntity.transform.position) >= this.stopFleeDistance)
			{
				return global::StateStatus.Finished;
			}
			if ((brain.Navigator.UpdateIntervalElapsed(this.nextInterval) || !brain.Navigator.Moving) && !this.FleeFrom(baseEntity, entity))
			{
				return global::StateStatus.Error;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x06001035 RID: 4149 RVA: 0x0005744C File Offset: 0x0005564C
		private bool FleeFrom(global::BaseEntity fleeFromEntity, global::BaseEntity thisEntity)
		{
			if (thisEntity == null || fleeFromEntity == null)
			{
				return false;
			}
			this.nextInterval = UnityEngine.Random.Range(3f, 6f);
			Vector3 pos;
			if (!this.brain.PathFinder.GetBestFleePosition(this.brain.Navigator, this.brain.Senses, fleeFromEntity, this.brain.Events.Memory.Position.Get(4), 50f, 100f, out pos))
			{
				return false;
			}
			bool flag = this.brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Fast, 0f, 0f);
			if (!flag)
			{
				this.Stop();
			}
			return flag;
		}

		// Token: 0x040003F7 RID: 1015
		private float nextInterval = 2f;

		// Token: 0x040003F8 RID: 1016
		private float stopFleeDistance;
	}

	// Token: 0x02000098 RID: 152
	public class BaseFollowPathState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001036 RID: 4150 RVA: 0x000574FC File Offset: 0x000556FC
		public BaseFollowPathState() : base(global::AIState.FollowPath)
		{
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x00057508 File Offset: 0x00055708
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			brain.Navigator.SetBrakingEnabled(false);
			this.path = brain.Navigator.Path;
			if (this.path == null)
			{
				global::AIInformationZone forPoint = global::AIInformationZone.GetForPoint(entity.ServerPosition, true);
				if (forPoint == null)
				{
					return;
				}
				this.path = forPoint.GetNearestPath(entity.ServerPosition);
				if (this.path == null)
				{
					return;
				}
			}
			this.currentNodeIndex = this.path.FindNearestPointIndex(entity.ServerPosition);
			this.currentTargetPoint = this.path.FindNearestPoint(entity.ServerPosition);
			if (this.currentTargetPoint == null)
			{
				return;
			}
			this.status = global::StateStatus.Running;
			this.currentWaitTime = 0f;
			brain.Navigator.SetDestination(this.currentTargetPoint.transform.position, global::BaseNavigator.NavigationSpeed.Slow, 0f, 0f);
		}

		// Token: 0x06001038 RID: 4152 RVA: 0x00057600 File Offset: 0x00055800
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			brain.Navigator.ClearFacingDirectionOverride();
			brain.Navigator.SetBrakingEnabled(true);
		}

		// Token: 0x06001039 RID: 4153 RVA: 0x00057624 File Offset: 0x00055824
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			if (this.status == global::StateStatus.Error)
			{
				return this.status;
			}
			if (!brain.Navigator.Moving)
			{
				if (this.currentWaitTime <= 0f && this.currentTargetPoint.HasLookAtPoints())
				{
					Transform randomLookAtPoint = this.currentTargetPoint.GetRandomLookAtPoint();
					if (randomLookAtPoint != null)
					{
						brain.Navigator.SetFacingDirectionOverride(Vector3Ex.Direction2D(randomLookAtPoint.transform.position, entity.ServerPosition));
					}
				}
				if (this.currentTargetPoint.WaitTime > 0f)
				{
					this.currentWaitTime += delta;
				}
				if (this.currentTargetPoint.WaitTime <= 0f || this.currentWaitTime >= this.currentTargetPoint.WaitTime)
				{
					brain.Navigator.ClearFacingDirectionOverride();
					this.currentWaitTime = 0f;
					int num = this.currentNodeIndex;
					this.currentNodeIndex = this.path.GetNextPointIndex(this.currentNodeIndex, ref this.pathDirection);
					this.currentTargetPoint = this.path.GetPointAtIndex(this.currentNodeIndex);
					if ((!(this.currentTargetPoint != null) || this.currentNodeIndex != num) && (this.currentTargetPoint == null || !brain.Navigator.SetDestination(this.currentTargetPoint.transform.position, global::BaseNavigator.NavigationSpeed.Slow, 0f, 0f)))
					{
						return global::StateStatus.Error;
					}
				}
			}
			else if (this.currentTargetPoint != null)
			{
				brain.Navigator.SetDestination(this.currentTargetPoint.transform.position, global::BaseNavigator.NavigationSpeed.Slow, 1f, 0f);
			}
			return global::StateStatus.Running;
		}

		// Token: 0x040003F9 RID: 1017
		private global::AIMovePointPath path;

		// Token: 0x040003FA RID: 1018
		private global::StateStatus status;

		// Token: 0x040003FB RID: 1019
		private global::AIMovePoint currentTargetPoint;

		// Token: 0x040003FC RID: 1020
		private float currentWaitTime;

		// Token: 0x040003FD RID: 1021
		private global::AIMovePointPath.PathDirection pathDirection;

		// Token: 0x040003FE RID: 1022
		private int currentNodeIndex;
	}

	// Token: 0x02000099 RID: 153
	public class BaseIdleState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x0600103A RID: 4154 RVA: 0x000577CC File Offset: 0x000559CC
		public BaseIdleState() : base(global::AIState.Idle)
		{
		}
	}

	// Token: 0x0200009A RID: 154
	public class BaseMountedState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x0600103B RID: 4155 RVA: 0x000577D8 File Offset: 0x000559D8
		public BaseMountedState() : base(global::AIState.Mounted)
		{
		}

		// Token: 0x0600103C RID: 4156 RVA: 0x000577E4 File Offset: 0x000559E4
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			brain.Navigator.Stop();
		}
	}

	// Token: 0x0200009B RID: 155
	public class BaseMoveTorwardsState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x0600103D RID: 4157 RVA: 0x000577FC File Offset: 0x000559FC
		public BaseMoveTorwardsState() : base(global::AIState.MoveTowards)
		{
		}

		// Token: 0x0600103E RID: 4158 RVA: 0x00057808 File Offset: 0x00055A08
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x0600103F RID: 4159 RVA: 0x00057818 File Offset: 0x00055A18
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06001040 RID: 4160 RVA: 0x0005782C File Offset: 0x00055A2C
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			global::BaseEntity baseEntity = brain.Events.Memory.Entity.Get(brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				this.Stop();
				return global::StateStatus.Error;
			}
			this.FaceTarget();
			if (!brain.Navigator.SetDestination(baseEntity.transform.position, brain.Navigator.MoveTowardsSpeed, 0.25f, 0f))
			{
				return global::StateStatus.Error;
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x06001041 RID: 4161 RVA: 0x000578BC File Offset: 0x00055ABC
		private void FaceTarget()
		{
			if (!this.brain.Navigator.FaceMoveTowardsTarget)
			{
				return;
			}
			global::BaseEntity baseEntity = this.brain.Events.Memory.Entity.Get(this.brain.Events.CurrentInputMemorySlot);
			if (baseEntity == null)
			{
				this.brain.Navigator.ClearFacingDirectionOverride();
				return;
			}
			if (Vector3.Distance(baseEntity.transform.position, this.brain.transform.position) <= 1.5f)
			{
				this.brain.Navigator.SetFacingDirectionEntity(baseEntity);
			}
		}
	}

	// Token: 0x0200009C RID: 156
	public class BaseNavigateHomeState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001042 RID: 4162 RVA: 0x0005795C File Offset: 0x00055B5C
		public BaseNavigateHomeState() : base(global::AIState.NavigateHome)
		{
		}

		// Token: 0x06001043 RID: 4163 RVA: 0x00057968 File Offset: 0x00055B68
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			Vector3 pos = brain.Events.Memory.Position.Get(4);
			this.status = global::StateStatus.Running;
			if (!brain.Navigator.SetDestination(pos, global::BaseNavigator.NavigationSpeed.Normal, 0f, 0f))
			{
				this.status = global::StateStatus.Error;
			}
		}

		// Token: 0x06001044 RID: 4164 RVA: 0x000579BC File Offset: 0x00055BBC
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			this.Stop();
		}

		// Token: 0x06001045 RID: 4165 RVA: 0x000579CC File Offset: 0x00055BCC
		private void Stop()
		{
			this.brain.Navigator.Stop();
		}

		// Token: 0x06001046 RID: 4166 RVA: 0x000579E0 File Offset: 0x00055BE0
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			if (this.status == global::StateStatus.Error)
			{
				return this.status;
			}
			if (!brain.Navigator.Moving)
			{
				return global::StateStatus.Finished;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x040003FF RID: 1023
		private global::StateStatus status;
	}

	// Token: 0x0200009D RID: 157
	public class BasePatrolState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001047 RID: 4167 RVA: 0x00057A0C File Offset: 0x00055C0C
		public BasePatrolState() : base(global::AIState.Patrol)
		{
		}
	}

	// Token: 0x0200009E RID: 158
	public class BaseRoamState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001048 RID: 4168 RVA: 0x00057A18 File Offset: 0x00055C18
		public BaseRoamState() : base(global::AIState.Roam)
		{
		}

		// Token: 0x06001049 RID: 4169 RVA: 0x00057A2C File Offset: 0x00055C2C
		public override float GetWeight()
		{
			return 0f;
		}

		// Token: 0x0600104A RID: 4170 RVA: 0x00057A34 File Offset: 0x00055C34
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.nextRoamPositionTime = -1f;
			this.lastDestinationTime = UnityEngine.Time.time;
		}

		// Token: 0x0600104B RID: 4171 RVA: 0x00057A54 File Offset: 0x00055C54
		public virtual Vector3 GetDestination()
		{
			return Vector3.zero;
		}

		// Token: 0x0600104C RID: 4172 RVA: 0x00057A5C File Offset: 0x00055C5C
		public virtual Vector3 GetForwardDirection()
		{
			return Vector3.forward;
		}

		// Token: 0x0600104D RID: 4173 RVA: 0x00057A64 File Offset: 0x00055C64
		public virtual void SetDestination(Vector3 destination)
		{
		}

		// Token: 0x0600104E RID: 4174 RVA: 0x00057A68 File Offset: 0x00055C68
		public override void DrawGizmos()
		{
			base.DrawGizmos();
			this.brain.PathFinder.DebugDraw();
		}

		// Token: 0x0600104F RID: 4175 RVA: 0x00057A80 File Offset: 0x00055C80
		public virtual Vector3 GetRoamAnchorPosition()
		{
			if (this.brain.Navigator.MaxRoamDistanceFromHome > -1f)
			{
				return this.brain.Events.Memory.Position.Get(4);
			}
			return this.brain.GetBaseEntity().transform.position;
		}

		// Token: 0x06001050 RID: 4176 RVA: 0x00057AD8 File Offset: 0x00055CD8
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			bool flag = UnityEngine.Time.time - this.lastDestinationTime > 25f;
			if ((Vector3.Distance(this.GetDestination(), entity.transform.position) < 2f || flag) && this.nextRoamPositionTime == -1f)
			{
				this.nextRoamPositionTime = UnityEngine.Time.time + UnityEngine.Random.Range(5f, 10f);
			}
			if (this.nextRoamPositionTime != -1f && UnityEngine.Time.time > this.nextRoamPositionTime)
			{
				global::AIMovePoint bestRoamPoint = brain.PathFinder.GetBestRoamPoint(this.GetRoamAnchorPosition(), entity.ServerPosition, this.GetForwardDirection(), brain.Navigator.MaxRoamDistanceFromHome, brain.Navigator.BestRoamPointMaxDistance);
				if (bestRoamPoint)
				{
					float num = Vector3.Distance(bestRoamPoint.transform.position, entity.transform.position) / 1.5f;
					bestRoamPoint.SetUsedBy(entity, num + 11f);
				}
				this.lastDestinationTime = UnityEngine.Time.time;
				Vector3 insideUnitSphere = UnityEngine.Random.insideUnitSphere;
				insideUnitSphere.y = 0f;
				insideUnitSphere.Normalize();
				Vector3 destination = (bestRoamPoint == null) ? entity.transform.position : (bestRoamPoint.transform.position + insideUnitSphere * bestRoamPoint.radius);
				this.SetDestination(destination);
				this.nextRoamPositionTime = -1f;
			}
			return global::StateStatus.Running;
		}

		// Token: 0x04000400 RID: 1024
		private float nextRoamPositionTime = -1f;

		// Token: 0x04000401 RID: 1025
		private float lastDestinationTime;
	}

	// Token: 0x0200009F RID: 159
	public class BaseSleepState : global::BaseAIBrain.BasicAIState
	{
		// Token: 0x06001051 RID: 4177 RVA: 0x00057C44 File Offset: 0x00055E44
		public BaseSleepState() : base(global::AIState.Sleep)
		{
		}

		// Token: 0x06001052 RID: 4178 RVA: 0x00057C58 File Offset: 0x00055E58
		public override void StateEnter(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateEnter(brain, entity);
			this.status = global::StateStatus.Error;
			global::IAISleep iaisleep = entity as global::IAISleep;
			if (iaisleep == null)
			{
				return;
			}
			iaisleep.StartSleeping();
			this.status = global::StateStatus.Running;
		}

		// Token: 0x06001053 RID: 4179 RVA: 0x00057C8C File Offset: 0x00055E8C
		public override void StateLeave(global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateLeave(brain, entity);
			global::IAISleep iaisleep = entity as global::IAISleep;
			if (iaisleep == null)
			{
				return;
			}
			iaisleep.StopSleeping();
		}

		// Token: 0x06001054 RID: 4180 RVA: 0x00057CB4 File Offset: 0x00055EB4
		public override global::StateStatus StateThink(float delta, global::BaseAIBrain brain, global::BaseEntity entity)
		{
			base.StateThink(delta, brain, entity);
			return this.status;
		}

		// Token: 0x04000402 RID: 1026
		private global::StateStatus status = global::StateStatus.Error;
	}
}
