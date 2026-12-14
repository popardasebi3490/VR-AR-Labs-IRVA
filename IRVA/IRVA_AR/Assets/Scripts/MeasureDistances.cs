using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using TMPro;

/// <summary>
/// Listens for touch events and performs an AR raycast from the screen touch point.
/// AR raycasts will only hit detected trackables like feature points and planes.
///
/// If a raycast hits a trackable, the <see cref="pointPrefab"/> is instantiated
/// and moved to the hit position. Then, the <see cref="linePrefab"/> is instantiated,
/// scaled and placed between the last two points added on screen. The <see cref="textPrefab"/>
/// is also instantiated above the <see cref="linePrefab"/> to show the distance between the
/// last two points. The total distance is displayed on a canvas.
/// </summary>
[RequireComponent(typeof(ARRaycastManager))]
public class MeasureDistances : MonoBehaviour
{
    /// <summary>
    /// The object instantiated as a result of a successful raycast intersection with a plane.
    /// </summary>
    public GameObject spawnedObject { get; private set; }

    /// <summary>
    /// The first-person camera being used to render the passthrough camera image (i.e. AR
    /// background).
    /// </summary>
    public Camera FirstPersonCamera;

    /// <summary>
    /// A prefab to place when a raycast from a user touch hits a plane.
    /// </summary>
    public GameObject pointPrefab;

    /// <summary>
    /// A prefab to place to unite two adiacent points.
    /// </summary>
    public GameObject linePrefab;

    /// <summary>
    /// A prefab to place to display the distance between two adiacent points.
    /// </summary>
    public TMP_Text textPrefab;

    /// <summary>
    /// The canvas needed to display text on screen.
    /// </summary>
    public Canvas parent;

    /// <summary>
    /// A list of all added points on screen.
    /// </summary>
    public List<GameObject> points = new List<GameObject>();

    public List<GameObject> lines = new List<GameObject>();

    /// <summary>
    /// A list of distances of adiacent points on screen.
    /// </summary>
    public List<TMP_Text> distances = new List<TMP_Text>();

    /// <summary>
    /// The total distance of all points on screen.
    /// </summary>
    public TMP_Text totalDistance;
    float distanceSum = 0;

    private GameObject selectedPoint = null;
    private Renderer selectedRenderer = null;
    private Color originalColor;

    void Awake()
    {
        m_RaycastManager = GetComponent<ARRaycastManager>();
    }

    void Update()
    {
        /* The distance between two points needs to always be placed near the two points.
- If we move the phone screen the text will also move (the text is fixed on canvas
- and the canvas always follows the phone screen),
- so we need to update the position on screen for each distance displayed.
         */
        for (int i = 0; i < distances.Count; i++)
        {
            /* TODO 2.3 Update text position - SOLVE THIS AFTER TESTING 2.1 - 2.2 AND NOTICE THE DIFFERENCES */

            var currentPoint = points[i];
            var nextPoint = points[i + 1];

            var center = (currentPoint.transform.position + nextPoint.transform.position) / 2.0f;

            distances[i].transform.position = Camera.main.WorldToScreenPoint(center);
        }

        if (Input.touchCount < 1)
            return;

        Touch touch = Input.GetTouch(0);
        Vector2 touchPosition = touch.position;

        if (touch.phase == TouchPhase.Began)
        {
            Camera cam = FirstPersonCamera != null ? FirstPersonCamera : Camera.main;
            Ray ray = cam.ScreenPointToRay(touchPosition);
            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                GameObject existingPoint = FindPointInHierarchy(hit.collider.transform);
                if (existingPoint != null)
                {
                    SelectPoint(existingPoint);
                    return;
                }
            }

            if (m_RaycastManager.Raycast(touchPosition, s_Hits, TrackableType.PlaneWithinPolygon))
            {
                /* Raycast hits are sorted by distance, so the first one
- will be the closest hit.
                 */
                var hitPose = s_Hits[0].pose;
                spawnedObject = Instantiate(pointPrefab, hitPose.position, hitPose.rotation);

                /* Add a point to the list of points */
                points.Add(spawnedObject);

                /* If there is more than one point on screen, we can compute the distance */
                if (points.Count > 1)
                {
                    /* Draw a line between the last two added points */
                    /* TODO 1.1 Instantiate linePrefab */
                    GameObject line = Instantiate(linePrefab);
                    lines.Add(line);
                    /* TODO 1.2 Set the position at half the distance between the last two added points */
                    line.transform.position = (points[points.Count - 1].transform.position + points[points.Count - 2].transform.position) / 2.0f;
                    /* TODO 1.3 Set rotation: use LookAt function to make the line oriented between the two points */
                    line.transform.LookAt(points[^1].transform.position, hitPose.up);

                    float lastPointDistance = Vector3.Distance(points[^1].transform.position, points[^2].transform.position);
                    /* TODO 1.4 Set scale: two fixed numbers on ox and oy axis, the distance between the two points on oz axis */
                    line.transform.localScale = new Vector3(0.5f, 0.5f, lastPointDistance * 20.0f); /* !0.5 can be changed to whatever value we want
- !In order to correctly, set the oz axis pay attention
- to the structure of the used prefab
                                                                                */

                    /* TODO 1.5 Add an anchor to the line - SOLVE THIS AFTER TESTING 1.1 - 1.4 AND NOTICE THE DIFFERENCES */
                    line.AddComponent<ARAnchor>();

                    /* Show on each line the distance */
                    /* Instantiate textPrefab */
                    TMP_Text partialDistance = Instantiate(textPrefab);
                    /* Set the canvas as parent so that the text is displayed on screen */
                    partialDistance.transform.SetParent(parent.transform);
                    /* Set the position of the text on screen */
                    partialDistance.transform.position = Camera.main.WorldToScreenPoint(new Vector3(line.transform.position.x,
                        line.transform.position.y, line.transform.position.z));
                    /* TODO 2.1 Compute the distance between the last two added points */
                    float distance = lastPointDistance;
                    /* TODO 2.2 Add the distance to our distances list */
                    partialDistance.text = distance.ToString();
                    distances.Add(partialDistance);

                    /* TODO 3 Update the total distance */
                    distanceSum += distance;
                    totalDistance.text = $"Total distance: {distanceSum}\n";
                }
            }
        }
        else if ((touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary) && selectedPoint != null)
        {
            if (m_RaycastManager.Raycast(touchPosition, s_Hits, TrackableType.PlaneWithinPolygon))
            {
                var hitPose = s_Hits[0].pose;
                selectedPoint.transform.position = hitPose.position;

                int idx = points.IndexOf(selectedPoint);

                if (idx > 0)
                    UpdateSegment(idx - 1, hitPose.up);

                if (idx < points.Count - 1)
                    UpdateSegment(idx, hitPose.up);

                RecalculateTotalDistance();
            }
        }
        else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            if (selectedPoint != null)
            {
                DeselectPoint();
            }
        }
    }

    void UpdateSegment(int segmentIndex, Vector3 upVector)
    {
        GameObject p1 = points[segmentIndex];
        GameObject p2 = points[segmentIndex + 1];
        GameObject line = lines[segmentIndex];

        ARAnchor anchor = line.GetComponent<ARAnchor>();
        if (anchor != null)
            Destroy(anchor);

        line.transform.position = (p1.transform.position + p2.transform.position) / 2.0f;
        line.transform.LookAt(p2.transform.position, upVector);

        float dist = Vector3.Distance(p1.transform.position, p2.transform.position);
        line.transform.localScale = new Vector3(0.5f, 0.5f, dist * 20.0f);

        distances[segmentIndex].text = dist.ToString();
    }

    void RecalculateTotalDistance()
    {
        distanceSum = 0f;
        for (int i = 0; i < points.Count - 1; i++)
        {
            distanceSum += Vector3.Distance(points[i].transform.position, points[i + 1].transform.position);
        }
        totalDistance.text = $"Total distance: {distanceSum}\n";
    }

    void SelectPoint(GameObject point)
    {
        selectedPoint = point;
        selectedRenderer = point.GetComponentInChildren<Renderer>();
        if (selectedRenderer != null)
        {
            originalColor = selectedRenderer.material.color;
            selectedRenderer.material.color = Color.yellow;
        }
    }

    void DeselectPoint()
    {
        int idx = points.IndexOf(selectedPoint);

        if (idx > 0 && lines[idx - 1].GetComponent<ARAnchor>() == null)
            lines[idx - 1].AddComponent<ARAnchor>();

        if (idx < points.Count - 1 && lines[idx].GetComponent<ARAnchor>() == null)
            lines[idx].AddComponent<ARAnchor>();

        if (selectedRenderer != null)
            selectedRenderer.material.color = originalColor;

        selectedPoint = null;
        selectedRenderer = null;
    }

    GameObject FindPointInHierarchy(Transform hitTransform)
    {
        while (hitTransform != null)
        {
            if (points.Contains(hitTransform.gameObject))
                return hitTransform.gameObject;
            hitTransform = hitTransform.parent;
        }
        return null;
    }

    static List<ARRaycastHit> s_Hits = new List<ARRaycastHit>();

    ARRaycastManager m_RaycastManager;
}