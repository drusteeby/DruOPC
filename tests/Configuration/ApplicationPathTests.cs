namespace OpcPlc.Tests.Configuration;

using FluentAssertions;
using NUnit.Framework;
using OpcPlc.Helpers;
using System;
using System.IO;

[TestFixture]
public class ApplicationPathTests
{
    [Test]
    public void Resolve_RelativePath_UsesApplicationDirectory()
    {
        ApplicationPath.Resolve("nodesfile.json")
            .Should()
            .Be(Path.GetFullPath("nodesfile.json", AppContext.BaseDirectory));
    }

    [Test]
    public void Resolve_AbsolutePath_LeavesPathUnchanged()
    {
        string path = Path.Combine(Path.GetTempPath(), "nodesfile.json");

        ApplicationPath.Resolve(path).Should().Be(path);
    }
}
