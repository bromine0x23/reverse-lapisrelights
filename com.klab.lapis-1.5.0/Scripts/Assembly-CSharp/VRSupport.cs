using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class VRSupport
{
    private static Queue<Action> commands;

    // RVA: 0x2C6DFF8
    public VRSupport()
    {
        commands = new Queue<Action>();
    }

    // RVA: 0x2C6E094
    public void ClearCommands()
    {
        commands.Clear();
    }

    // RVA: 0x2C6E110
    public void PeekCommand()
    {
        if (commands != null && commands.Count > 0)
        {
            Debug.Log("command executed " + commands.Count);
            Action action = commands.Peek();
            action();
        }
    }

    // RVA: 0x2C6E274
    public object isVRSupported(List<object> param)
    {
        return UnityEngine.XR.XRSettings.loadedDeviceName.Equals("CARDBOARD");
    }

    // RVA: 0x2C6E2F4
    public object IsQueueEmpty(List<object> param)
    {
        Debug.Log("Checking queue");
        if (commands != null && commands.Count > 0)
        {
            return null;
        }
        Thread.Sleep(1000);
        if (commands != null && commands.Count > 0)
        {
            return null;
        }
        return commands.Count;
    }

    // RVA: 0x2C6E474
    public object RotateObject(List<object> param)
    {
        Vector3 mousePosition = new Vector3(Convert.ToSingle(param[0]), Convert.ToSingle(param[1]), Convert.ToSingle(param[2]));
        float speed = 0f;
        if (param.Count >= 6)
        {
            speed = Convert.ToSingle(param[5]);
        }
        GameObject cameraContainer = null;
        foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
        {
            if (go.name.Equals(param[3]))
            {
                cameraContainer = go;
                break;
            }
        }
        if (cameraContainer == null)
        {
            return false;
        }
        GameObject cameraFollower = null;
        foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
        {
            if (go.name.Equals(param[4]))
            {
                cameraFollower = go;
                break;
            }
        }
        if (cameraFollower == null)
        {
            return false;
        }
        lock (commands)
        {
            // RVA: 0x2C6FD50 (compiler-generated <RotateObject>b__0)
            commands.Enqueue(() => recoverOffset(cameraFollower, cameraContainer, speed));
        }
        lock (commands)
        {
            Quaternion currentRotation = cameraFollower.transform.rotation;
            // RVA: 0x2C6FD8C (compiler-generated <RotateObject>b__1)
            commands.Enqueue(() => rotate(cameraContainer, currentRotation, mousePosition, speed));
        }
        return true;
    }

    // RVA: 0x2C6EAC0
    public object ObjectLookAt(List<object> param)
    {
        float speed = 0f;
        if (param.Count >= 4)
        {
            speed = Convert.ToSingle(param[3]);
        }
        GameObject toLookAt = null;
        foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
        {
            if (go.name.Equals(param[0]))
            {
                toLookAt = go;
                break;
            }
        }
        if (toLookAt == null)
        {
            return false;
        }
        GameObject cameraContainer = null;
        foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
        {
            if (go.name.Equals(param[1]))
            {
                cameraContainer = go;
                break;
            }
        }
        if (cameraContainer == null)
        {
            return false;
        }
        GameObject cameraFollower = null;
        foreach (GameObject go in UnityEngine.Object.FindObjectsOfType<GameObject>())
        {
            if (go.name.Equals(param[2]))
            {
                cameraFollower = go;
                break;
            }
        }
        if (cameraFollower == null)
        {
            return false;
        }
        lock (commands)
        {
            // RVA: 0x2C6FE14 (compiler-generated <ObjectLookAt>b__0)
            commands.Enqueue(() => recoverOffset(cameraFollower, cameraContainer, speed));
        }
        lock (commands)
        {
            // RVA: 0x2C6FDD8 (compiler-generated <ObjectLookAt>b__1)
            commands.Enqueue(() => objectLookAt(cameraContainer, toLookAt, speed));
        }
        return true;
    }

    // RVA: 0x2C6F0D8
    protected void rotate(GameObject go, Quaternion originalRotation, Vector3 mousePosition, float speed)
    {
        Debug.Log("rotating");
        if (!RotateObject(originalRotation, mousePosition, go, speed))
        {
            lock (commands)
            {
                commands.Dequeue();
            }
        }
    }

    // RVA: 0x2C6F4A0
    protected void objectLookAt(GameObject go, GameObject toLookAt, float speed)
    {
        Debug.Log("looking at " + toLookAt.name);
        Debug.Log("from " + go.name);
        if (!ObjectLookAtObject(toLookAt, go, speed))
        {
            lock (commands)
            {
                commands.Dequeue();
            }
        }
    }

    // RVA: 0x2C6F92C
    protected void recoverOffset(GameObject subcontainter, GameObject cameraContainer, float speed)
    {
        Debug.Log("recovering " + cameraContainer.name);
        if (!ObjectRecoverOffset(subcontainter, cameraContainer, speed))
        {
            lock (commands)
            {
                commands.Dequeue();
            }
        }
    }

    // RVA: 0x2C6F288
    protected bool RotateObject(Quaternion originalPosition, Vector3 mousePosition, GameObject cameraContainer, float rotationSpeed = 0.125f)
    {
        if (cameraContainer == null)
        {
            return false;
        }
        Quaternion targetRotation = Quaternion.Euler(new Vector3(
            originalPosition.eulerAngles.x + mousePosition.x,
            originalPosition.eulerAngles.y + mousePosition.y,
            originalPosition.eulerAngles.z + mousePosition.z));
        cameraContainer.transform.rotation = Quaternion.Lerp(
            cameraContainer.transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSpeed);
        return Quaternion.Angle(cameraContainer.transform.rotation, targetRotation) != 0f;
    }

    // RVA: 0x2C6F674
    protected bool ObjectLookAtObject(GameObject go, GameObject cameraContainer, float rotationSpeed = 0.125f)
    {
        if (go == null || cameraContainer == null)
        {
            Debug.Log("exception - item null");
            return false;
        }
        Quaternion targetRotation = Quaternion.LookRotation(go.transform.position - cameraContainer.transform.localPosition);
        cameraContainer.transform.rotation = Quaternion.Lerp(
            cameraContainer.transform.rotation,
            targetRotation,
            Time.deltaTime * rotationSpeed);
        return Quaternion.Angle(cameraContainer.transform.rotation, targetRotation) != 0f;
    }

    // RVA: 0x2C6FACC
    protected bool ObjectRecoverOffset(GameObject subcontainer, GameObject cameraContainer, float rotationSpeed = 0.125f)
    {
        if (cameraContainer == null)
        {
            Debug.Log("exception - item null");
            return false;
        }
        Quaternion camRotation = Camera.main.transform.localRotation;
        Quaternion targetRotation = new Quaternion(-camRotation.x, -camRotation.y, -camRotation.z, camRotation.w);
        Quaternion currentRotation = subcontainer.transform.localRotation;
        subcontainer.transform.localRotation = Quaternion.Lerp(
            currentRotation,
            targetRotation,
            Time.deltaTime * rotationSpeed);
        return Quaternion.Angle(subcontainer.transform.localRotation, targetRotation) != 0f;
    }

    // RVA: 0x2C6FCDC
    static VRSupport()
    {
        commands = new Queue<Action>();
    }
}
