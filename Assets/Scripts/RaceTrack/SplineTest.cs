using UnityEngine;
using UnityEngine.Splines;

public class SplineTest : MonoBehaviour
{
    public SplineContainer track;
    public float progress;
    public float speed = 0.1f;

    // Update is called once per frame
    void Update()
    {
        Debug.Log("running!");
        Debug.Log(track.CalculateLength());
        
        progress += speed * Time.deltaTime;

        if(progress > 1f)
        {
            progress -= 1f;
        }

        Vector3 position = track.EvaluatePosition(progress);
        Vector3 tangent = track.EvaluateTangent(progress);

        transform.position = position;

        if(tangent != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(tangent);
        }
    }
}
