using Fantasy;
using Fantasy.Async;
using Fantasy.Network;
using Lockstep.Client;
using ns;
using System;
using UnityEngine;

public class NetworkManager : MonoBehaviour
{
    // Radmin VPN address of the machine hosting the server.
    private const string ServerAddress = "26.61.14.186";
    private Session _session;
    private bool _isConnecting;
    private bool _isLeaving;

    public bool IsInMatch => _session != null && !_session.IsDisposed;

    private void Update()
    {
        if (!IsInMatch) return;
        _session.Scene.GetComponent<FSManagerComment>()?.AdvancePrediction(Time.unscaledDeltaTime);
    }

    public async void EnterMatch(string playerName)
    {
        if (_isConnecting || _isLeaving || IsInMatch) return;
        if (!enabled) enabled = true;
        _isConnecting = true;

        try
        {
            _session = await Runtime.Connect(
                ServerAddress, 20000,
                FantasyRuntime.NetworkProtocolType.KCP,
                isHttps: false,
                connectTimeout: 5000,
                enableHeartbeat: true,
                heartbeatInterval: 2000,
                heartbeatTimeOut: 30000,
                heartbeatTimeOutInterval: 5000,
                maxPingSamples: 4,
                onConnectComplete: () => Debug.Log("连接成功"),
                onConnectFail: () => Debug.LogError("连接失败"),
                onConnectDisconnect: () => Debug.Log("断线了")
            );

            if (_session == null || _session.IsDisposed)
            {
                _session = null;
                FindObjectOfType<LoginPanel>()?.ShowStatus("连接服务器失败");
                return;
            }

            UnitManageComponent unitManager = _session.Scene.GetOrAddComponent<UnitManageComponent>();
            FSManagerComment frameManager = _session.Scene.GetOrAddComponent<FSManagerComment>();
            unitManager.Clear();

            Vector3 spawn = PlayerCreate.Instance.StartPoint != null
                ? PlayerCreate.Instance.StartPoint.position
                : Vector3.zero;
            G2C_EnterGameResponse response = await _session.C2G_EnterGameRequest(
                playerName,
                Mathf.RoundToInt(spawn.x * 10000f),
                Mathf.RoundToInt(spawn.y * 10000f),
                Mathf.RoundToInt(spawn.z * 10000f));

            if (response == null || response.ErrorCode != 0)
            {
                Debug.LogError($"进入游戏失败，ErrorCode = {response?.ErrorCode}");
                await DisposeSession();
                FindObjectOfType<LoginPanel>()?.ShowStatus("进入游戏失败，请重试");
                return;
            }

            frameManager.SetInitialFrame(response.FrameID);
            unitManager.SetSelf(response.UnitId);
            FindObjectOfType<ReplayMenuController>()?.OnMatchStarted();
        }
        catch (Exception exception)
        {
            Debug.LogError($"进入游戏时发生错误：{exception}");
            await DisposeSession();
            FindObjectOfType<LoginPanel>()?.ShowStatus("连接或加入失败，请重试");
        }
        finally
        {
            _isConnecting = false;
        }
    }

    public async void LeaveMatch()
    {
        if (_isLeaving) return;
        _isLeaving = true;
        ReplayManager.Instance?.FinishRecording();

        try
        {
            if (IsInMatch)
            {
                Unit unit = _session.Scene.GetComponent<UnitManageComponent>()?.GetSelf();
                if (unit != null)
                {
                    await _session.C2G_ClientQuit(unit.UnitId);
                }

                _session.Scene.GetComponent<UnitManageComponent>()?.Clear();
                _session.Dispose();
                _session = null;
            }
        }
        catch (Exception exception)
        {
            Debug.LogError($"退出对局时发生错误：{exception}");
            await DisposeSession();
        }
        finally
        {
            _isLeaving = false;
            FindObjectOfType<ReplayMenuController>()?.OnReturnedToMenu();
        }
    }

    private async FTask DisposeSession()
    {
        if (_session == null) return;
        try
        {
            _session.Scene.GetComponent<UnitManageComponent>()?.Clear();
            _session.Dispose();
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"清理网络会话时发生错误：{exception.Message}");
        }
        _session = null;
        await FTask.CompletedTask;
    }

    private async void OnApplicationQuit()
    {
        ReplayManager.Instance?.FinishRecording();
        if (!IsInMatch) return;

        try
        {
            Unit unit = _session.Scene.GetComponent<UnitManageComponent>()?.GetSelf();
            if (unit != null)
            {
                // Best effort during application shutdown; the explicit leave button awaits the RPC.
                await _session.C2G_ClientQuit(unit.UnitId);
            }
        }
        catch (Exception exception)
        {
            Debug.LogWarning($"应用退出时通知服务器失败：{exception.Message}");
        }
    }
}
