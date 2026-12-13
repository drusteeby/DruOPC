namespace OpcPlc.Tests.Configuration;

using FluentAssertions;
using NUnit.Framework;
using OpcPlc.Configuration;

[TestFixture]
public class OpcApplicationConfigurationTests
{
    [TestCase("10.128.128.14", "10.128.128.14")]
    [TestCase("2001:db8::14", "2001:db8::14")]
    [TestCase("plc.example.com", "plc")]
    [TestCase("plc", "plc")]
    public void HostnameLabel_ReturnsExpectedLabel(string hostname, string expectedLabel)
    {
        var configuration = new OpcApplicationConfiguration
        {
            Hostname = hostname,
        };

        configuration.HostnameLabel.Should().Be(expectedLabel);
    }
}
