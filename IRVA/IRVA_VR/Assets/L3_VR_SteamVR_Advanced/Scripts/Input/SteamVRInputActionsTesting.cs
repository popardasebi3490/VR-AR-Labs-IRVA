using UnityEngine;
using Valve.VR;

namespace L3_VR_SteamVR_Advanced.Scripts.Input
{
    public class SteamVRInputActionsTesting : MonoBehaviour
    {
        // TODO 1 : Setup input for the already-defined `GrabPinch` action.
        //          Write a message in the console which signifies this input is correctly read.
        //          Use either the polling method or an event-based mechanism.

        void OnEnable()
        {
            SteamVR_Actions._default.GrabPinch.onChange += OnGrabPinchChanged;
        }

        void OnDisable()
        {
            SteamVR_Actions._default.GrabPinch.onChange -= OnGrabPinchChanged;
        }

        void Update()
        {
            Debug.Log($"Touch Trigger: {SteamVR_Actions._default.TouchTrigger.GetState(SteamVR_Input_Sources.Any)}");
        }

        private void OnGrabPinchChanged(SteamVR_Action_Boolean fromAction, SteamVR_Input_Sources fromSource, bool grabPinchState)
        {
        Debug.Log($"[SteamVRInputActionsTesting] Events: grabPinchState = {grabPinchState}");
        }
        // private void Update()
        // {
        // // Explanation:
        // //  - From the `_default` mapping (action set), get the `GrabPinch` action's state via `GetState`.
        // //  - `SteamVR_Input_Sources` can be used to set a specific device to read from. In this case any device which has this action.
        // var grabPinchState = SteamVR_Actions._default.GrabPinch.GetState(SteamVR_Input_Sources.Any);
        // Debug.Log($"[SteamVRInputActionsTesting] Polling: grabPinchState = {grabPinchState}");
        // }

        // TODO 2 : Setup input for the `TouchTrigger` action (you'll have to first create it & bind it accordingly)
        //          Write a message in the console which signifies this input is correctly read.
        //          Use either the polling method or an event-based mechanism.
    }
}