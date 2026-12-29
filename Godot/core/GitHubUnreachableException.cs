using System.Threading;
using System.Threading.Tasks;
using Godot;
using HttpClient = Godot.HttpClient;

namespace Engine.Core;

/// <summary>GitHub could not be reached, or gave no answer: as where the device has no connection.</summary>
public sealed class GitHubUnreachableException(string message) : GitHubException(message);
