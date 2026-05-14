using System;
using UnityEngine;

// Token: 0x02000EE7 RID: 3815
public class SubsurfaceProfile : ScriptableObject
{
	// Token: 0x170007DC RID: 2012
	// (get) Token: 0x060065AB RID: 26027 RVA: 0x00249ED8 File Offset: 0x002480D8
	public static Texture2D Texture
	{
		get
		{
			if (global::SubsurfaceProfile.profileTexture == null)
			{
				return null;
			}
			return global::SubsurfaceProfile.profileTexture.Texture;
		}
	}

	// Token: 0x170007DD RID: 2013
	// (get) Token: 0x060065AC RID: 26028 RVA: 0x00249EF0 File Offset: 0x002480F0
	public static Vector4[] TransmissionTints
	{
		get
		{
			if (global::SubsurfaceProfile.profileTexture == null)
			{
				return null;
			}
			return global::SubsurfaceProfile.profileTexture.TransmissionTints;
		}
	}

	// Token: 0x170007DE RID: 2014
	// (get) Token: 0x060065AD RID: 26029 RVA: 0x00249F08 File Offset: 0x00248108
	// (set) Token: 0x060065AE RID: 26030 RVA: 0x00249F10 File Offset: 0x00248110
	public int Id
	{
		get
		{
			return this.id;
		}
		set
		{
			this.id = value;
		}
	}

	// Token: 0x060065AF RID: 26031 RVA: 0x00249F1C File Offset: 0x0024811C
	private void OnEnable()
	{
		global::SubsurfaceProfile.profileTexture.AddProfile(this);
	}

	// Token: 0x040054DC RID: 21724
	private static global::SubsurfaceProfileTexture profileTexture = new global::SubsurfaceProfileTexture();

	// Token: 0x040054DD RID: 21725
	public global::SubsurfaceProfileData Data = global::SubsurfaceProfileData.Default;

	// Token: 0x040054DE RID: 21726
	private int id = -1;
}
