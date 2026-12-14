using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine.XR.ARCore;

public class ARStatsDisplay : MonoBehaviour
{
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private ARPointCloudManager pointCloudManager;
    [SerializeField] private Camera arCamera;
    [SerializeField] private TMP_Text statsText;

    void Update()
    {
        if (statsText == null) return;

        int planeCount = planeManager != null ? planeManager.trackables.count : 0;

        int featurePointCount = 0;
        if (pointCloudManager != null)
        {
            foreach (ARPointCloud pointCloud in pointCloudManager.trackables)
            {
                if (pointCloud.positions.HasValue)
                {
                    featurePointCount += pointCloud.positions.Value.Length;
                }
            }
        }

        string posString = "N/A";
        string rotString = "N/A";

        if (arCamera != null)
        {
            Vector3 pos = arCamera.transform.position;
            Vector3 rot = arCamera.transform.eulerAngles;

            posString = $"X: {pos.x:f2}m, Y: {pos.y:F2}m, Z: {pos.z:F2}m";
            rotString = $"X: {rot.x:F1}°, Y: {rot.y:F1}°, Z: {rot.z:F1}°";
        }

        statsText.text = $"Detected planes: {planeCount}\n" +
        $"Feature points: {featurePointCount}\n" +
        $"Camera position: {posString}\n" +
        $"Camera orientation: {rotString}";

    }
}