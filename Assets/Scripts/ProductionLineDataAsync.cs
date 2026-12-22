using Newtonsoft.Json;
using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ProductionLineDataAsync : MonoBehaviour
{
    public string dataUrl;
    public RobotController robot01;

    [Min(1f)]
    public float pollingInterval = 5;


    private async void Start()
    {
        using var tokenStopSource = CancellationTokenSource.CreateLinkedTokenSource(
            destroyCancellationToken, // срабатывает при удалении объекта со сцены.
            Application.exitCancellationToken); // срабатывает при выходе из Play Mode.

        var token = tokenStopSource.Token;

        try
        {
            while (!token.IsCancellationRequested)
            {
                await RequestDataAsync(token);
                await Task.Delay(TimeSpan.FromSeconds((pollingInterval)), token);
            }
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {

        }
    }

    private async Task RequestDataAsync(CancellationToken token)
    {
        if (string.IsNullOrWhiteSpace(dataUrl))
            return;

        using var request = UnityWebRequest.Get(dataUrl);

        await Awaitable.FromAsyncOperation(request.SendWebRequest(), token);

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"Ошибка загрузки JSON: {request.error}", this);
            return;
        }

        ApplySettings(request.downloadHandler.text);
    }

    private void ApplySettings(string json)
    {
        RobotConfig robot;

        try
        {
            robot = JsonConvert.DeserializeObject<LineConfig>(json)?.productionLine?.robot01;
        }
        catch (JsonException exception)
        {
            Debug.LogWarning($"Ошибка чтения JSON: {exception.Message}");
            return;
        }

        if (robot == null)
            return;

        if (robot.mode == "maintenance")
            robot01.SetMaintenance(true);
        else if (robot.mode == "working")
            robot01.SetMaintenance(false);

        robot01.SetStatus(robot.status);
    }

    [Serializable]
    public class LineConfig
    {
        public ProductionLineConfig productionLine;
    }

    [Serializable]
    public class ProductionLineConfig
    {
        public RobotConfig robot01;
    }

    [Serializable]
    public class RobotConfig
    {
        public string mode;
        public string status;
    }
}
