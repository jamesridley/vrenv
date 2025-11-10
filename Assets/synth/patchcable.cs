using System.Collections.Generic;
using UnityEngine;

// Represents a single input/output jack on a module
[System.Serializable]
public class ModuleJack
{
    public string name;
    public List<ModuleJack> connections = new List<ModuleJack>();
    public SynthModule owner;

    public ModuleJack(string jackName, SynthModule module)
    {
        name = jackName;
        owner = module;
        Debug.Log($"Created jack '{name}' for module '{owner.name}'");
    }
    
    public void ConnectTo(ModuleJack other)
    {
        if (!connections.Contains(other))
            connections.Add(other);
        else {
            Debug.LogWarning($"Failed to connect {owner.name}.{name} to {other.owner.name}.{other.name} because they are already connected.");
            Debug.LogWarning($"Jack '{name}' on module '{owner.name}' is already connected to '{other.name}' on module '{other.owner.name}'");
            
        }
        if (!other.connections.Contains(this))
            other.connections.Add(this);
        else {
            Debug.LogWarning($"Failed to connect {other.owner.name}.{other.name} to {owner.name}.{name} because they are already connected.");
            Debug.LogWarning($"Jack '{other.name}' on module '{other.owner.name}' is already connected to '{name}' on module '{owner.name}'");
        }
    }
    
    public void Disconnect(ModuleJack other)
    {
        connections.Remove(other);
        other.connections.Remove(this);
    }

    public float ComputeSignal(float deltaTime)
    {
        float signal = 0f;
        foreach (var connection in connections)
        {
            signal += connection.owner.GetOutput(connection.name, deltaTime);
        }
        return signal;
    }
    
    public float GetSignal(float deltaTime)
    {
        float signal = 0f;
        foreach (var connection in connections)
        {
            signal += connection.owner.GetOutput(connection.name, deltaTime);
        }
        return signal;
    }
}