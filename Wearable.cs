using System;
using System.Collections.Generic;
using System.Linq;
using Facepunch;
using UnityEngine;

// Token: 0x02000BB2 RID: 2994
public class Wearable : MonoBehaviour, global::IItemSetup, IPrefabPreProcess
{
	// Token: 0x170006F9 RID: 1785
	// (get) Token: 0x0600597B RID: 22907 RVA: 0x001FB31C File Offset: 0x001F951C
	public bool stripOccupationCollisions
	{
		get
		{
			return this.stripOccupation > (global::Wearable.OccupationSlots)0;
		}
	}

	// Token: 0x0600597C RID: 22908 RVA: 0x001FB328 File Offset: 0x001F9528
	public void OnItemSetup(global::Item item)
	{
	}

	// Token: 0x0600597D RID: 22909 RVA: 0x001FB32C File Offset: 0x001F952C
	public void OnSetupSkin(ulong skin, global::ItemDefinition definition)
	{
	}

	// Token: 0x170006FA RID: 1786
	// (get) Token: 0x0600597E RID: 22910 RVA: 0x001FB330 File Offset: 0x001F9530
	bool IPrefabPreProcess.CanRunDuringBundling
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600597F RID: 22911 RVA: 0x001FB334 File Offset: 0x001F9534
	public virtual void PreProcess(IPrefabProcessor preProcess, GameObject rootObj, string name, bool serverside, bool clientside, bool bundling)
	{
		foreach (LODGroup lodgroup in base.GetComponentsInChildren<LODGroup>(true))
		{
			lodgroup.SetLODs(global::Wearable.emptyLOD);
			preProcess.RemoveComponent(lodgroup);
		}
	}

	// Token: 0x06005980 RID: 22912 RVA: 0x001FB370 File Offset: 0x001F9570
	public void CacheComponents()
	{
		this.playerModelHairCap = base.GetComponent<global::PlayerModelHairCap>();
		this.playerModelHair = base.GetComponent<global::PlayerModelHair>();
		this.wearableReplacementByRace = base.GetComponent<global::WearableReplacementByRace>();
		this.wearableShadowLod = base.GetComponent<global::WearableShadowLod>();
		base.GetComponentsInChildren<Renderer>(true, this.renderers);
		base.GetComponentsInChildren<global::PlayerModelSkin>(true, this.playerModelSkins);
		base.GetComponentsInChildren<global::BoneRetarget>(true, this.boneRetargets);
		base.GetComponentsInChildren<SkinnedMeshRenderer>(true, this.skinnedRenderers);
		base.GetComponentsInChildren<SkeletonSkin>(true, this.skeletonSkins);
		base.GetComponentsInChildren<global::ComponentInfo>(true, this.componentInfos);
		base.GetComponentsInChildren<global::WearableNotify>(true, this.notifies);
		this.RenderersLod0 = (from x in this.renderers
		where x.gameObject.name.EndsWith("0")
		select x).ToArray<Renderer>();
		this.RenderersLod1 = (from x in this.renderers
		where x.gameObject.name.EndsWith("1")
		select x).ToArray<Renderer>();
		this.RenderersLod2 = (from x in this.renderers
		where x.gameObject.name.EndsWith("2")
		select x).ToArray<Renderer>();
		this.RenderersLod3 = (from x in this.renderers
		where x.gameObject.name.EndsWith("3")
		select x).ToArray<Renderer>();
		this.RenderersLod4 = (from x in this.renderers
		where x.gameObject.name.EndsWith("4")
		select x).ToArray<Renderer>();
		foreach (Renderer renderer in this.renderers)
		{
			renderer.gameObject.AddComponent<global::ObjectMotionVectorFix>();
			renderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
		}
	}

	// Token: 0x06005981 RID: 22913 RVA: 0x001FB564 File Offset: 0x001F9764
	public void StripRig(IPrefabProcessor preProcess, SkinnedMeshRenderer skinnedMeshRenderer)
	{
		if (this.disableRigStripping)
		{
			return;
		}
		Transform transform = skinnedMeshRenderer.FindRig();
		if (transform != null)
		{
			List<Transform> list = Pool.Get<List<Transform>>();
			transform.GetComponentsInChildren<Transform>(list);
			for (int i = list.Count - 1; i >= 0; i--)
			{
				if (preProcess != null)
				{
					preProcess.NominateForDeletion(list[i].gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(list[i].gameObject);
				}
			}
			Pool.FreeUnmanaged<Transform>(ref list);
		}
	}

	// Token: 0x06005982 RID: 22914 RVA: 0x001FB5DC File Offset: 0x001F97DC
	public void SetupRendererCache(IPrefabProcessor preProcess)
	{
	}

	// Token: 0x040046DB RID: 18139
	[global::InspectorFlags]
	public global::Wearable.RemoveSkin removeSkin;

	// Token: 0x040046DC RID: 18140
	[global::InspectorFlags]
	public global::Wearable.RemoveSkin removeSkinFirstPerson;

	// Token: 0x040046DD RID: 18141
	[global::InspectorFlags]
	public global::Wearable.RemoveHair removeHair;

	// Token: 0x040046DE RID: 18142
	[global::InspectorFlags]
	public global::Wearable.DeformHair deformHair;

	// Token: 0x040046DF RID: 18143
	[global::InspectorFlags]
	public global::Wearable.OccupationSlots occupationUnder;

	// Token: 0x040046E0 RID: 18144
	[global::InspectorFlags]
	public global::Wearable.OccupationSlots occupationOver;

	// Token: 0x040046E1 RID: 18145
	[global::InspectorFlags]
	public global::Wearable.OccupationSlots stripOccupation;

	// Token: 0x040046E2 RID: 18146
	public bool IsBackpack;

	// Token: 0x040046E3 RID: 18147
	public bool HideInPlayerPreview;

	// Token: 0x040046E4 RID: 18148
	public bool OnlyShowOnPlayerPreview;

	// Token: 0x040046E5 RID: 18149
	public bool showCensorshipCube;

	// Token: 0x040046E6 RID: 18150
	public bool showCensorshipCubeBreasts;

	// Token: 0x040046E7 RID: 18151
	public bool forceHideCensorshipBreasts;

	// Token: 0x040046E8 RID: 18152
	public string followBone;

	// Token: 0x040046E9 RID: 18153
	public bool disableRigStripping;

	// Token: 0x040046EA RID: 18154
	public bool overrideDownLimit;

	// Token: 0x040046EB RID: 18155
	public float downLimit = 70f;

	// Token: 0x040046EC RID: 18156
	[NonSerialized]
	public bool hasClothingUnderOrOverNotifier;

	// Token: 0x040046ED RID: 18157
	[Range(0f, 1f)]
	public float handcuffsSize;

	// Token: 0x040046EE RID: 18158
	[HideInInspector]
	public global::PlayerModelHair playerModelHair;

	// Token: 0x040046EF RID: 18159
	[HideInInspector]
	public global::PlayerModelHairCap playerModelHairCap;

	// Token: 0x040046F0 RID: 18160
	[HideInInspector]
	public global::WearableReplacementByRace wearableReplacementByRace;

	// Token: 0x040046F1 RID: 18161
	[HideInInspector]
	public global::WearableShadowLod wearableShadowLod;

	// Token: 0x040046F2 RID: 18162
	[HideInInspector]
	public List<Renderer> renderers = new List<Renderer>();

	// Token: 0x040046F3 RID: 18163
	[HideInInspector]
	public List<global::PlayerModelSkin> playerModelSkins = new List<global::PlayerModelSkin>();

	// Token: 0x040046F4 RID: 18164
	[HideInInspector]
	public List<global::BoneRetarget> boneRetargets = new List<global::BoneRetarget>();

	// Token: 0x040046F5 RID: 18165
	[HideInInspector]
	public List<SkinnedMeshRenderer> skinnedRenderers = new List<SkinnedMeshRenderer>();

	// Token: 0x040046F6 RID: 18166
	[HideInInspector]
	public List<SkeletonSkin> skeletonSkins = new List<SkeletonSkin>();

	// Token: 0x040046F7 RID: 18167
	[HideInInspector]
	public List<global::ComponentInfo> componentInfos = new List<global::ComponentInfo>();

	// Token: 0x040046F8 RID: 18168
	[HideInInspector]
	public List<global::WearableNotify> notifies = new List<global::WearableNotify>();

	// Token: 0x040046F9 RID: 18169
	public bool HideInEyesView;

	// Token: 0x040046FA RID: 18170
	[Tooltip("If this is true, we'll hide this item in the first person view. Usually done for items that you definitely won't see in first person view, like facemasks and hats.")]
	[Header("First Person Legs")]
	public bool HideInFirstPerson;

	// Token: 0x040046FB RID: 18171
	[Tooltip("Use this if the clothing item clips into the player view. It'll push the chest legs model backwards.")]
	[Range(0f, 5f)]
	public float ExtraLeanBack;

	// Token: 0x040046FC RID: 18172
	[Tooltip("Enable this to check for BoneRetargets which need to be preserved in first person view")]
	public bool PreserveBones;

	// Token: 0x040046FD RID: 18173
	public bool LegFade;

	// Token: 0x040046FE RID: 18174
	public Renderer[] RenderersLod0;

	// Token: 0x040046FF RID: 18175
	public Renderer[] RenderersLod1;

	// Token: 0x04004700 RID: 18176
	public Renderer[] RenderersLod2;

	// Token: 0x04004701 RID: 18177
	public Renderer[] RenderersLod3;

	// Token: 0x04004702 RID: 18178
	public Renderer[] RenderersLod4;

	// Token: 0x04004703 RID: 18179
	public Renderer[] SkipInFirstPersonLegs;

	// Token: 0x04004704 RID: 18180
	private static LOD[] emptyLOD = new LOD[1];

	// Token: 0x04004705 RID: 18181
	public global::Wearable.PartRandomizer[] randomParts;

	// Token: 0x02000BB3 RID: 2995
	[Flags]
	public enum RemoveSkin
	{
		// Token: 0x04004707 RID: 18183
		Torso = 1,
		// Token: 0x04004708 RID: 18184
		Feet = 2,
		// Token: 0x04004709 RID: 18185
		Hands = 4,
		// Token: 0x0400470A RID: 18186
		Legs = 8,
		// Token: 0x0400470B RID: 18187
		Head = 16
	}

	// Token: 0x02000BB4 RID: 2996
	[Flags]
	public enum RemoveHair
	{
		// Token: 0x0400470D RID: 18189
		Head = 1,
		// Token: 0x0400470E RID: 18190
		Eyebrow = 2,
		// Token: 0x0400470F RID: 18191
		Facial = 4,
		// Token: 0x04004710 RID: 18192
		Armpit = 8,
		// Token: 0x04004711 RID: 18193
		Pubic = 16
	}

	// Token: 0x02000BB5 RID: 2997
	[Flags]
	public enum DeformHair
	{
		// Token: 0x04004713 RID: 18195
		None = 0,
		// Token: 0x04004714 RID: 18196
		BaseballCap = 1,
		// Token: 0x04004715 RID: 18197
		BoonieHat = 2,
		// Token: 0x04004716 RID: 18198
		CandleHat = 3,
		// Token: 0x04004717 RID: 18199
		MinersHat = 4,
		// Token: 0x04004718 RID: 18200
		WoodHelmet = 5
	}

	// Token: 0x02000BB6 RID: 2998
	[Flags]
	public enum OccupationSlots
	{
		// Token: 0x0400471A RID: 18202
		HeadTop = 1,
		// Token: 0x0400471B RID: 18203
		Face = 2,
		// Token: 0x0400471C RID: 18204
		HeadBack = 4,
		// Token: 0x0400471D RID: 18205
		TorsoFront = 8,
		// Token: 0x0400471E RID: 18206
		TorsoBack = 16,
		// Token: 0x0400471F RID: 18207
		LeftShoulder = 32,
		// Token: 0x04004720 RID: 18208
		RightShoulder = 64,
		// Token: 0x04004721 RID: 18209
		LeftArm = 128,
		// Token: 0x04004722 RID: 18210
		RightArm = 256,
		// Token: 0x04004723 RID: 18211
		LeftHand = 512,
		// Token: 0x04004724 RID: 18212
		RightHand = 1024,
		// Token: 0x04004725 RID: 18213
		Groin = 2048,
		// Token: 0x04004726 RID: 18214
		Bum = 4096,
		// Token: 0x04004727 RID: 18215
		LeftKnee = 8192,
		// Token: 0x04004728 RID: 18216
		RightKnee = 16384,
		// Token: 0x04004729 RID: 18217
		LeftLeg = 32768,
		// Token: 0x0400472A RID: 18218
		RightLeg = 65536,
		// Token: 0x0400472B RID: 18219
		LeftFoot = 131072,
		// Token: 0x0400472C RID: 18220
		RightFoot = 262144,
		// Token: 0x0400472D RID: 18221
		Mouth = 524288,
		// Token: 0x0400472E RID: 18222
		Eyes = 1048576,
		// Token: 0x0400472F RID: 18223
		Back = 2097152
	}

	// Token: 0x02000BB7 RID: 2999
	[Serializable]
	public struct PartRandomizer
	{
		// Token: 0x04004730 RID: 18224
		public global::Wearable.PartCollection[] groups;
	}

	// Token: 0x02000BB8 RID: 3000
	[Serializable]
	public struct PartCollection
	{
		// Token: 0x04004731 RID: 18225
		public GameObject[] parts;
	}
}
