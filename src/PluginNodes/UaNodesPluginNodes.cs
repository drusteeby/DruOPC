namespace OpcPlc.PluginNodes;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Opc.Ua;
using OpcPlc.Configuration;
using OpcPlc.Helpers;
using OpcPlc.PluginNodes.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

/// <summary>
/// Nodes that are configured via binary *.PredefinedNodes.uanodes file(s).
/// To produce a binary *.PredefinedNodes.uanodes file from an XML NodeSet file, run the following command:
/// ModelCompiler.cmd <XML_NodeSet_FileName_Without_Extension>
/// </summary>
public class UaNodesPluginNodes : PluginNodeBase, IPluginNodes
{
    private readonly List<string> _nodesFileNames;
    private PlcNodeManager _plcNodeManager;
    private Stream _uanodesFile;

    public UaNodesPluginNodes(TimeService timeService, ILogger<UaNodesPluginNodes> logger, IOptions<OpcPlcConfiguration> options)
        : base(timeService, logger)
    {
        _nodesFileNames = options.Value.UaNodesFiles
            .ConvertAll(ApplicationPath.Resolve);
    }

    public void AddToAddressSpace(FolderState telemetryFolder, FolderState methodsFolder, PlcNodeManager plcNodeManager)
    {
        _plcNodeManager = plcNodeManager;

        if (_nodesFileNames?.Any() ?? false)
        {
            AddNodes();
        }
    }

    public void StartSimulation()
    {
        // No simulation.
    }

    public void StopSimulation()
    {
        // No simulation.
    }

    private void AddNodes()
    {
        foreach (var file in _nodesFileNames)
        {
            try
            {
                _uanodesFile = File.OpenRead(file);

                // Load complex types from binary uanodes file.
                _plcNodeManager.LoadPredefinedNodes(LoadPredefinedNodes);
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error loading binary uanodes file {file}: {error}", file, e.Message);
            }
        }

        _logger.LogInformation("Completed processing binary uanodes file(s)");
    }

    /// <summary>
    /// Loads a node set from a file and adds them to the set of predefined nodes.
    /// </summary>
    private NodeStateCollection LoadPredefinedNodes(ISystemContext context)
    {
        var predefinedNodes = new NodeStateCollection();

        using (_uanodesFile)
        {
            predefinedNodes.LoadFromBinary(context,
                    _uanodesFile,
                    updateTables: true);
        }

        // Add to node list for creation of pn.json.
        Nodes ??= new List<NodeWithIntervals>();
        Nodes = Nodes.Append(PluginNodesHelper.GetNodeWithIntervals(predefinedNodes[0].NodeId, _plcNodeManager)).ToList();

        return predefinedNodes;
    }
}
