using System;
using Facepunch;

namespace UnityEngine
{
	// Token: 0x020014E4 RID: 5348
	public static class ComponentEx
	{
		// Token: 0x06007800 RID: 30720 RVA: 0x002A3E08 File Offset: 0x002A2008
		public static T Instantiate<T>(this T component) where T : Component
		{
			return Facepunch.Instantiate.GameObject(component.gameObject, null).GetComponent<T>();
		}

		// Token: 0x06007801 RID: 30721 RVA: 0x002A3E20 File Offset: 0x002A2020
		public static bool HasComponent<T>(this Component component) where T : Component
		{
			return component.GetComponent<T>() != null;
		}

		// Token: 0x06007802 RID: 30722 RVA: 0x002A3E34 File Offset: 0x002A2034
		public static bool? IsEnabled(this Component component)
		{
			Behaviour behaviour = component as Behaviour;
			if (behaviour != null)
			{
				return new bool?(behaviour.enabled);
			}
			Collider collider = component as Collider;
			if (collider != null)
			{
				return new bool?(collider.enabled);
			}
			Renderer renderer = component as Renderer;
			if (renderer != null)
			{
				return new bool?(renderer.enabled);
			}
			ParticleSystem particleSystem = component as ParticleSystem;
			if (particleSystem != null)
			{
				return new bool?(particleSystem.emission.enabled);
			}
			LODGroup lodgroup = component as LODGroup;
			if (lodgroup != null)
			{
				return new bool?(lodgroup.enabled);
			}
			return null;
		}
	}
}
