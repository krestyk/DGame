using UnityEngine;
using Unity.NetCode;

public class MyGameBootstrap : ClientServerBootstrap
{
    public override bool Initialize(string defaultWorldName)
    {
        CreateLocalWorld(defaultWorldName);
        return true;
    }
}
