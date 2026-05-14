using System;
using CompanionServer.Cameras;
using Facepunch;
using ProtoBuf;
using UnityEngine;

namespace CompanionServer.Handlers
{
	// Token: 0x02001402 RID: 5122
	public class CameraInput : BaseHandler<AppCameraInput>
	{
		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06007575 RID: 30069 RVA: 0x00295464 File Offset: 0x00293664
		protected override double TokenCost
		{
			get
			{
				return 0.01;
			}
		}

		// Token: 0x06007576 RID: 30070 RVA: 0x00295470 File Offset: 0x00293670
		public override void Execute()
		{
			if (!CompanionServer.Cameras.CameraRenderer.enabled)
			{
				base.SendError("not_enabled");
				return;
			}
			if (base.Client.CurrentCamera == null || !base.Client.IsControllingCamera)
			{
				base.SendError("no_camera");
				return;
			}
			global::InputState inputState = base.Client.InputState;
			if (inputState == null)
			{
				inputState = new global::InputState();
				base.Client.InputState = inputState;
			}
			InputMessage inputMessage = Pool.Get<InputMessage>();
			inputMessage.buttons = base.Proto.buttons;
			inputMessage.mouseDelta = CameraInput.Sanitize(base.Proto.mouseDelta);
			inputMessage.aimAngles = Vector3.zero;
			inputState.Flip(inputMessage);
			Pool.Free<InputMessage>(ref inputMessage);
			base.Client.CurrentCamera.UserInput(inputState, new global::CameraViewerId(base.Client.ControllingSteamId, base.Client.ConnectionId));
			base.SendSuccess();
		}

		// Token: 0x06007577 RID: 30071 RVA: 0x00295554 File Offset: 0x00293754
		private static Vector3 Sanitize(Vector3 value)
		{
			return new Vector3(CameraInput.Sanitize(value.x), CameraInput.Sanitize(value.y), CameraInput.Sanitize(value.z));
		}

		// Token: 0x06007578 RID: 30072 RVA: 0x0029557C File Offset: 0x0029377C
		private static float Sanitize(float value)
		{
			if (float.IsNaN(value) || float.IsInfinity(value))
			{
				return 0f;
			}
			return Mathf.Clamp(value, -100f, 100f);
		}
	}
}
