using System;
using UnityEngine;

// Token: 0x02001374 RID: 4980
public class Occludee : MonoBehaviour
{
	// Token: 0x06007240 RID: 29248 RVA: 0x00285160 File Offset: 0x00283360
	protected virtual void Awake()
	{
		this.renderer = base.GetComponent<Renderer>();
		this.collider = base.GetComponent<Collider>();
	}

	// Token: 0x06007241 RID: 29249 RVA: 0x0028517C File Offset: 0x0028337C
	public void OnEnable()
	{
		if (this.autoRegister && this.collider != null)
		{
			this.Register();
		}
	}

	// Token: 0x06007242 RID: 29250 RVA: 0x0028519C File Offset: 0x0028339C
	public void OnDisable()
	{
		if (this.autoRegister && this.occludeeId >= 0)
		{
			this.Unregister();
		}
	}

	// Token: 0x06007243 RID: 29251 RVA: 0x002851B8 File Offset: 0x002833B8
	public void Register()
	{
		this.center = this.collider.bounds.center;
		this.radius = Mathf.Max(Mathf.Max(this.collider.bounds.extents.x, this.collider.bounds.extents.y), this.collider.bounds.extents.z);
		this.occludeeId = global::OcclusionCulling.RegisterOccludee(this.center, this.radius, this.renderer.enabled, this.minTimeVisible, this.isStatic, base.gameObject.layer, new global::OcclusionCulling.OnVisibilityChanged(this.OnVisibilityChanged));
		if (this.occludeeId < 0)
		{
			Debug.LogWarning("[OcclusionCulling] Occludee registration failed for " + base.name + ". Too many registered.");
		}
		this.state = global::OcclusionCulling.GetStateById(this.occludeeId);
	}

	// Token: 0x06007244 RID: 29252 RVA: 0x002852B0 File Offset: 0x002834B0
	public void Unregister()
	{
		global::OcclusionCulling.UnregisterOccludee(this.occludeeId);
	}

	// Token: 0x06007245 RID: 29253 RVA: 0x002852C0 File Offset: 0x002834C0
	protected virtual void OnVisibilityChanged(bool visible)
	{
		if (this.renderer != null)
		{
			this.renderer.enabled = visible;
		}
	}

	// Token: 0x04006BCB RID: 27595
	public float minTimeVisible = 0.1f;

	// Token: 0x04006BCC RID: 27596
	public bool isStatic = true;

	// Token: 0x04006BCD RID: 27597
	public bool autoRegister;

	// Token: 0x04006BCE RID: 27598
	public bool stickyGizmos;

	// Token: 0x04006BCF RID: 27599
	public global::OccludeeState state;

	// Token: 0x04006BD0 RID: 27600
	protected int occludeeId = -1;

	// Token: 0x04006BD1 RID: 27601
	protected Vector3 center;

	// Token: 0x04006BD2 RID: 27602
	protected float radius;

	// Token: 0x04006BD3 RID: 27603
	protected Renderer renderer;

	// Token: 0x04006BD4 RID: 27604
	protected Collider collider;
}
