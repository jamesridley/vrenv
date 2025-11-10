using System.Collections.Generic;
using UnityEngine;

public static class DebugSynthGraph
{
    // Print a localized snapshot of a module's input connections. Call from main thread
    // (we'll only call this in response to plug/unplug events, which run on main thread).
    public static void SnapshotModule(SynthModule module)
    {
        if (module == null)
        {
            Debug.Log("[DebugSynthGraph] Snapshot requested for null module");
            return;
        }

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"[DebugSynthGraph] Snapshot for module: {module.name} (id={module.id})");

        var inputs = module.GetInputs();
        if (inputs == null || inputs.Count == 0)
        {
            sb.AppendLine("  (no inputs)");
        }
        else
        {
            sb.AppendLine("  Inputs:");
            foreach (var kv in inputs)
            {
                var jack = kv.Value;
                if (jack == null)
                {
                    sb.AppendLine($"    {kv.Key}: <null jack>");
                    continue;
                }
                sb.AppendLine($"    {jack.name}: connections={jack.connections.Count}");
                for (int i = 0; i < jack.connections.Count; i++)
                {
                    var conn = jack.connections[i];
                    if (conn == null)
                    {
                        sb.AppendLine($"      [{i}] null connection");
                        continue;
                    }
                    var ownerName = conn.owner != null ? conn.owner.name : "<null owner>";
                    sb.AppendLine($"      [{i}] {ownerName}.{conn.name} (owner id={(conn.owner != null ? conn.owner.id : "null")})");
                }
            }
        }

        var outputs = module.GetOutputs();
        if (outputs == null || outputs.Count == 0)
        {
            sb.AppendLine("  (no outputs)");
        }
        else
        {
            sb.AppendLine("  Outputs:");
            foreach (var kv in outputs)
            {
                var jack = kv.Value;
                if (jack == null)
                {
                    sb.AppendLine($"    {kv.Key}: <null jack>");
                    continue;
                }
                sb.AppendLine($"    {jack.name}: connections={jack.connections.Count}");
            }
        }

        Debug.Log(sb.ToString());
    }

}
