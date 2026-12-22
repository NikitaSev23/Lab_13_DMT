using System;
using System.Collections;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.Networking;

public class ProductionLineData : MonoBehaviour
{
    public string url;
    public RobotController robot01;

    [Min(1f)] 
    public float pollingInterval = 5f;

    private IEnumerator Start()
    {
        while (true)
        {
            yield return ReadJson();
            yield return new WaitForSecondsRealtime(pollingInterval);
        }
    }

    private IEnumerator ReadJson()
    {
        if (string.IsNullOrWhiteSpace(url))
            yield break;

        using var request = UnityWebRequest.Get(url);
        //request.timeout = 10;

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogWarning($"Ошибка загрузки JSON: {request.error}");
            yield break;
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
