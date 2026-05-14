using System;
using Facepunch;
using ProtoBuf;
using UnityEngine;

// Token: 0x02000A33 RID: 2611
public class SlidingProgressDoor : global::ProgressDoor
{
	// Token: 0x060052DA RID: 21210 RVA: 0x001DA29C File Offset: 0x001D849C
	public override void Spawn()
	{
		base.Spawn();
		base.InvokeRepeating(new Action(this.ServerUpdate), 0f, 0.1f);
		if (this.vehiclePhysBox != null)
		{
			this.vehiclePhysBox.gameObject.SetActive(false);
		}
	}

	// Token: 0x060052DB RID: 21211 RVA: 0x001DA2EC File Offset: 0x001D84EC
	public override void NoEnergy()
	{
		base.NoEnergy();
	}

	// Token: 0x060052DC RID: 21212 RVA: 0x001DA2F4 File Offset: 0x001D84F4
	public override void AddEnergy(float amount)
	{
		this.lastEnergyTime = Time.time;
		base.AddEnergy(amount);
	}

	// Token: 0x060052DD RID: 21213 RVA: 0x001DA308 File Offset: 0x001D8508
	public override bool ShouldUseCastNoClipChecks()
	{
		return true;
	}

	// Token: 0x060052DE RID: 21214 RVA: 0x001DA30C File Offset: 0x001D850C
	public void ServerUpdate()
	{
		if (base.isServer)
		{
			if (this.lastServerUpdateTime == 0f)
			{
				this.lastServerUpdateTime = Time.realtimeSinceStartup;
			}
			float num = Time.realtimeSinceStartup - this.lastServerUpdateTime;
			this.lastServerUpdateTime = Time.realtimeSinceStartup;
			if (Time.time > this.lastEnergyTime + 0.333f)
			{
				float b = this.energyForOpen * num / this.secondsToClose;
				float num2 = Mathf.Min(this.storedEnergy, b);
				if (this.vehiclePhysBox != null)
				{
					this.vehiclePhysBox.gameObject.SetActive(num2 > 0f && this.storedEnergy > 0f);
					if (this.vehiclePhysBox.gameObject.activeSelf && this.vehiclePhysBox.ContentsCount > 0)
					{
						num2 = 0f;
					}
				}
				this.storedEnergy -= num2;
				this.storedEnergy = Mathf.Clamp(this.storedEnergy, 0f, this.energyForOpen);
				if (num2 > 0f)
				{
					foreach (global::IOEntity.IOSlot ioslot in this.outputs)
					{
						if (ioslot.connectedTo.Get(true) != null)
						{
							ioslot.connectedTo.Get(true).IOInput(this, this.ioType, -num2, ioslot.connectedToSlot);
						}
					}
				}
			}
			this.UpdateProgress();
		}
	}

	// Token: 0x060052DF RID: 21215 RVA: 0x001DA474 File Offset: 0x001D8674
	public override void UpdateProgress()
	{
		Vector3 localPosition = this.doorObject.transform.localPosition;
		float t = this.storedEnergy / this.energyForOpen;
		Vector3 vector = Vector3.Lerp(this.closedPosition, this.openPosition, t);
		this.doorObject.transform.localPosition = vector;
		if (base.isServer)
		{
			bool flag = Vector3.Distance(localPosition, vector) > 0.01f;
			base.SetFlag(global::BaseEntity.Flags.Reserved1, flag, false, true);
			if (flag)
			{
				base.SendNetworkUpdate(global::BasePlayer.NetworkQueue.Update);
			}
		}
	}

	// Token: 0x060052E0 RID: 21216 RVA: 0x001DA4F4 File Offset: 0x001D86F4
	public override void Load(global::BaseNetworkable.LoadInfo info)
	{
		base.Load(info);
		ProtoBuf.SphereEntity sphereEntity = info.msg.sphereEntity;
	}

	// Token: 0x060052E1 RID: 21217 RVA: 0x001DA50C File Offset: 0x001D870C
	public override void Save(global::BaseNetworkable.SaveInfo info)
	{
		base.Save(info);
		info.msg.sphereEntity = Pool.Get<ProtoBuf.SphereEntity>();
		info.msg.sphereEntity.radius = this.storedEnergy;
	}

	// Token: 0x040040D3 RID: 16595
	public Vector3 openPosition;

	// Token: 0x040040D4 RID: 16596
	public Vector3 closedPosition;

	// Token: 0x040040D5 RID: 16597
	public GameObject doorObject;

	// Token: 0x040040D6 RID: 16598
	public global::TriggerVehiclePush vehiclePhysBox;

	// Token: 0x040040D7 RID: 16599
	private float lastEnergyTime;

	// Token: 0x040040D8 RID: 16600
	private float lastServerUpdateTime;
}
