using UnityEngine;
using UnityEngine.Splines;

public class HorseMovement : MonoBehaviour
{
    public SplineContainer track;
    public HorseRacer racer;
    public float laneOffset = 0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void LateUpdate()
    {
        float trackLength = track.CalculateLength();
        float progress = (racer.distance % trackLength) / trackLength;

        Vector3 position = track.EvaluatePosition(progress);
        Vector3 tangent = track.EvaluateTangent(progress);
        Vector3 side = Vector3.Cross(Vector3.up, tangent.normalized);

        transform.position = position + side * laneOffset;
        transform.rotation = Quaternion.LookRotation(tangent);
    }
}
