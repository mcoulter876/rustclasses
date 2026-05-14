using System;
using UnityEngine;

// Token: 0x02000341 RID: 833
public interface IRemoteControllable
{
	// Token: 0x060033D5 RID: 13269
	Transform GetEyes();

	// Token: 0x060033D6 RID: 13270
	float GetFovScale();

	// Token: 0x060033D7 RID: 13271
	global::BaseEntity GetEnt();

	// Token: 0x060033D8 RID: 13272
	string GetIdentifier();

	// Token: 0x060033D9 RID: 13273
	float Health();

	// Token: 0x060033DA RID: 13274
	float MaxHealth();

	// Token: 0x060033DB RID: 13275
	void UpdateIdentifier(string newID, bool clientSend = false);

	// Token: 0x060033DC RID: 13276
	void RCSetup();

	// Token: 0x060033DD RID: 13277
	void RCShutdown();

	// Token: 0x060033DE RID: 13278
	bool CanControl(ulong playerID);

	// Token: 0x170003AA RID: 938
	// (get) Token: 0x060033DF RID: 13279
	bool RequiresMouse { get; }

	// Token: 0x170003AB RID: 939
	// (get) Token: 0x060033E0 RID: 13280
	float MaxRange { get; }

	// Token: 0x170003AC RID: 940
	// (get) Token: 0x060033E1 RID: 13281
	global::RemoteControllableControls RequiredControls { get; }

	// Token: 0x170003AD RID: 941
	// (get) Token: 0x060033E2 RID: 13282
	global::CameraViewerId? ControllingViewerId { get; }

	// Token: 0x060033E3 RID: 13283
	void UserInput(global::InputState inputState, global::CameraViewerId viewerID);

	// Token: 0x060033E4 RID: 13284
	bool InitializeControl(global::CameraViewerId viewerID);

	// Token: 0x060033E5 RID: 13285
	void StopControl(global::CameraViewerId viewerID);

	// Token: 0x170003AE RID: 942
	// (get) Token: 0x060033E6 RID: 13286
	bool CanPing { get; }
}
