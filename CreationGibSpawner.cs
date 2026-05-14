using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x02000A75 RID: 2677
public class CreationGibSpawner : global::BaseMonoBehaviour
{
	// Token: 0x0600542E RID: 21550 RVA: 0x001E16C0 File Offset: 0x001DF8C0
	public global::GameObjectRef GetEffectForMaterial(PhysicMaterial mat)
	{
		foreach (global::CreationGibSpawner.EffectMaterialPair effectMaterialPair in this.effectLookup)
		{
			if (effectMaterialPair.material == mat)
			{
				return effectMaterialPair.effect;
			}
		}
		return this.effectLookup[0].effect;
	}

	// Token: 0x0600542F RID: 21551 RVA: 0x001E1708 File Offset: 0x001DF908
	public void SetDelay(float newDelay)
	{
		this.startDelay = newDelay;
	}

	// Token: 0x06005430 RID: 21552 RVA: 0x001E1714 File Offset: 0x001DF914
	public void FinishSpawn()
	{
		if (this.startDelay == 0f)
		{
			this.Init();
			return;
		}
		base.Invoke(new Action(this.Init), this.startDelay);
	}

	// Token: 0x06005431 RID: 21553 RVA: 0x001E1744 File Offset: 0x001DF944
	public float GetProgress(float delay)
	{
		if (!this.started)
		{
			return 0f;
		}
		if (this.duration == 0f)
		{
			return 1f;
		}
		return Mathf.Clamp01((Time.time - (this.startTime + delay)) / this.duration);
	}

	// Token: 0x06005432 RID: 21554 RVA: 0x001E1784 File Offset: 0x001DF984
	public void AddConditionalGibSource(GameObject cGibSource, Vector3 pos, Quaternion rot)
	{
		Debug.Log("Adding conditional gib source");
		global::CreationGibSpawner.ConditionalGibSource item;
		item.source = cGibSource;
		item.pos = pos;
		item.rot = rot;
		this.conditionalGibSources.Add(item);
	}

	// Token: 0x06005433 RID: 21555 RVA: 0x001E17C0 File Offset: 0x001DF9C0
	public void SetGibSource(GameObject newGibSource)
	{
		GameObject gameObject = newGibSource;
		for (int i = 0; i < this.GibReplacements.Length; i++)
		{
			if (this.GibReplacements[i].oldGib == newGibSource)
			{
				gameObject = this.GibReplacements[i].newGib;
				break;
			}
		}
		this.gibSource = gameObject;
	}

	// Token: 0x06005434 RID: 21556 RVA: 0x001E1810 File Offset: 0x001DFA10
	private int SortsGibs(Transform a, Transform b)
	{
		MeshRenderer component = a.GetComponent<MeshRenderer>();
		MeshRenderer component2 = b.GetComponent<MeshRenderer>();
		if (!this.invert)
		{
			float num = (component == null) ? a.localPosition.y : component.bounds.center.y;
			float value = (component2 == null) ? b.localPosition.y : component2.bounds.center.y;
			return num.CompareTo(value);
		}
		float value2 = (component == null) ? a.localPosition.y : component.bounds.center.y;
		return ((component2 == null) ? b.localPosition.y : component2.bounds.center.y).CompareTo(value2);
	}

	// Token: 0x06005435 RID: 21557 RVA: 0x001E18F4 File Offset: 0x001DFAF4
	public void Init()
	{
		this.started = true;
		this.startTime = Time.time;
		this.gibsInstance = UnityEngine.Object.Instantiate<GameObject>(this.gibSource, base.transform.position, base.transform.rotation);
		List<Transform> list = this.gibsInstance.GetComponentsInChildren<Transform>().ToList<Transform>();
		list.Remove(this.gibsInstance.transform);
		list.Sort(new Comparison<Transform>(this.SortsGibs));
		this.gibs = list;
		this.spawnPositions = new Vector3[this.gibs.Count];
		this.gibProgress = new float[this.gibs.Count];
		this.particles = new GameObject[this.gibs.Count];
		for (int i = 0; i < this.gibs.Count; i++)
		{
			Transform transform = this.gibs[i];
			this.spawnPositions[i] = transform.localPosition;
			this.gibProgress[i] = 0f;
			this.particles[i] = null;
			transform.localScale = Vector3.one * this.scaleCurve.Evaluate(0f);
			float x = this.spawnPositions[i].x;
			transform.transform.position += base.transform.right * this.GetPushDir(this.spawnPositions[i], transform) * this.buildCurve.Evaluate(0f) * this.buildDirection.x;
			transform.transform.position += base.transform.up * this.yCurve.Evaluate(0f);
			transform.transform.position += base.transform.forward * this.zCurve.Evaluate(0f);
		}
		base.Invoke(new Action(this.DestroyMe), this.duration + 0.05f);
	}

	// Token: 0x06005436 RID: 21558 RVA: 0x001E1B2C File Offset: 0x001DFD2C
	public float GetPushDir(Vector3 spawnPos, Transform theGib)
	{
		if (spawnPos.x < 0f)
		{
			return 1f;
		}
		return -1f;
	}

	// Token: 0x06005437 RID: 21559 RVA: 0x001E1B48 File Offset: 0x001DFD48
	public void DestroyMe()
	{
		UnityEngine.Object.Destroy(this.gibsInstance);
	}

	// Token: 0x06005438 RID: 21560 RVA: 0x001E1B58 File Offset: 0x001DFD58
	public float GetStartDelay(Transform gib)
	{
		return 0f;
	}

	// Token: 0x06005439 RID: 21561 RVA: 0x001E1B60 File Offset: 0x001DFD60
	public void Update()
	{
		if (!this.started)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		int num = Mathf.CeilToInt((float)this.gibs.Count / 10f);
		for (int i = 0; i < this.gibs.Count; i++)
		{
			Transform transform = this.gibs[i];
			if (!(transform == base.transform))
			{
				if (deltaTime <= 0f)
				{
					break;
				}
				float num2 = 0.33f;
				float num3 = num2 / ((float)this.gibs.Count * num2) * (this.duration - num2);
				float num4 = (float)i * num3;
				if (Time.time - this.startTime >= num4)
				{
					MeshFilter component = transform.GetComponent<MeshFilter>();
					int seed = UnityEngine.Random.seed;
					UnityEngine.Random.seed = i + this.gibs.Count;
					bool flag = num <= 1 || UnityEngine.Random.Range(0, num) == 0;
					UnityEngine.Random.seed = seed;
					if (flag && this.particles[i] == null && component != null && component.sharedMesh != null)
					{
						if (component.sharedMesh.bounds.size.magnitude == 0f)
						{
							goto IL_3B8;
						}
						GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.smokeEffect);
						gameObject.transform.SetParent(transform);
						gameObject.transform.localPosition = Vector3.zero;
						gameObject.transform.localScale = Vector3.one;
						gameObject.transform.localRotation = Quaternion.identity;
						ParticleSystem component2 = gameObject.GetComponent<ParticleSystem>();
						MeshRenderer component3 = component.GetComponent<MeshRenderer>();
						ParticleSystem.ShapeModule shape = component2.shape;
						shape.shapeType = ParticleSystemShapeType.Box;
						shape.boxThickness = component3.bounds.extents;
						this.particles[i] = gameObject;
					}
					float num5 = Mathf.Clamp01(this.gibProgress[i] / num2);
					float num6 = Mathf.Clamp01((num5 + Time.deltaTime) / num2);
					this.gibProgress[i] = this.gibProgress[i] + Time.deltaTime;
					float num7 = this.scaleCurve.Evaluate(num6);
					transform.transform.localScale = new Vector3(num7, num7, num7);
					transform.transform.localScale += this.buildDirection * this.buildScaleCurve.Evaluate(num6) * this.buildScaleAdditionalAmount;
					transform.transform.localPosition = this.spawnPositions[i];
					transform.transform.position += base.transform.right * this.GetPushDir(this.spawnPositions[i], transform) * this.buildCurve.Evaluate(num6) * this.buildDirection.x;
					transform.transform.position += base.transform.up * this.buildCurve.Evaluate(num6) * this.buildDirection.y;
					transform.transform.position += base.transform.forward * this.buildCurve.Evaluate(num6) * this.buildDirection.z;
					if (num6 >= 1f && num6 > num5 && Time.time > this.nextEffectTime)
					{
						this.nextEffectTime = Time.time + this.effectSpacing;
						if (this.particles[i] != null)
						{
							this.particles[i].GetComponent<ParticleSystem>();
							this.particles[i].transform.SetParent(null, true);
							this.particles[i].BroadcastOnParentDestroying();
						}
					}
				}
			}
			IL_3B8:;
		}
	}

	// Token: 0x040041E5 RID: 16869
	private GameObject gibSource;

	// Token: 0x040041E6 RID: 16870
	public GameObject gibsInstance;

	// Token: 0x040041E7 RID: 16871
	public float startTime;

	// Token: 0x040041E8 RID: 16872
	public float duration = 1f;

	// Token: 0x040041E9 RID: 16873
	public float buildScaleAdditionalAmount = 0.5f;

	// Token: 0x040041EA RID: 16874
	[Tooltip("Entire object will be scaled on xyz during duration by this curve")]
	public AnimationCurve scaleCurve;

	// Token: 0x040041EB RID: 16875
	[Tooltip("Object will be pushed out along transform.forward/right/up based on build direction by this amount")]
	public AnimationCurve buildCurve;

	// Token: 0x040041EC RID: 16876
	[Tooltip("Additional scaling to apply to object based on build direction")]
	public AnimationCurve buildScaleCurve;

	// Token: 0x040041ED RID: 16877
	public AnimationCurve xCurve;

	// Token: 0x040041EE RID: 16878
	public AnimationCurve yCurve;

	// Token: 0x040041EF RID: 16879
	public AnimationCurve zCurve;

	// Token: 0x040041F0 RID: 16880
	public Vector3[] spawnPositions;

	// Token: 0x040041F1 RID: 16881
	public GameObject[] particles;

	// Token: 0x040041F2 RID: 16882
	public float[] gibProgress;

	// Token: 0x040041F3 RID: 16883
	public PhysicMaterial physMaterial;

	// Token: 0x040041F4 RID: 16884
	public List<Transform> gibs;

	// Token: 0x040041F5 RID: 16885
	public bool started;

	// Token: 0x040041F6 RID: 16886
	public global::GameObjectRef placeEffect;

	// Token: 0x040041F7 RID: 16887
	public GameObject smokeEffect;

	// Token: 0x040041F8 RID: 16888
	public float effectSpacing = 0.2f;

	// Token: 0x040041F9 RID: 16889
	public bool invert;

	// Token: 0x040041FA RID: 16890
	public Vector3 buildDirection;

	// Token: 0x040041FB RID: 16891
	[Horizontal(1, 0)]
	public global::CreationGibSpawner.GibReplacement[] GibReplacements;

	// Token: 0x040041FC RID: 16892
	public global::CreationGibSpawner.EffectMaterialPair[] effectLookup;

	// Token: 0x040041FD RID: 16893
	private float startDelay;

	// Token: 0x040041FE RID: 16894
	public List<global::CreationGibSpawner.ConditionalGibSource> conditionalGibSources = new List<global::CreationGibSpawner.ConditionalGibSource>();

	// Token: 0x040041FF RID: 16895
	private float nextEffectTime = float.NegativeInfinity;

	// Token: 0x02000A76 RID: 2678
	[Serializable]
	public class GibReplacement
	{
		// Token: 0x04004200 RID: 16896
		public GameObject oldGib;

		// Token: 0x04004201 RID: 16897
		public GameObject newGib;
	}

	// Token: 0x02000A77 RID: 2679
	[Serializable]
	public class EffectMaterialPair
	{
		// Token: 0x04004202 RID: 16898
		public PhysicMaterial material;

		// Token: 0x04004203 RID: 16899
		public global::GameObjectRef effect;
	}

	// Token: 0x02000A78 RID: 2680
	[Serializable]
	public struct ConditionalGibSource
	{
		// Token: 0x04004204 RID: 16900
		public GameObject source;

		// Token: 0x04004205 RID: 16901
		public Vector3 pos;

		// Token: 0x04004206 RID: 16902
		public Quaternion rot;
	}
}
