using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class Drive : MonoBehaviour
{
    public float topSpeed = 12, acceleration = 7, turnRate = 95;
    public Transform chaseCamera;
    Rigidbody car;
    Vector3 start;

    void Awake()
    {
        car = GetComponent<Rigidbody>();
        start = car.position;
        // The controller handles braking. Prevent ground friction from stalling the car.
        GetComponent<BoxCollider>().material = new PhysicMaterial
        {
            staticFriction = 0, dynamicFriction = 0,
            frictionCombine = PhysicMaterialCombine.Minimum
        };
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            car.position = start;
            car.rotation = Quaternion.identity;
            car.velocity = Vector3.zero;
            car.angularVelocity = Vector3.zero;
        }
    }

    int Key(KeyCode letter, KeyCode arrow)
    {
        return Input.GetKey(letter) || Input.GetKey(arrow) ? 1 : 0;
    }

    void FixedUpdate()
    {
        float throttle = Key(KeyCode.W, KeyCode.UpArrow) - Key(KeyCode.S, KeyCode.DownArrow);
        float steer = Key(KeyCode.D, KeyCode.RightArrow) - Key(KeyCode.A, KeyCode.LeftArrow);
        Vector3 forward = car.rotation * Vector3.forward;
        float speed = Vector3.Dot(car.velocity, forward);
        float target = throttle * (throttle < 0 ? topSpeed * .5f : topSpeed);
        speed = Mathf.MoveTowards(speed, target, acceleration * Time.fixedDeltaTime);
        // Keep vertical velocity so gravity and the ground still work.
        car.velocity = forward * speed + Vector3.up * car.velocity.y;
        float yaw = steer * turnRate * Mathf.Clamp(speed / 3, -1, 1);
        car.MoveRotation(car.rotation * Quaternion.Euler(0, yaw * Time.fixedDeltaTime, 0));
    }

    void LateUpdate()
    {
        chaseCamera.position = transform.TransformPoint(0, 4, -7);
        chaseCamera.LookAt(transform.position + transform.forward * 3);
    }
}


