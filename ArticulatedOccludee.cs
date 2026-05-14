using System;
using System.Collections.Generic;
using Rust;
using UnityEngine;

// Token: 0x020006B3 RID: 1715
public class ArticulatedOccludee : global::BaseMonoBehaviour
{
	// Token: 0x170004CB RID: 1227
	// (get) Token: 0x06004204 RID: 16900 RVA: 0x0018DCD0 File Offset: 0x0018BED0
	public bool IsVisible
	{
		get
		{
			return this.isVisible;
		}
	}

	// Token: 0x06004205 RID: 16901 RVA: 0x0018DCD8 File Offset: 0x0018BED8
	protected virtual void OnDisable()
	{
		if (Rust.Application.isQuitting)
		{
			return;
		}
		this.UnregisterFromCulling();
		this.ClearVisibility();
	}

	// Token: 0x06004206 RID: 16902 RVA: 0x0018DCF0 File Offset: 0x0018BEF0
	private void ClearVisibility()
	{
		if (this.lodGroup != null)
		{
			this.lodGroup.localReferencePoint = Vector3.zero;
			this.lodGroup.RecalculateBounds();
			this.lodGroup = null;
		}
		if (this.renderers != null)
		{
			this.renderers.Clear();
		}
		this.localOccludee = new global::OccludeeSphere(-1);
	}

	// Token: 0x06004207 RID: 16903 RVA: 0x0018DD4C File Offset: 0x0018BF4C
	public void ProcessVisibility(LODGroup lod)
	{
		this.lodGroup = lod;
		if (lod != null)
		{
			this.renderers = new List<Renderer>(16);
			LOD[] lods = lod.GetLODs();
			for (int i = 0; i < lods.Length; i++)
			{
				foreach (Renderer renderer in lods[i].renderers)
				{
					if (renderer != null)
					{
						this.renderers.Add(renderer);
					}
				}
			}
		}
		this.UpdateCullingBounds();
	}

	// Token: 0x06004208 RID: 16904 RVA: 0x0018DDC8 File Offset: 0x0018BFC8
	private void RegisterForCulling(global::OcclusionCulling.Sphere sphere, bool visible)
	{
		if (this.localOccludee.IsRegistered)
		{
			this.UnregisterFromCulling();
		}
		int num = global::OcclusionCulling.RegisterOccludee(sphere.position, sphere.radius, visible, 0.25f, false, base.gameObject.layer, new global::OcclusionCulling.OnVisibilityChanged(this.OnVisibilityChanged));
		if (num >= 0)
		{
			this.localOccludee = new global::OccludeeSphere(num, this.localOccludee.sphere);
			return;
		}
		this.localOccludee.Invalidate();
		Debug.LogWarning("[OcclusionCulling] Occludee registration failed for " + base.name + ". Too many registered.");
	}

	// Token: 0x06004209 RID: 16905 RVA: 0x0018DE5C File Offset: 0x0018C05C
	private void UnregisterFromCulling()
	{
		if (this.localOccludee.IsRegistered)
		{
			global::OcclusionCulling.UnregisterOccludee(this.localOccludee.id);
			this.localOccludee.Invalidate();
		}
	}

	// Token: 0x0600420A RID: 16906 RVA: 0x0018DE88 File Offset: 0x0018C088
	public void UpdateCullingBounds()
	{
		Vector3 vector = Vector3.zero;
		Vector3 vector2 = Vector3.zero;
		bool flag = false;
		int num = (this.renderers != null) ? this.renderers.Count : 0;
		int num2 = (this.colliders != null) ? this.colliders.Count : 0;
		if (num > 0 && (num2 == 0 || num < num2))
		{
			for (int i = 0; i < this.renderers.Count; i++)
			{
				if (this.renderers[i].isVisible)
				{
					Bounds bounds = this.renderers[i].bounds;
					Vector3 min = bounds.min;
					Vector3 max = bounds.max;
					if (!flag)
					{
						vector = min;
						vector2 = max;
						flag = true;
					}
					else
					{
						vector.x = ((vector.x < min.x) ? vector.x : min.x);
						vector.y = ((vector.y < min.y) ? vector.y : min.y);
						vector.z = ((vector.z < min.z) ? vector.z : min.z);
						vector2.x = ((vector2.x > max.x) ? vector2.x : max.x);
						vector2.y = ((vector2.y > max.y) ? vector2.y : max.y);
						vector2.z = ((vector2.z > max.z) ? vector2.z : max.z);
					}
				}
			}
		}
		if (!flag && num2 > 0)
		{
			flag = true;
			vector = this.colliders[0].bounds.min;
			vector2 = this.colliders[0].bounds.max;
			for (int j = 1; j < this.colliders.Count; j++)
			{
				Bounds bounds2 = this.colliders[j].bounds;
				Vector3 min2 = bounds2.min;
				Vector3 max2 = bounds2.max;
				vector.x = ((vector.x < min2.x) ? vector.x : min2.x);
				vector.y = ((vector.y < min2.y) ? vector.y : min2.y);
				vector.z = ((vector.z < min2.z) ? vector.z : min2.z);
				vector2.x = ((vector2.x > max2.x) ? vector2.x : max2.x);
				vector2.y = ((vector2.y > max2.y) ? vector2.y : max2.y);
				vector2.z = ((vector2.z > max2.z) ? vector2.z : max2.z);
			}
		}
		if (flag)
		{
			Vector3 vector3 = vector2 - vector;
			Vector3 position = vector + vector3 * 0.5f;
			float radius = Mathf.Max(Mathf.Max(vector3.x, vector3.y), vector3.z) * 0.5f;
			global::OcclusionCulling.Sphere sphere = new global::OcclusionCulling.Sphere(position, radius);
			if (this.localOccludee.IsRegistered)
			{
				global::OcclusionCulling.UpdateDynamicOccludee(this.localOccludee.id, sphere.position, sphere.radius);
				this.localOccludee.sphere = sphere;
				return;
			}
			bool visible = true;
			if (this.lodGroup != null)
			{
				visible = this.lodGroup.enabled;
			}
			this.RegisterForCulling(sphere, visible);
		}
	}

	// Token: 0x0600420B RID: 16907 RVA: 0x0018E250 File Offset: 0x0018C450
	protected virtual bool CheckVisibility()
	{
		return this.localOccludee.state == null || this.localOccludee.state.isVisible;
	}

	// Token: 0x0600420C RID: 16908 RVA: 0x0018E274 File Offset: 0x0018C474
	private void ApplyVisibility(bool vis)
	{
		if (this.lodGroup != null)
		{
			float num = (float)(vis ? 0 : 100000);
			if (num != this.lodGroup.localReferencePoint.x)
			{
				this.lodGroup.localReferencePoint = new Vector3(num, num, num);
			}
		}
	}

	// Token: 0x0600420D RID: 16909 RVA: 0x0018E2C4 File Offset: 0x0018C4C4
	protected virtual void OnVisibilityChanged(bool visible)
	{
		if (global::MainCamera.mainCamera != null && this.localOccludee.IsRegistered)
		{
			float dist = Vector3.Distance(global::MainCamera.position, base.transform.position);
			this.VisUpdateUsingCulling(dist, visible);
			this.ApplyVisibility(this.isVisible);
		}
	}

	// Token: 0x0600420E RID: 16910 RVA: 0x0018E318 File Offset: 0x0018C518
	private void UpdateVisibility(float delay)
	{
	}

	// Token: 0x0600420F RID: 16911 RVA: 0x0018E31C File Offset: 0x0018C51C
	private void VisUpdateUsingCulling(float dist, bool visibility)
	{
	}

	// Token: 0x06004210 RID: 16912 RVA: 0x0018E320 File Offset: 0x0018C520
	public virtual void TriggerUpdateVisibilityBounds()
	{
		if (base.enabled)
		{
			float sqrMagnitude = (base.transform.position - global::MainCamera.position).sqrMagnitude;
			float num = 400f;
			float num2;
			if (sqrMagnitude < num)
			{
				num2 = 1f / UnityEngine.Random.Range(5f, 25f);
			}
			else
			{
				float t = Mathf.Clamp01((Mathf.Sqrt(sqrMagnitude) - 20f) * 0.001f);
				float num3 = Mathf.Lerp(0.06666667f, 2f, t);
				num2 = UnityEngine.Random.Range(num3, num3 + 0.06666667f);
			}
			this.UpdateVisibility(num2);
			this.ApplyVisibility(this.isVisible);
			if (this.TriggerUpdateVisibilityBoundsDelegate == null)
			{
				this.TriggerUpdateVisibilityBoundsDelegate = new Action(this.TriggerUpdateVisibilityBounds);
			}
			base.Invoke(this.TriggerUpdateVisibilityBoundsDelegate, num2);
		}
	}

	// Token: 0x04002F23 RID: 12067
	private const float UpdateBoundsFadeStart = 20f;

	// Token: 0x04002F24 RID: 12068
	private const float UpdateBoundsFadeLength = 1000f;

	// Token: 0x04002F25 RID: 12069
	private const float UpdateBoundsMaxFrequency = 15f;

	// Token: 0x04002F26 RID: 12070
	private const float UpdateBoundsMinFrequency = 0.5f;

	// Token: 0x04002F27 RID: 12071
	private LODGroup lodGroup;

	// Token: 0x04002F28 RID: 12072
	public List<Collider> colliders = new List<Collider>();

	// Token: 0x04002F29 RID: 12073
	private global::OccludeeSphere localOccludee = new global::OccludeeSphere(-1);

	// Token: 0x04002F2A RID: 12074
	private List<Renderer> renderers = new List<Renderer>();

	// Token: 0x04002F2B RID: 12075
	private bool isVisible = true;

	// Token: 0x04002F2C RID: 12076
	private Action TriggerUpdateVisibilityBoundsDelegate;
}
