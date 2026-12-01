using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using UnityEngine;

public class NavAgent : Agent
{
    public Transform goal;
    public float moveForce = 10f;

    Rigidbody rb;
    float prevDist;

    public override void Initialize()
    {
        rb = GetComponent<Rigidbody>();
    }

    public override void OnEpisodeBegin()
    {
        // Reset physics (use rb.velocity on Unity versions before 6)
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // Random start and goal positions (local to TrainingArea)
        transform.localPosition = new Vector3(Random.Range(-4f, 4f), 0.5f, -8f);
        goal.localPosition      = new Vector3(Random.Range(-4f, 4f), 0.5f,  8f);

        prevDist = Vector3.Distance(transform.localPosition, goal.localPosition);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        sensor.AddObservation(transform.localPosition);                      // 3
        sensor.AddObservation(goal.localPosition - transform.localPosition); // 3
        sensor.AddObservation(rb.linearVelocity);                            // 3
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        float x = Mathf.Clamp(actions.ContinuousActions[0], -1f, 1f);
        float z = Mathf.Clamp(actions.ContinuousActions[1], -1f, 1f);
        rb.AddForce(new Vector3(x, 0f, z) * moveForce);

        float d = Vector3.Distance(transform.localPosition, goal.localPosition);
        AddReward(prevDist - d);   // progress toward goal
        AddReward(-0.001f);        // small time penalty
        prevDist = d;

        if (d < 1.2f)
        {
            AddReward(1f);
            EndEpisode();
        }
        else if (transform.localPosition.y < -1f)
        {
            AddReward(-1f);
            EndEpisode();
        }
    }

    void OnCollisionEnter(Collision c)
    {
        if (c.gameObject.CompareTag("Obstacle"))
        {
            AddReward(-0.5f);
            EndEpisode();
        }
    }

    // Lets you drive the agent with the keyboard for testing
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var a = actionsOut.ContinuousActions;
        a[0] = Input.GetAxis("Horizontal");
        a[1] = Input.GetAxis("Vertical");
    }
}