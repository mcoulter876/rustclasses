using System;
using System.Linq;
using ConVar;
using UnityEngine;

// Token: 0x020012DE RID: 4830
public class Poolable : MonoBehaviour, IClientComponent, IPrefabPostProcess
{
	// Token: 0x170008B9 RID: 2233
	// (get) Token: 0x060070AC RID: 28844 RVA: 0x0027E844 File Offset: 0x0027CA44
	public int ClientCount
	{
		get
		{
			if (base.GetComponent<global::CodeLock>())
			{
				return 200;
			}
			if (base.GetComponent<global::LootPanel>() != null)
			{
				return 1;
			}
			if (base.GetComponent<global::DecorComponent>() != null)
			{
				return 100;
			}
			if (base.GetComponent<global::BuildingBlock>() != null)
			{
				return 100;
			}
			if (base.GetComponent<global::Door>() != null)
			{
				if (base.GetComponent<global::Construction>())
				{
					return 100;
				}
				return 1;
			}
			else
			{
				if (base.GetComponent<global::Projectile>() != null)
				{
					return 100;
				}
				if (base.GetComponent<global::Gib>() != null)
				{
					return 100;
				}
				if (base.GetComponent<global::UIMapVendingMachineMarker>())
				{
					return 25;
				}
				if (base.GetComponent<global::UIMapVendingMachineMarkerCluster>())
				{
					return 25;
				}
				if (base.GetComponent<global::CollectableEasterEgg>() != null)
				{
					return 50;
				}
				if (base.GetComponent<global::SlotMachinePayoutWidget>())
				{
					return 24;
				}
				return 1;
			}
		}
	}

	// Token: 0x170008BA RID: 2234
	// (get) Token: 0x060070AD RID: 28845 RVA: 0x0027E91C File Offset: 0x0027CB1C
	public int ServerCount
	{
		get
		{
			return 0;
		}
	}

	// Token: 0x060070AE RID: 28846 RVA: 0x0027E920 File Offset: 0x0027CB20
	public void PostProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		if (bundling)
		{
			return;
		}
		if (base.gameObject != rootObj)
		{
			return;
		}
		this.Initialize(global::StringPool.Get(name));
	}

	// Token: 0x060070AF RID: 28847 RVA: 0x0027E944 File Offset: 0x0027CB44
	public void Initialize(uint id)
	{
		this.prefabID = id;
		this.behaviours = base.gameObject.GetComponentsInChildren(typeof(Behaviour), true).OfType<Behaviour>().ToArray<Behaviour>();
		this.rigidbodies = base.gameObject.GetComponentsInChildren<Rigidbody>(true);
		this.colliders = base.gameObject.GetComponentsInChildren<Collider>(true);
		this.lodgroups = base.gameObject.GetComponentsInChildren<LODGroup>(true);
		this.renderers = base.gameObject.GetComponentsInChildren<Renderer>(true);
		this.particles = base.gameObject.GetComponentsInChildren<ParticleSystem>(true);
		if (this.behaviours.Length == 0)
		{
			this.behaviours = Array.Empty<Behaviour>();
		}
		if (this.rigidbodies.Length == 0)
		{
			this.rigidbodies = Array.Empty<Rigidbody>();
		}
		if (this.colliders.Length == 0)
		{
			this.colliders = Array.Empty<Collider>();
		}
		if (this.lodgroups.Length == 0)
		{
			this.lodgroups = Array.Empty<LODGroup>();
		}
		if (this.renderers.Length == 0)
		{
			this.renderers = Array.Empty<Renderer>();
		}
		if (this.particles.Length == 0)
		{
			this.particles = Array.Empty<ParticleSystem>();
		}
		this.behaviourStates = global::ArrayEx.New<bool>(this.behaviours.Length);
		this.rigidbodyStates = global::ArrayEx.New<bool>(this.rigidbodies.Length);
		this.colliderStates = global::ArrayEx.New<bool>(this.colliders.Length);
		this.lodgroupStates = global::ArrayEx.New<bool>(this.lodgroups.Length);
		this.rendererStates = global::ArrayEx.New<bool>(this.renderers.Length);
	}

	// Token: 0x060070B0 RID: 28848 RVA: 0x0027EAB0 File Offset: 0x0027CCB0
	public void EnterPool()
	{
		if (base.transform.parent != null)
		{
			base.transform.SetParent(null, false);
		}
		if (ConVar.Pool.mode <= 1)
		{
			if (base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(false);
				return;
			}
		}
		else
		{
			this.SetBehaviourEnabled(false);
			this.SetComponentEnabled(false);
			if (!base.gameObject.activeSelf)
			{
				base.gameObject.SetActive(true);
			}
		}
	}

	// Token: 0x060070B1 RID: 28849 RVA: 0x0027EB28 File Offset: 0x0027CD28
	public void LeavePool()
	{
		if (ConVar.Pool.mode > 1)
		{
			this.SetComponentEnabled(true);
		}
	}

	// Token: 0x060070B2 RID: 28850 RVA: 0x0027EB3C File Offset: 0x0027CD3C
	public void SetBehaviourEnabled(bool state)
	{
		try
		{
			if (!state)
			{
				for (int i = 0; i < this.behaviours.Length; i++)
				{
					Behaviour behaviour = this.behaviours[i];
					this.behaviourStates[i] = behaviour.enabled;
					behaviour.enabled = false;
				}
				for (int j = 0; j < this.particles.Length; j++)
				{
					ParticleSystem particleSystem = this.particles[j];
					particleSystem.Stop();
					particleSystem.Clear();
				}
			}
			else
			{
				for (int k = 0; k < this.particles.Length; k++)
				{
					ParticleSystem particleSystem2 = this.particles[k];
					if (particleSystem2.playOnAwake)
					{
						particleSystem2.Play();
					}
				}
				for (int l = 0; l < this.behaviours.Length; l++)
				{
					this.behaviours[l].enabled = this.behaviourStates[l];
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"Pooling error: ",
				base.name,
				" (",
				ex.Message,
				")"
			}));
		}
	}

	// Token: 0x060070B3 RID: 28851 RVA: 0x0027EC54 File Offset: 0x0027CE54
	public void SetComponentEnabled(bool state)
	{
		try
		{
			if (!state)
			{
				for (int i = 0; i < this.renderers.Length; i++)
				{
					Renderer renderer = this.renderers[i];
					this.rendererStates[i] = renderer.enabled;
					renderer.enabled = false;
				}
				for (int j = 0; j < this.lodgroups.Length; j++)
				{
					LODGroup lodgroup = this.lodgroups[j];
					this.lodgroupStates[j] = lodgroup.enabled;
					lodgroup.enabled = false;
				}
				for (int k = 0; k < this.colliders.Length; k++)
				{
					Collider collider = this.colliders[k];
					this.colliderStates[k] = collider.enabled;
					collider.enabled = false;
				}
				for (int l = 0; l < this.rigidbodies.Length; l++)
				{
					Rigidbody rigidbody = this.rigidbodies[l];
					this.rigidbodyStates[l] = rigidbody.isKinematic;
					rigidbody.isKinematic = true;
					rigidbody.detectCollisions = false;
				}
			}
			else
			{
				for (int m = 0; m < this.renderers.Length; m++)
				{
					this.renderers[m].enabled = this.rendererStates[m];
				}
				for (int n = 0; n < this.lodgroups.Length; n++)
				{
					this.lodgroups[n].enabled = this.lodgroupStates[n];
				}
				for (int num = 0; num < this.colliders.Length; num++)
				{
					this.colliders[num].enabled = this.colliderStates[num];
				}
				for (int num2 = 0; num2 < this.rigidbodies.Length; num2++)
				{
					Rigidbody rigidbody2 = this.rigidbodies[num2];
					rigidbody2.isKinematic = this.rigidbodyStates[num2];
					rigidbody2.detectCollisions = true;
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"Pooling error: ",
				base.name,
				" (",
				ex.Message,
				")"
			}));
		}
	}

	// Token: 0x04006923 RID: 26915
	[HideInInspector]
	public uint prefabID;

	// Token: 0x04006924 RID: 26916
	[HideInInspector]
	public Behaviour[] behaviours;

	// Token: 0x04006925 RID: 26917
	[HideInInspector]
	public Rigidbody[] rigidbodies;

	// Token: 0x04006926 RID: 26918
	[HideInInspector]
	public Collider[] colliders;

	// Token: 0x04006927 RID: 26919
	[HideInInspector]
	public LODGroup[] lodgroups;

	// Token: 0x04006928 RID: 26920
	[HideInInspector]
	public Renderer[] renderers;

	// Token: 0x04006929 RID: 26921
	[HideInInspector]
	public ParticleSystem[] particles;

	// Token: 0x0400692A RID: 26922
	[HideInInspector]
	public bool[] behaviourStates;

	// Token: 0x0400692B RID: 26923
	[HideInInspector]
	public bool[] rigidbodyStates;

	// Token: 0x0400692C RID: 26924
	[HideInInspector]
	public bool[] colliderStates;

	// Token: 0x0400692D RID: 26925
	[HideInInspector]
	public bool[] lodgroupStates;

	// Token: 0x0400692E RID: 26926
	[HideInInspector]
	public bool[] rendererStates;
}
