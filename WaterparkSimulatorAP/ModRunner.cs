using System;
using UnityEngine;
using WaterparkArchipelago.Archipelago.Inbound;

namespace WaterparkArchipelago;

public class ModRunner : MonoBehaviour
{
    public ModRunner(IntPtr ptr) : base(ptr) { }

    private void Update()
    {
        ItemsHandler.Drain();
    }
}