using System;
using Oxide.Core;
using UnityEngine;

// Token: 0x020004D6 RID: 1238
public class ScientistNPC : global::HumanNPC, global::IAIMounted
{
	// Token: 0x17000429 RID: 1065
	// (get) Token: 0x06003AF6 RID: 15094 RVA: 0x0016B7F4 File Offset: 0x001699F4
	public override string displayName
	{
		get
		{
			return global::ScientistNPC.ScientistName.translated;
		}
	}

	// Token: 0x06003AF7 RID: 15095 RVA: 0x0016B800 File Offset: 0x00169A00
	public void SetChatterType(global::ScientistNPC.RadioChatterType newType)
	{
		if (newType == this.radioChatterType)
		{
			return;
		}
		if (newType == global::ScientistNPC.RadioChatterType.Idle)
		{
			this.QueueRadioChatter();
			return;
		}
		base.CancelInvoke(new Action(this.PlayRadioChatter));
	}

	// Token: 0x06003AF8 RID: 15096 RVA: 0x0016B82C File Offset: 0x00169A2C
	public override void ServerInit()
	{
		base.ServerInit();
		this.SetChatterType(global::ScientistNPC.RadioChatterType.Idle);
		base.InvokeRandomized(new Action(this.IdleCheck), 0f, 20f, 1f);
	}

	// Token: 0x06003AF9 RID: 15097 RVA: 0x0016B85C File Offset: 0x00169A5C
	public void IdleCheck()
	{
		if (Time.time > this.lastAlertedTime + 20f)
		{
			this.SetChatterType(global::ScientistNPC.RadioChatterType.Idle);
		}
	}

	// Token: 0x06003AFA RID: 15098 RVA: 0x0016B878 File Offset: 0x00169A78
	public void QueueRadioChatter()
	{
		if (!this.IsAlive() || base.IsDestroyed)
		{
			return;
		}
		base.Invoke(new Action(this.PlayRadioChatter), UnityEngine.Random.Range(this.IdleChatterRepeatRange.x, this.IdleChatterRepeatRange.y));
	}

	// Token: 0x06003AFB RID: 15099 RVA: 0x0016B8B8 File Offset: 0x00169AB8
	public override bool ShotTest(float targetDist)
	{
		bool result = base.ShotTest(targetDist);
		if (Time.time - this.lastGunShotTime < 5f)
		{
			this.Alert();
		}
		return result;
	}

	// Token: 0x06003AFC RID: 15100 RVA: 0x0016B8DC File Offset: 0x00169ADC
	public void Alert()
	{
		if (Interface.CallHook("OnNpcAlert", this) != null)
		{
			return;
		}
		this.lastAlertedTime = Time.time;
		this.SetChatterType(global::ScientistNPC.RadioChatterType.Alert);
	}

	// Token: 0x06003AFD RID: 15101 RVA: 0x0016B900 File Offset: 0x00169B00
	public override void OnAttacked(global::HitInfo info)
	{
		base.OnAttacked(info);
		this.Alert();
	}

	// Token: 0x06003AFE RID: 15102 RVA: 0x0016B910 File Offset: 0x00169B10
	public override void OnDied(global::HitInfo info)
	{
		base.OnDied(info);
		this.SetChatterType(global::ScientistNPC.RadioChatterType.NONE);
		if (this.DeathEffects.Length != 0)
		{
			global::Effect.server.Run(this.DeathEffects[UnityEngine.Random.Range(0, this.DeathEffects.Length)].resourcePath, this.ServerPosition, Vector3.up, null, false, null, 0, global::Effect.Type.Generic);
		}
		if (info != null && info.InitiatorPlayer != null && !info.InitiatorPlayer.IsNpc)
		{
			info.InitiatorPlayer.stats.Add(this.deathStatName, 1, (global::Stats)5);
		}
	}

	// Token: 0x06003AFF RID: 15103 RVA: 0x0016B99C File Offset: 0x00169B9C
	public void PlayRadioChatter()
	{
		if (this.RadioChatterEffects.Length == 0)
		{
			return;
		}
		if (base.IsDestroyed || base.transform == null)
		{
			base.CancelInvoke(new Action(this.PlayRadioChatter));
			return;
		}
		if (Interface.CallHook("OnNpcRadioChatter", this) != null)
		{
			return;
		}
		global::Effect.server.Run(this.RadioChatterEffects[UnityEngine.Random.Range(0, this.RadioChatterEffects.Length)].resourcePath, this, global::StringPool.Get("head"), Vector3.zero, Vector3.zero, null, false, null, 0, global::Effect.Type.Generic);
		this.QueueRadioChatter();
	}

	// Token: 0x06003B00 RID: 15104 RVA: 0x0016BA2C File Offset: 0x00169C2C
	public override void EquipWeapon(bool skipDeployDelay = false)
	{
		base.EquipWeapon(skipDeployDelay);
		global::HeldEntity heldEntity = base.GetHeldEntity();
		if (heldEntity != null)
		{
			global::Item item = heldEntity.GetItem();
			if (item != null && item.contents != null)
			{
				if (Interface.CallHook("OnNpcEquipWeapon", this, item) != null)
				{
					return;
				}
				if (UnityEngine.Random.Range(0, 3) == 0)
				{
					global::Item item2 = global::ItemManager.CreateByName("weapon.mod.flashlight", 1, 0UL);
					if (!item2.MoveToContainer(item.contents, -1, true, false, null, true))
					{
						item2.Remove(0f);
						return;
					}
					this.lightsOn = false;
					base.InvokeRandomized(new Action(base.LightCheck), 0f, 30f, 5f);
					base.LightCheck();
					return;
				}
				else
				{
					global::Item item3 = global::ItemManager.CreateByName("weapon.mod.lasersight", 1, 0UL);
					if (!item3.MoveToContainer(item.contents, -1, true, false, null, true))
					{
						item3.Remove(0f);
					}
					base.LightToggle(true);
					this.lightsOn = true;
				}
			}
		}
	}

	// Token: 0x06003B01 RID: 15105 RVA: 0x0016BB1C File Offset: 0x00169D1C
	public bool IsMounted()
	{
		return base.isMounted;
	}

	// Token: 0x04002669 RID: 9833
	public global::GameObjectRef[] RadioChatterEffects;

	// Token: 0x0400266A RID: 9834
	public global::GameObjectRef[] DeathEffects;

	// Token: 0x0400266B RID: 9835
	public string deathStatName = "kill_scientist";

	// Token: 0x0400266C RID: 9836
	public static readonly Translate.Phrase ScientistName = new Translate.Phrase("npc_scientist", "Scientist");

	// Token: 0x0400266D RID: 9837
	public Vector2 IdleChatterRepeatRange = new Vector2(10f, 15f);

	// Token: 0x0400266E RID: 9838
	public global::ScientistNPC.RadioChatterType radioChatterType;

	// Token: 0x0400266F RID: 9839
	public float lastAlertedTime = -100f;

	// Token: 0x020004D7 RID: 1239
	public enum RadioChatterType
	{
		// Token: 0x04002671 RID: 9841
		NONE,
		// Token: 0x04002672 RID: 9842
		Idle,
		// Token: 0x04002673 RID: 9843
		Alert
	}
}
