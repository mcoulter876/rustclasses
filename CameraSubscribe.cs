using System;
using CompanionServer.Cameras;
using Facepunch;
using ProtoBuf;
using UnityEngine;

namespace CompanionServer.Handlers
{
	// Token: 0x02001403 RID: 5123
	public class CameraSubscribe : BasePlayerHandler<AppCameraSubscribe>
	{
		// Token: 0x0600757A RID: 30074 RVA: 0x002955AC File Offset: 0x002937AC
		public override void Execute()
		{
			if (!CompanionServer.Cameras.CameraRenderer.enabled)
			{
				base.SendError("not_enabled");
				return;
			}
			CameraRendererManager instance = SingletonComponent<CameraRendererManager>.Instance;
			if (instance == null)
			{
				base.SendError("server_error");
				return;
			}
			if (string.IsNullOrEmpty(base.Proto.cameraId))
			{
				base.Client.EndViewing();
				base.SendError("invalid_id");
				return;
			}
			if (!base.Player.IsValid())
			{
				base.Client.EndViewing();
				base.SendError("no_player");
				return;
			}
			if (base.Player.IsConnected)
			{
				base.Client.EndViewing();
				base.SendError("player_online");
				return;
			}
			global::IRemoteControllable remoteControllable = global::RemoteControlEntity.FindByID(base.Proto.cameraId);
			if (remoteControllable == null || !remoteControllable.CanControl(base.UserId))
			{
				base.Client.EndViewing();
				base.SendError("not_found");
				return;
			}
			global::CCTV_RC cctv_RC = remoteControllable as global::CCTV_RC;
			if (cctv_RC != null && cctv_RC.IsStatic())
			{
				base.Client.EndViewing();
				base.SendError("access_denied");
				return;
			}
			global::BaseEntity ent = remoteControllable.GetEnt();
			if (!ent.IsValid())
			{
				base.Client.EndViewing();
				base.SendError("not_found");
				return;
			}
			if (Vector3.Distance(base.Player.transform.position, ent.transform.position) >= remoteControllable.MaxRange)
			{
				base.Client.EndViewing();
				base.SendError("not_found");
				return;
			}
			if (!base.Client.BeginViewing(remoteControllable))
			{
				base.Client.EndViewing();
				base.SendError("not_found");
				return;
			}
			instance.StartRendering(remoteControllable);
			AppResponse appResponse = Pool.Get<AppResponse>();
			AppCameraInfo appCameraInfo = Pool.Get<AppCameraInfo>();
			appCameraInfo.width = CompanionServer.Cameras.CameraRenderer.width;
			appCameraInfo.height = CompanionServer.Cameras.CameraRenderer.height;
			appCameraInfo.nearPlane = CompanionServer.Cameras.CameraRenderer.nearPlane;
			appCameraInfo.farPlane = CompanionServer.Cameras.CameraRenderer.farPlane;
			appCameraInfo.controlFlags = (int)(base.Client.IsControllingCamera ? remoteControllable.RequiredControls : global::RemoteControllableControls.None);
			appResponse.cameraSubscribeInfo = appCameraInfo;
			base.Send(appResponse);
		}
	}
}
