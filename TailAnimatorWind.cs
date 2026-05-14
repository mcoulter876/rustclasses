using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FIMSpace.FTail
{
	// Token: 0x020016FD RID: 5885
	[AddComponentMenu("FImpossible Creations/Tail Animator Utilities/Tail Animator Wind")]
	public class TailAnimatorWind : MonoBehaviour, IDropHandler, IEventSystemHandler, global::IFHierarchyIcon
	{
		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x0600877A RID: 34682 RVA: 0x002FFE18 File Offset: 0x002FE018
		public string EditorIconPath
		{
			get
			{
				return "Tail Animator/TailAnimatorWindIconSmall";
			}
		}

		// Token: 0x0600877B RID: 34683 RVA: 0x002FFE20 File Offset: 0x002FE020
		public void OnDrop(PointerEventData data)
		{
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x0600877C RID: 34684 RVA: 0x002FFE24 File Offset: 0x002FE024
		// (set) Token: 0x0600877D RID: 34685 RVA: 0x002FFE2C File Offset: 0x002FE02C
		public static TailAnimatorWind Instance { get; private set; }

		// Token: 0x0600877E RID: 34686 RVA: 0x002FFE34 File Offset: 0x002FE034
		private void Awake()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			TailAnimatorWind.Instance = this;
			if (this.persistThroughAllScenes)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			}
		}

		// Token: 0x0600877F RID: 34687 RVA: 0x002FFE58 File Offset: 0x002FE058
		public void OnValidate()
		{
			TailAnimatorWind.Instance = this;
		}

		// Token: 0x06008780 RID: 34688 RVA: 0x002FFE60 File Offset: 0x002FE060
		private void Update()
		{
			if (this.frameOffset > 0)
			{
				this.frameOffset--;
				return;
			}
			this.ComputeWind();
		}

		// Token: 0x06008781 RID: 34689 RVA: 0x002FFE80 File Offset: 0x002FE080
		public static void Refresh()
		{
			if (TailAnimatorWind.Instance == null)
			{
				Debug.Log("[Tail Animator Wind] No Tail Animator Wind component on the scene!");
				Debug.LogWarning("[Tail Animator Wind] No Tail Animator Wind component on the scene!");
			}
		}

		// Token: 0x06008782 RID: 34690 RVA: 0x002FFEA4 File Offset: 0x002FE0A4
		public void AffectTailWithWind(TailAnimator2 t)
		{
			if (!t.UseWind)
			{
				return;
			}
			if (t.WindEffectPower <= 0f)
			{
				return;
			}
			if (t.TailSegments.Count <= 0)
			{
				return;
			}
			float num = 1f;
			if (this.powerDependOnTailLength)
			{
				num = t._TC_TailLength * t.TailSegments[0].transform.lossyScale.z / 5f;
				if (t.TailSegments.Count > 3)
				{
					num *= Mathf.Lerp(0.7f, 3f, (float)t.TailSegments.Count / 14f);
				}
			}
			if (t.WindWorldNoisePower > 0f)
			{
				float num2 = this.worldTurbSpeed;
				if (this.SyncWithUnityWindZone)
				{
					num2 *= this.SyncWithUnityWindZone.windTurbulence * this.UnityWindZoneTurbMul;
				}
				float num3 = 0.5f + Mathf.Sin(Time.time * num2 + t.TailSegments[0].ProceduralPosition.x * this.worldTurbScale) / 2f + (0.5f + Mathf.Cos(Time.time * num2 + t.TailSegments[0].ProceduralPosition.z * this.worldTurbScale) / 2f);
				num += num3 * this.worldTurb * t.WindWorldNoisePower;
			}
			num *= t.WindEffectPower;
			if (t.WindTurbulencePower > 0f)
			{
				t.WindEffect = new Vector3(this.targetWind.x * num + this.finalAddTurbulence.x * t.WindTurbulencePower, this.targetWind.y * num + this.finalAddTurbulence.y * t.WindTurbulencePower, this.targetWind.z * num + this.finalAddTurbulence.z * t.WindTurbulencePower);
				return;
			}
			t.WindEffect = new Vector3(this.targetWind.x * num, this.targetWind.y * num, this.targetWind.z * num);
		}

		// Token: 0x06008783 RID: 34691 RVA: 0x003000B0 File Offset: 0x002FE2B0
		private void Start()
		{
			int num = 10;
			this.randNumbers = new float[num];
			this.randTimes = new float[num];
			this.randSpeeds = new float[num];
			for (int i = 0; i < 10; i++)
			{
				this.randNumbers[i] = UnityEngine.Random.Range(-1000f, 1000f);
				this.randTimes[i] = UnityEngine.Random.Range(-1000f, 1000f);
				this.randSpeeds[i] = UnityEngine.Random.Range(0.18f, 0.7f);
			}
		}

		// Token: 0x06008784 RID: 34692 RVA: 0x00300138 File Offset: 0x002FE338
		private void ComputeWind()
		{
			Vector3 target;
			if (this.SyncWithUnityWindZone)
			{
				target = this.SyncWithUnityWindZone.transform.forward * this.SyncWithUnityWindZone.windMain * this.UnityWindZonePowerMul;
				base.transform.rotation = this.SyncWithUnityWindZone.transform.rotation;
			}
			else if (this.overrideWind != Vector3.zero)
			{
				target = this.overrideWind;
			}
			else
			{
				for (int i = 0; i < 4; i++)
				{
					this.randTimes[i] += Time.deltaTime * this.randSpeeds[i] * this.turbulenceSpeed;
				}
				Quaternion quaternion = this.windOrientation;
				float num = -1f + Mathf.PerlinNoise(this.randTimes[0], 256f + this.randTimes[1]) * 2f;
				float y = -1f + Mathf.PerlinNoise(-this.randTimes[1], 55f + this.randTimes[2]) * 2f;
				float num2 = -1f + Mathf.PerlinNoise(-this.randTimes[3], 55f + this.randTimes[0]) * 2f;
				quaternion *= Quaternion.Euler(new Vector3(0f, y, 0f) * this.changesPower);
				quaternion = Quaternion.Euler(num * (this.changesPower / 6f), quaternion.eulerAngles.y, num2 * (this.changesPower / 6f));
				this.smoothWindOrient = this.smoothWindOrient.SmoothDampRotation(quaternion, ref this.smoothWindOrientHelper, 1f - this.rapidness, Time.deltaTime);
				base.transform.rotation = this.smoothWindOrient;
				target = this.smoothWindOrient * Vector3.forward;
			}
			this.smoothAddTurbulence = Vector3.SmoothDamp(this.smoothAddTurbulence, this.GetAddTurbulence() * this.additionalTurbulence, ref this.addTurbHelper, 0.05f, float.PositiveInfinity, Time.deltaTime);
			this.smoothWind = Vector3.SmoothDamp(this.smoothWind, target, ref this.windVeloHelper, 0.1f, float.PositiveInfinity, Time.deltaTime);
			for (int j = 7; j < 10; j++)
			{
				this.randTimes[j] += Time.deltaTime * this.randSpeeds[j] * this.turbulenceSpeed;
			}
			float num3 = this.power * 0.015f;
			num3 *= 0.5f + Mathf.PerlinNoise(this.randTimes[7] * 2f, 25f + this.randTimes[8] * 0.5f);
			this.finalAddTurbulence = this.smoothAddTurbulence * num3;
			this.targetWind = this.smoothWind * num3;
		}

		// Token: 0x06008785 RID: 34693 RVA: 0x0030040C File Offset: 0x002FE60C
		private Vector3 GetAddTurbulence()
		{
			float num = this.additionalTurbSpeed;
			if (this.SyncWithUnityWindZone)
			{
				num *= this.SyncWithUnityWindZone.windTurbulence * this.UnityWindZoneTurbMul;
			}
			for (int i = 4; i < 7; i++)
			{
				this.randTimes[i] += Time.deltaTime * this.randSpeeds[i] * num;
			}
			float x = -1f + Mathf.PerlinNoise(this.randTimes[4] + 7.123f, -2.324f + Time.time * 0.24f) * 2f;
			float y = -1f + Mathf.PerlinNoise(this.randTimes[5] - 4.7523f, -25.324f + Time.time * 0.54f) * 2f;
			float z = -1f + Mathf.PerlinNoise(this.randTimes[6] + 1.123f, -63.324f + Time.time * -0.49f) * 2f;
			return new Vector3(x, y, z);
		}

		// Token: 0x04008148 RID: 33096
		[global::FPD_Header("Main Wind Setings", 2f, 4f, 2)]
		[Header("In playmode you will find this object in DontDestroyOnLoad")]
		public float power = 1f;

		// Token: 0x04008149 RID: 33097
		public float additionalTurbulence = 1f;

		// Token: 0x0400814A RID: 33098
		public float additionalTurbSpeed = 1f;

		// Token: 0x0400814B RID: 33099
		[Space(7f)]
		public WindZone SyncWithUnityWindZone;

		// Token: 0x0400814C RID: 33100
		public float UnityWindZonePowerMul = 2f;

		// Token: 0x0400814D RID: 33101
		public float UnityWindZoneTurbMul = 1f;

		// Token: 0x0400814E RID: 33102
		[Header("Overriding wind if value below different than 0,0,0")]
		public Vector3 overrideWind = Vector3.zero;

		// Token: 0x0400814F RID: 33103
		[global::FPD_Header("Procedural Wind Settings (if not syncing and not overriding)", 6f, 4f, 2)]
		[Range(0.1f, 1f)]
		public float rapidness = 0.95f;

		// Token: 0x04008150 RID: 33104
		[global::FPD_Suffix(0f, 360f, global::FPD_SuffixAttribute.SuffixMode.FromMinToMaxRounded, "°", true, 0)]
		public float changesPower = 90f;

		// Token: 0x04008151 RID: 33105
		[Header("Extra")]
		[Range(0f, 10f)]
		public float turbulenceSpeed = 1f;

		// Token: 0x04008152 RID: 33106
		[Tooltip("Increase to make objects next to each other wave in slightly different way")]
		[global::FPD_Header("World Position Turbulence", 6f, 4f, 2)]
		public float worldTurb = 1f;

		// Token: 0x04008153 RID: 33107
		[Tooltip("If higher no performance cost, it is just a number")]
		public float worldTurbScale = 512f;

		// Token: 0x04008154 RID: 33108
		public float worldTurbSpeed = 5f;

		// Token: 0x04008155 RID: 33109
		[Tooltip("When tail is longer then power of wind should be higher")]
		[global::FPD_Header("Tail Compoenents Related", 6f, 4f, 2)]
		public bool powerDependOnTailLength = true;

		// Token: 0x04008156 RID: 33110
		[Tooltip("Don't destroy on load")]
		public bool persistThroughAllScenes;

		// Token: 0x04008157 RID: 33111
		private Vector3 targetWind = Vector3.zero;

		// Token: 0x04008158 RID: 33112
		private Vector3 smoothWind = Vector3.zero;

		// Token: 0x04008159 RID: 33113
		private Vector3 windVeloHelper = Vector3.zero;

		// Token: 0x0400815A RID: 33114
		private Quaternion windOrientation = Quaternion.identity;

		// Token: 0x0400815B RID: 33115
		private Quaternion smoothWindOrient = Quaternion.identity;

		// Token: 0x0400815C RID: 33116
		private Quaternion smoothWindOrientHelper = Quaternion.identity;

		// Token: 0x0400815D RID: 33117
		private float[] randNumbers;

		// Token: 0x0400815E RID: 33118
		private float[] randTimes;

		// Token: 0x0400815F RID: 33119
		private float[] randSpeeds;

		// Token: 0x04008160 RID: 33120
		private int frameOffset = 2;

		// Token: 0x04008161 RID: 33121
		private Vector3 finalAddTurbulence = Vector3.zero;

		// Token: 0x04008162 RID: 33122
		private Vector3 addTurbHelper = Vector3.zero;

		// Token: 0x04008163 RID: 33123
		private Vector3 smoothAddTurbulence = Vector3.zero;
	}
}
