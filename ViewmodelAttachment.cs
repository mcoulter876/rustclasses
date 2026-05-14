using System;

// Token: 0x0200131F RID: 4895
public class ViewmodelAttachment : global::EntityComponent<global::BaseEntity>, IClientComponent, global::IViewModeChanged, global::IViewModelUpdated
{
	// Token: 0x04006A10 RID: 27152
	public global::GameObjectRef modelObject;

	// Token: 0x04006A11 RID: 27153
	public string targetBone;

	// Token: 0x04006A12 RID: 27154
	public bool hideViewModelIronSights;

	// Token: 0x04006A13 RID: 27155
	public global::ViewmodelAttachment.AttachmentType attachmentType;

	// Token: 0x02001320 RID: 4896
	public enum AttachmentType
	{
		// Token: 0x04006A15 RID: 27157
		None,
		// Token: 0x04006A16 RID: 27158
		Scope8x,
		// Token: 0x04006A17 RID: 27159
		SmallScope,
		// Token: 0x04006A18 RID: 27160
		BurstModule,
		// Token: 0x04006A19 RID: 27161
		ExtendedMags,
		// Token: 0x04006A1A RID: 27162
		Flashlight,
		// Token: 0x04006A1B RID: 27163
		Holosight,
		// Token: 0x04006A1C RID: 27164
		LaserSight,
		// Token: 0x04006A1D RID: 27165
		MuzzleBoost,
		// Token: 0x04006A1E RID: 27166
		MuzzleBrake,
		// Token: 0x04006A1F RID: 27167
		RedDotSight,
		// Token: 0x04006A20 RID: 27168
		Silencer
	}
}
