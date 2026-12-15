// =============================================================================
//  Lapis Re:Lights 1.5.0 - Assembly-CSharp.dll
//  FGMouseInputProvider
//  来源：dump_model.json + IDA ARM64
// =============================================================================

using UnityEngine;

public class FGMouseInputProvider : FGInputProvider
{
    public int maxButtons;                  // 0x18
    public string pinchAxis;                // 0x20
    public float pinchAxisScale;            // 0x28
    public float pinchResetTimeDelay;       // 0x2c
    public float initialPinchDistance;      // 0x30
    public string twistAxis;                // 0x38
    public float twistAxisScale;            // 0x40
    public KeyCode twistKey;                // 0x44
    public float twistResetTimeDelay;       // 0x48
    public KeyCode pivotKey;                // 0x4c
    private bool pivoting;                  // 0x50
    public KeyCode twistAndPinchKey;        // 0x54
    private Vector2 pivot;                  // 0x58
    private Vector2[] pos;                  // 0x60
    private bool pinching;                  // 0x68
    private float pinchResetTime;           // 0x6c
    private float pinchDistance;            // 0x70
    private bool twisting;                  // 0x74
    private float twistAngle;               // 0x78
    private float twistResetTime;           // 0x7c

    // RVA: 0x1753280
    private void Start()
    {
        pinchDistance = initialPinchDistance;
    }

    // RVA: 0x175328C
    private void Update()
    {
        bool wasPinching = pinching || twisting;
        UpdatePinchEmulation();
        UpdateTwistEmulation();

        if (pinching || twisting)
        {
            if (!wasPinching)
            {
                pivot = Input.mousePosition;
            }

            float angle = 0f;
            float distance = initialPinchDistance;

            if (pinching && twisting)
            {
                if (Input.GetKey(twistAndPinchKey))
                {
                    angle = twistAngle * 0.01745329f;
                    distance = pinchDistance;
                }
                else
                {
                    angle = twistAngle * 0.01745329f;
                }
            }
            else if (twisting)
            {
                angle = twistAngle * 0.01745329f;
            }
            else
            {
                distance = pinchDistance;
            }

            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 offset = direction * (distance * 0.5f);
            pos[0] = pivot - offset;
            pos[1] = pivot + offset;
        }
        else
        {
            if (Input.GetKey(pivotKey))
            {
                if (Input.GetKeyDown(pivotKey))
                {
                    pivot = Input.mousePosition;
                }

                if (pivoting || Vector2.Distance(Input.mousePosition, pivot) > 50f)
                {
                    pivoting = true;
                    pos[0] = pivot;
                    pos[1] = Input.mousePosition;
                }
            }
            else
            {
                pivoting = false;
            }
        }
    }

    // RVA: 0x1753620
    private void UpdatePinchEmulation()
    {
        float axis = Input.GetAxis(pinchAxis);
        float delta = pinchAxisScale * axis;

        if (Mathf.Abs(delta) > 0.0001f)
        {
            if (!pinching)
            {
                pinching = true;
                pinchDistance = initialPinchDistance;
            }

            pinchResetTime = Time.time + pinchResetTimeDelay;
            pinchDistance = Mathf.Max(5f, pinchDistance + delta);
        }
        else
        {
            if (pinchResetTime > Time.time)
            {
                return;
            }

            pinching = false;
            pinchDistance = initialPinchDistance;
        }
    }

    // RVA: 0x1753744
    private void UpdateTwistEmulation()
    {
        float axis = Input.GetAxis(twistAxis);

        if (twistKey != 0 && Input.GetKey(twistKey))
        {
            float delta = twistAxisScale * axis;
            if (Mathf.Abs(delta) > 0.0001f)
            {
                if (!twisting)
                {
                    twisting = true;
                    twistAngle = 0f;
                }

                twistResetTime = Time.time + twistResetTimeDelay;
                twistAngle = delta + twistAngle;
                return;
            }
        }

        if (twistResetTime > Time.time)
        {
            return;
        }

        twisting = false;
        twistAngle = 0f;
    }

    // RVA: 0x175383C
    public override int MaxSimultaneousFingers
    {
        get { return maxButtons; }
    }

    // RVA: 0x1753844
    public override void GetInputState(int fingerIndex, out bool down, out Vector2 position)
    {
        down = Input.GetMouseButton(fingerIndex);
        position = Input.mousePosition;

        if (pivoting || pinching)
        {
            if (fingerIndex <= 1)
            {
                down = true;
                position = pos[fingerIndex];
            }
        }
        else if (fingerIndex <= 1 && twisting)
        {
            down = true;
            position = pos[fingerIndex];
        }
    }

    // RVA: 0x1753974
    public FGMouseInputProvider()
    {
        maxButtons = 3;
        initialPinchDistance = 150f;
        twistResetTimeDelay = 0.15f;
        pivotKey = (KeyCode)308;
        twistAndPinchKey = (KeyCode)304;
        pinchAxisScale = 100f;
        pinchResetTimeDelay = 0.15f;
        pinchAxis = "Mouse ScrollWheel";
        twistAxis = "Mouse ScrollWheel";
        twistAxisScale = 100f;
        twistKey = (KeyCode)306;
        pivot = Vector2.zero;
        pos = new Vector2[2];
        pos[0] = Vector2.zero;
        pos[1] = Vector2.zero;
    }
}
