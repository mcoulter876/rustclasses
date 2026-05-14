using System;
using Facepunch;
using ProtoBuf;
using Rust.UI;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000AAE RID: 2734
public class GameModeCapturePoint : global::BaseEntity
{
	// Token: 0x0600550F RID: 21775 RVA: 0x001E4AC4 File Offset: 0x001E2CC4
	public bool IsContested()
	{
		return base.HasFlag(global::BaseEntity.Flags.Busy);
	}

	// Token: 0x06005510 RID: 21776 RVA: 0x001E4AD4 File Offset: 0x001E2CD4
	public override void ServerInit()
	{
		base.ServerInit();
		base.InvokeRepeating(new Action(this.AssignPoints), 0f, 1f);
	}

	// Token: 0x06005511 RID: 21777 RVA: 0x001E4AF8 File Offset: 0x001E2CF8
	public void Update()
	{
		if (base.isClient)
		{
			return;
		}
		this.UpdateCaptureAmount();
	}

	// Token: 0x06005512 RID: 21778 RVA: 0x001E4B0C File Offset: 0x001E2D0C
	public void AssignPoints()
	{
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode == null)
		{
			return;
		}
		if (!activeGameMode.IsMatchActive())
		{
			return;
		}
		if (activeGameMode.IsTeamGame())
		{
			if (this.captureTeam != -1 && this.captureFraction == 1f)
			{
				activeGameMode.ModifyTeamScore(this.captureTeam, this.scorePerSecond);
				return;
			}
		}
		else if (this.capturedPlayer.IsValid(true))
		{
			activeGameMode.ModifyPlayerGameScore(this.capturedPlayer.Get(true).GetComponent<global::BasePlayer>(), "score", this.scorePerSecond);
		}
	}

	// Token: 0x06005513 RID: 21779 RVA: 0x001E4B94 File Offset: 0x001E2D94
	public void DoCaptureEffect()
	{
		global::Effect.server.Run(this.progressCompleteEffect.resourcePath, this.computerPoint.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
	}

	// Token: 0x06005514 RID: 21780 RVA: 0x001E4BCC File Offset: 0x001E2DCC
	public void DoProgressEffect()
	{
		if (Time.time < this.nextBeepTime)
		{
			return;
		}
		global::Effect.server.Run(this.progressBeepEffect.resourcePath, this.computerPoint.position, default(Vector3), null, false, null, 0, global::Effect.Type.Generic);
		this.nextBeepTime = Time.time + 0.5f;
	}

	// Token: 0x06005515 RID: 21781 RVA: 0x001E4C24 File Offset: 0x001E2E24
	public void UpdateCaptureAmount()
	{
		if (base.isClient)
		{
			return;
		}
		float num = this.captureFraction;
		global::BaseGameMode activeGameMode = global::BaseGameMode.GetActiveGameMode(true);
		if (activeGameMode == null)
		{
			return;
		}
		if (this.captureTrigger.entityContents == null)
		{
			base.SetFlag(global::BaseEntity.Flags.Busy, false, false, false);
			return;
		}
		if (!activeGameMode.IsMatchActive())
		{
			return;
		}
		if (activeGameMode.IsTeamGame())
		{
			int[] array = new int[activeGameMode.GetNumTeams()];
			foreach (global::BaseEntity baseEntity in this.captureTrigger.entityContents)
			{
				if (!(baseEntity == null) && !baseEntity.isClient)
				{
					global::BasePlayer component = baseEntity.GetComponent<global::BasePlayer>();
					if (!(component == null) && component.IsAlive() && !component.IsNpc && component.gamemodeteam != -1)
					{
						array[component.gamemodeteam]++;
					}
				}
			}
			int num2 = 0;
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] > 0)
				{
					num2++;
				}
			}
			if (num2 < 2)
			{
				int num3 = -1;
				int num4 = 0;
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j] > num4)
					{
						num4 = array[j];
						num3 = j;
					}
				}
				if (this.captureTeam == -1 && this.captureFraction == 0f)
				{
					this.capturingTeam = num3;
				}
				if (this.captureFraction > 0f && num3 != this.captureTeam && num3 != this.capturingTeam)
				{
					this.captureFraction = Mathf.Clamp01(this.captureFraction - Time.deltaTime / this.timeToCapture);
					if (this.captureFraction == 0f)
					{
						this.captureTeam = -1;
					}
				}
				else if (this.captureTeam == -1 && this.captureFraction < 1f && this.capturingTeam == num3)
				{
					this.DoProgressEffect();
					this.captureFraction = Mathf.Clamp01(this.captureFraction + Time.deltaTime / this.timeToCapture);
					if (this.captureFraction == 1f)
					{
						this.DoCaptureEffect();
						this.captureTeam = num3;
					}
				}
			}
			base.SetFlag(global::BaseEntity.Flags.Busy, num2 > 1, false, true);
		}
		else
		{
			if (!this.capturingPlayer.IsValid(true) && !this.capturedPlayer.IsValid(true))
			{
				this.captureFraction = 0f;
			}
			if (this.captureTrigger.entityContents.Count == 0)
			{
				this.capturingPlayer.Set(null);
			}
			if (this.captureTrigger.entityContents.Count == 1)
			{
				foreach (global::BaseEntity baseEntity2 in this.captureTrigger.entityContents)
				{
					global::BasePlayer component2 = baseEntity2.GetComponent<global::BasePlayer>();
					if (!(component2 == null))
					{
						if (!this.capturedPlayer.IsValid(true) && this.captureFraction == 0f)
						{
							this.capturingPlayer.Set(component2);
						}
						if (this.captureFraction > 0f && component2 != this.capturedPlayer.Get(true) && component2 != this.capturingPlayer.Get(true))
						{
							this.captureFraction = Mathf.Clamp01(this.captureFraction - Time.deltaTime / this.timeToCapture);
							if (this.captureFraction == 0f)
							{
								this.capturedPlayer.Set(null);
								break;
							}
							break;
						}
						else
						{
							if (this.capturedPlayer.Get(true) || this.captureFraction >= 1f || !(this.capturingPlayer.Get(true) == component2))
							{
								break;
							}
							this.DoProgressEffect();
							this.captureFraction = Mathf.Clamp01(this.captureFraction + Time.deltaTime / this.timeToCapture);
							if (this.captureFraction == 1f)
							{
								this.DoCaptureEffect();
								this.capturedPlayer.Set(component2);
								break;
							}
							break;
						}
					}
				}
			}
			base.SetFlag(global::BaseEntity.Flags.Busy, this.captureTrigger.entityContents.Count > 1, false, true);
		}
		if (num != this.captureFraction)
		{
			base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
		}
	}

	// Token: 0x06005516 RID: 21782 RVA: 0x001E5078 File Offset: 0x001E3278
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.ioEntity = Pool.Get<ProtoBuf.IOEntity>();
		info.msg.ioEntity.genericFloat1 = this.captureFraction;
		info.msg.ioEntity.genericInt1 = this.captureTeam;
		info.msg.ioEntity.genericInt2 = this.capturingTeam;
		info.msg.ioEntity.genericEntRef1 = this.capturedPlayer.uid;
		info.msg.ioEntity.genericEntRef2 = this.capturingPlayer.uid;
	}

	// Token: 0x040042DC RID: 17116
	public global::CapturePointTrigger captureTrigger;

	// Token: 0x040042DD RID: 17117
	public float timeToCapture = 3f;

	// Token: 0x040042DE RID: 17118
	public int scorePerSecond = 1;

	// Token: 0x040042DF RID: 17119
	public string scoreName = "score";

	// Token: 0x040042E0 RID: 17120
	private float captureFraction;

	// Token: 0x040042E1 RID: 17121
	private int captureTeam = -1;

	// Token: 0x040042E2 RID: 17122
	private int capturingTeam = -1;

	// Token: 0x040042E3 RID: 17123
	public global::EntityRef capturingPlayer;

	// Token: 0x040042E4 RID: 17124
	public global::EntityRef capturedPlayer;

	// Token: 0x040042E5 RID: 17125
	public const global::BaseEntity.Flags Flag_Contested = global::BaseEntity.Flags.Busy;

	// Token: 0x040042E6 RID: 17126
	public RustText capturePointText;

	// Token: 0x040042E7 RID: 17127
	public RustText captureOwnerName;

	// Token: 0x040042E8 RID: 17128
	public Image captureProgressImage;

	// Token: 0x040042E9 RID: 17129
	public global::GameObjectRef progressBeepEffect;

	// Token: 0x040042EA RID: 17130
	public global::GameObjectRef progressCompleteEffect;

	// Token: 0x040042EB RID: 17131
	public Transform computerPoint;

	// Token: 0x040042EC RID: 17132
	private float nextBeepTime;
}
