using System;
using UnityEngine;

// Token: 0x02000898 RID: 2200
public class m2bradleyAnimator : MonoBehaviour
{
	// Token: 0x06004A6B RID: 19051 RVA: 0x001B2280 File Offset: 0x001B0480
	private void Start()
	{
		this.mainRigidbody = base.GetComponent<Rigidbody>();
		for (int i = 0; i < this.ShocksBones.Length; i++)
		{
			this.vecShocksOffsetPosition[i] = this.ShocksBones[i].localPosition;
		}
	}

	// Token: 0x06004A6C RID: 19052 RVA: 0x001B22C8 File Offset: 0x001B04C8
	private void Update()
	{
		this.TrackTurret();
		this.TrackSpotLight();
		this.TrackSideGuns();
		this.AnimateWheelsTreads();
		this.AdjustShocksHeight();
		this.m2Animator.SetBool("rocketpods", this.rocketsOpen);
	}

	// Token: 0x06004A6D RID: 19053 RVA: 0x001B2300 File Offset: 0x001B0500
	private void AnimateWheelsTreads()
	{
		float num = 0f;
		if (this.mainRigidbody != null)
		{
			num = Vector3.Dot(this.mainRigidbody.velocity, base.transform.forward);
		}
		float x = Time.time * -1f * num * this.treadConstant % 1f;
		this.treadLeftMaterial.SetTextureOffset("_MainTex", new Vector2(x, 0f));
		this.treadLeftMaterial.SetTextureOffset("_BumpMap", new Vector2(x, 0f));
		this.treadLeftMaterial.SetTextureOffset("_SpecGlossMap", new Vector2(x, 0f));
		this.treadRightMaterial.SetTextureOffset("_MainTex", new Vector2(x, 0f));
		this.treadRightMaterial.SetTextureOffset("_BumpMap", new Vector2(x, 0f));
		this.treadRightMaterial.SetTextureOffset("_SpecGlossMap", new Vector2(x, 0f));
		if (num >= 0f)
		{
			this.wheelAngle = (this.wheelAngle + Time.deltaTime * num * this.wheelSpinConstant) % 360f;
		}
		else
		{
			this.wheelAngle += Time.deltaTime * num * this.wheelSpinConstant;
			if (this.wheelAngle <= 0f)
			{
				this.wheelAngle = 360f;
			}
		}
		this.m2Animator.SetFloat("wheel_spin", this.wheelAngle);
		this.m2Animator.SetFloat("speed", num);
	}

	// Token: 0x06004A6E RID: 19054 RVA: 0x001B2480 File Offset: 0x001B0680
	private void AdjustShocksHeight()
	{
		Ray ray = default(Ray);
		int mask = LayerMask.GetMask(new string[]
		{
			"Terrain",
			"World",
			"Construction"
		});
		int num = this.ShocksBones.Length;
		float num2 = 0.55f;
		float maxDistance = 0.79f;
		for (int i = 0; i < num; i++)
		{
			ray.origin = this.ShockTraceLineBegin[i].position;
			ray.direction = base.transform.up * -1f;
			RaycastHit raycastHit;
			float num3;
			if (Physics.SphereCast(ray, 0.15f, out raycastHit, maxDistance, mask))
			{
				num3 = raycastHit.distance - num2;
			}
			else
			{
				num3 = 0.26f;
			}
			this.vecShocksOffsetPosition[i].y = Mathf.Lerp(this.vecShocksOffsetPosition[i].y, Mathf.Clamp(num3 * -1f, -0.26f, 0f), Time.deltaTime * 5f);
			this.ShocksBones[i].localPosition = this.vecShocksOffsetPosition[i];
		}
	}

	// Token: 0x06004A6F RID: 19055 RVA: 0x001B25AC File Offset: 0x001B07AC
	private void TrackTurret()
	{
		if (this.targetTurret != null)
		{
			Vector3 normalized = (this.targetTurret.position - this.turret.position).normalized;
			float num;
			float num2;
			this.CalculateYawPitchOffset(this.turret, this.turret.position, this.targetTurret.position, out num, out num2);
			num = this.NormalizeYaw(num);
			float num3 = Time.deltaTime * this.turretTurnSpeed;
			if (num < -0.5f)
			{
				this.vecTurret.y = (this.vecTurret.y - num3) % 360f;
			}
			else if (num > 0.5f)
			{
				this.vecTurret.y = (this.vecTurret.y + num3) % 360f;
			}
			this.turret.localEulerAngles = this.vecTurret;
			float num4 = Time.deltaTime * this.cannonPitchSpeed;
			this.CalculateYawPitchOffset(this.mainCannon, this.mainCannon.position, this.targetTurret.position, out num, out num2);
			if (num2 < -0.5f)
			{
				this.vecMainCannon.x = this.vecMainCannon.x - num4;
			}
			else if (num2 > 0.5f)
			{
				this.vecMainCannon.x = this.vecMainCannon.x + num4;
			}
			this.vecMainCannon.x = Mathf.Clamp(this.vecMainCannon.x, -55f, 5f);
			this.mainCannon.localEulerAngles = this.vecMainCannon;
			if (num2 < -0.5f)
			{
				this.vecCoaxGun.x = this.vecCoaxGun.x - num4;
			}
			else if (num2 > 0.5f)
			{
				this.vecCoaxGun.x = this.vecCoaxGun.x + num4;
			}
			this.vecCoaxGun.x = Mathf.Clamp(this.vecCoaxGun.x, -65f, 15f);
			this.coaxGun.localEulerAngles = this.vecCoaxGun;
			if (this.rocketsOpen)
			{
				num4 = Time.deltaTime * this.rocketPitchSpeed;
				this.CalculateYawPitchOffset(this.rocketsPitch, this.rocketsPitch.position, this.targetTurret.position, out num, out num2);
				if (num2 < -0.5f)
				{
					this.vecRocketsPitch.x = this.vecRocketsPitch.x - num4;
				}
				else if (num2 > 0.5f)
				{
					this.vecRocketsPitch.x = this.vecRocketsPitch.x + num4;
				}
				this.vecRocketsPitch.x = Mathf.Clamp(this.vecRocketsPitch.x, -45f, 45f);
			}
			else
			{
				this.vecRocketsPitch.x = Mathf.Lerp(this.vecRocketsPitch.x, 0f, Time.deltaTime * 1.7f);
			}
			this.rocketsPitch.localEulerAngles = this.vecRocketsPitch;
		}
	}

	// Token: 0x06004A70 RID: 19056 RVA: 0x001B2880 File Offset: 0x001B0A80
	private void TrackSpotLight()
	{
		if (this.targetSpotLight != null)
		{
			Vector3 normalized = (this.targetSpotLight.position - this.spotLightYaw.position).normalized;
			float num;
			float num2;
			this.CalculateYawPitchOffset(this.spotLightYaw, this.spotLightYaw.position, this.targetSpotLight.position, out num, out num2);
			num = this.NormalizeYaw(num);
			float num3 = Time.deltaTime * this.spotLightTurnSpeed;
			if (num < -0.5f)
			{
				this.vecSpotLightBase.y = (this.vecSpotLightBase.y - num3) % 360f;
			}
			else if (num > 0.5f)
			{
				this.vecSpotLightBase.y = (this.vecSpotLightBase.y + num3) % 360f;
			}
			this.spotLightYaw.localEulerAngles = this.vecSpotLightBase;
			this.CalculateYawPitchOffset(this.spotLightPitch, this.spotLightPitch.position, this.targetSpotLight.position, out num, out num2);
			if (num2 < -0.5f)
			{
				this.vecSpotLight.x = this.vecSpotLight.x - num3;
			}
			else if (num2 > 0.5f)
			{
				this.vecSpotLight.x = this.vecSpotLight.x + num3;
			}
			this.vecSpotLight.x = Mathf.Clamp(this.vecSpotLight.x, -50f, 50f);
			this.spotLightPitch.localEulerAngles = this.vecSpotLight;
			this.m2Animator.SetFloat("sideMG_pitch", this.vecSpotLight.x, 0.5f, Time.deltaTime);
		}
	}

	// Token: 0x06004A71 RID: 19057 RVA: 0x001B2A10 File Offset: 0x001B0C10
	private void TrackSideGuns()
	{
		for (int i = 0; i < this.sideguns.Length; i++)
		{
			if (!(this.targetSideguns[i] == null))
			{
				Vector3 normalized = (this.targetSideguns[i].position - this.sideguns[i].position).normalized;
				float num;
				float num2;
				this.CalculateYawPitchOffset(this.sideguns[i], this.sideguns[i].position, this.targetSideguns[i].position, out num, out num2);
				num = this.NormalizeYaw(num);
				float num3 = Time.deltaTime * this.sidegunsTurnSpeed;
				if (num < -0.5f)
				{
					Vector3[] array = this.vecSideGunRotation;
					int num4 = i;
					array[num4].y = array[num4].y - num3;
				}
				else if (num > 0.5f)
				{
					Vector3[] array2 = this.vecSideGunRotation;
					int num5 = i;
					array2[num5].y = array2[num5].y + num3;
				}
				if (num2 < -0.5f)
				{
					Vector3[] array3 = this.vecSideGunRotation;
					int num6 = i;
					array3[num6].x = array3[num6].x - num3;
				}
				else if (num2 > 0.5f)
				{
					Vector3[] array4 = this.vecSideGunRotation;
					int num7 = i;
					array4[num7].x = array4[num7].x + num3;
				}
				this.vecSideGunRotation[i].x = Mathf.Clamp(this.vecSideGunRotation[i].x, -45f, 45f);
				this.vecSideGunRotation[i].y = Mathf.Clamp(this.vecSideGunRotation[i].y, -45f, 45f);
				this.sideguns[i].localEulerAngles = this.vecSideGunRotation[i];
			}
		}
	}

	// Token: 0x06004A72 RID: 19058 RVA: 0x001B2BAC File Offset: 0x001B0DAC
	public void CalculateYawPitchOffset(Transform objectTransform, Vector3 vecStart, Vector3 vecEnd, out float yaw, out float pitch)
	{
		Vector3 vector = objectTransform.InverseTransformDirection(vecEnd - vecStart);
		float x = Mathf.Sqrt(vector.x * vector.x + vector.z * vector.z);
		pitch = -Mathf.Atan2(vector.y, x) * 57.295776f;
		vector = (vecEnd - vecStart).normalized;
		Vector3 forward = objectTransform.forward;
		forward.y = 0f;
		forward.Normalize();
		float num = Vector3.Dot(vector, forward);
		float num2 = Vector3.Dot(vector, objectTransform.right);
		float y = 360f * num2;
		float x2 = 360f * -num;
		yaw = (Mathf.Atan2(y, x2) + 3.1415927f) * 57.295776f;
	}

	// Token: 0x06004A73 RID: 19059 RVA: 0x001B2C6C File Offset: 0x001B0E6C
	public float NormalizeYaw(float flYaw)
	{
		float result;
		if (flYaw > 180f)
		{
			result = 360f - flYaw;
		}
		else
		{
			result = flYaw * -1f;
		}
		return result;
	}

	// Token: 0x040036F0 RID: 14064
	public Animator m2Animator;

	// Token: 0x040036F1 RID: 14065
	public Material treadLeftMaterial;

	// Token: 0x040036F2 RID: 14066
	public Material treadRightMaterial;

	// Token: 0x040036F3 RID: 14067
	private Rigidbody mainRigidbody;

	// Token: 0x040036F4 RID: 14068
	[Header("GunBones")]
	public Transform turret;

	// Token: 0x040036F5 RID: 14069
	public Transform mainCannon;

	// Token: 0x040036F6 RID: 14070
	public Transform coaxGun;

	// Token: 0x040036F7 RID: 14071
	public Transform rocketsPitch;

	// Token: 0x040036F8 RID: 14072
	public Transform spotLightYaw;

	// Token: 0x040036F9 RID: 14073
	public Transform spotLightPitch;

	// Token: 0x040036FA RID: 14074
	public Transform sideMG;

	// Token: 0x040036FB RID: 14075
	public Transform[] sideguns;

	// Token: 0x040036FC RID: 14076
	[Header("WheelBones")]
	public Transform[] ShocksBones;

	// Token: 0x040036FD RID: 14077
	public Transform[] ShockTraceLineBegin;

	// Token: 0x040036FE RID: 14078
	public Vector3[] vecShocksOffsetPosition;

	// Token: 0x040036FF RID: 14079
	[Header("Targeting")]
	public Transform targetTurret;

	// Token: 0x04003700 RID: 14080
	public Transform targetSpotLight;

	// Token: 0x04003701 RID: 14081
	public Transform[] targetSideguns;

	// Token: 0x04003702 RID: 14082
	private Vector3 vecTurret = new Vector3(0f, 0f, 0f);

	// Token: 0x04003703 RID: 14083
	private Vector3 vecMainCannon = new Vector3(0f, 0f, 0f);

	// Token: 0x04003704 RID: 14084
	private Vector3 vecCoaxGun = new Vector3(0f, 0f, 0f);

	// Token: 0x04003705 RID: 14085
	private Vector3 vecRocketsPitch = new Vector3(0f, 0f, 0f);

	// Token: 0x04003706 RID: 14086
	private Vector3 vecSpotLightBase = new Vector3(0f, 0f, 0f);

	// Token: 0x04003707 RID: 14087
	private Vector3 vecSpotLight = new Vector3(0f, 0f, 0f);

	// Token: 0x04003708 RID: 14088
	private float sideMGPitchValue;

	// Token: 0x04003709 RID: 14089
	[Header("MuzzleFlash locations")]
	public GameObject muzzleflashCannon;

	// Token: 0x0400370A RID: 14090
	public GameObject muzzleflashCoaxGun;

	// Token: 0x0400370B RID: 14091
	public GameObject muzzleflashSideMG;

	// Token: 0x0400370C RID: 14092
	public GameObject[] muzzleflashRockets;

	// Token: 0x0400370D RID: 14093
	public GameObject spotLightHaloSawnpoint;

	// Token: 0x0400370E RID: 14094
	public GameObject[] muzzleflashSideguns;

	// Token: 0x0400370F RID: 14095
	[Header("MuzzleFlash Particle Systems")]
	public global::GameObjectRef machineGunMuzzleFlashFX;

	// Token: 0x04003710 RID: 14096
	public global::GameObjectRef mainCannonFireFX;

	// Token: 0x04003711 RID: 14097
	public global::GameObjectRef rocketLaunchFX;

	// Token: 0x04003712 RID: 14098
	[Header("Misc")]
	public bool rocketsOpen;

	// Token: 0x04003713 RID: 14099
	public Vector3[] vecSideGunRotation;

	// Token: 0x04003714 RID: 14100
	public float treadConstant = 0.14f;

	// Token: 0x04003715 RID: 14101
	public float wheelSpinConstant = 80f;

	// Token: 0x04003716 RID: 14102
	[Header("Gun Movement speeds")]
	public float sidegunsTurnSpeed = 30f;

	// Token: 0x04003717 RID: 14103
	public float turretTurnSpeed = 6f;

	// Token: 0x04003718 RID: 14104
	public float cannonPitchSpeed = 10f;

	// Token: 0x04003719 RID: 14105
	public float rocketPitchSpeed = 20f;

	// Token: 0x0400371A RID: 14106
	public float spotLightTurnSpeed = 60f;

	// Token: 0x0400371B RID: 14107
	public float machineGunSpeed = 20f;

	// Token: 0x0400371C RID: 14108
	private float wheelAngle;
}
