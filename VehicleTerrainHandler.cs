using System;
using UnityEngine;

// Token: 0x02000A02 RID: 2562
public class VehicleTerrainHandler
{
	// Token: 0x17000656 RID: 1622
	// (get) Token: 0x060051DE RID: 20958 RVA: 0x001D6864 File Offset: 0x001D4A64
	public bool IsOnSnowOrIce
	{
		get
		{
			return this.OnSurface == global::VehicleTerrainHandler.Surface.Snow || this.OnSurface == global::VehicleTerrainHandler.Surface.Ice;
		}
	}

	// Token: 0x060051DF RID: 20959 RVA: 0x001D687C File Offset: 0x001D4A7C
	public VehicleTerrainHandler(global::BaseVehicle vehicle)
	{
		this.vehicle = vehicle;
	}

	// Token: 0x060051E0 RID: 20960 RVA: 0x001D68D8 File Offset: 0x001D4AD8
	public void FixedUpdate()
	{
		if (!this.vehicle.IsStationary() && this.timeSinceTerrainCheck > 0.25f)
		{
			this.DoTerrainCheck();
		}
	}

	// Token: 0x060051E1 RID: 20961 RVA: 0x001D6900 File Offset: 0x001D4B00
	private void DoTerrainCheck()
	{
		this.timeSinceTerrainCheck = UnityEngine.Random.Range(-0.025f, 0.025f);
		Transform transform = this.vehicle.transform;
		RaycastHit raycastHit;
		if (Physics.Raycast(transform.position + transform.up * 0.5f, -transform.up, out raycastHit, this.RayLength, 161546241, QueryTriggerInteraction.Ignore))
		{
			this.CurGroundPhysicsMatName = raycastHit.collider.GetMaterialAt(raycastHit.point).GetNameLower();
			if (this.GetOnRoad(this.CurGroundPhysicsMatName))
			{
				this.OnSurface = global::VehicleTerrainHandler.Surface.Road;
			}
			else if (this.CurGroundPhysicsMatName == "snow")
			{
				if (raycastHit.collider.CompareTag("TreatSnowAsIce"))
				{
					this.OnSurface = global::VehicleTerrainHandler.Surface.Ice;
				}
				else
				{
					this.OnSurface = global::VehicleTerrainHandler.Surface.Snow;
				}
			}
			else if (this.CurGroundPhysicsMatName == "sand")
			{
				this.OnSurface = global::VehicleTerrainHandler.Surface.Sand;
			}
			else if (this.CurGroundPhysicsMatName.Contains("zero friction"))
			{
				this.OnSurface = global::VehicleTerrainHandler.Surface.Frictionless;
			}
			else
			{
				this.OnSurface = global::VehicleTerrainHandler.Surface.Default;
			}
			this.IsGrounded = true;
			return;
		}
		this.CurGroundPhysicsMatName = "concrete";
		this.OnSurface = global::VehicleTerrainHandler.Surface.Default;
		this.IsGrounded = false;
	}

	// Token: 0x060051E2 RID: 20962 RVA: 0x001D6A3C File Offset: 0x001D4C3C
	private bool GetOnRoad(string physicMat)
	{
		for (int i = 0; i < this.TerrainRoad.Length; i++)
		{
			if (this.TerrainRoad[i] == physicMat)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x04004020 RID: 16416
	public string CurGroundPhysicsMatName;

	// Token: 0x04004021 RID: 16417
	public global::VehicleTerrainHandler.Surface OnSurface;

	// Token: 0x04004022 RID: 16418
	public bool IsGrounded;

	// Token: 0x04004023 RID: 16419
	public float RayLength = 1.5f;

	// Token: 0x04004024 RID: 16420
	private readonly string[] TerrainRoad = new string[]
	{
		"rock",
		"concrete",
		"gravel",
		"metal",
		"path"
	};

	// Token: 0x04004025 RID: 16421
	private const float SECONDS_BETWEEN_TERRAIN_SAMPLE = 0.25f;

	// Token: 0x04004026 RID: 16422
	private TimeSince timeSinceTerrainCheck;

	// Token: 0x04004027 RID: 16423
	private readonly global::BaseVehicle vehicle;

	// Token: 0x02000A03 RID: 2563
	public enum Surface
	{
		// Token: 0x04004029 RID: 16425
		Default,
		// Token: 0x0400402A RID: 16426
		Road,
		// Token: 0x0400402B RID: 16427
		Snow,
		// Token: 0x0400402C RID: 16428
		Ice,
		// Token: 0x0400402D RID: 16429
		Sand,
		// Token: 0x0400402E RID: 16430
		Frictionless
	}
}
