using System.Threading;
using System.Threading.Tasks;
using Godot;
using HttpClient = Godot.HttpClient;

namespace Engine.Core;

/// <summary>GitHub answered that nothing is at an address: a repository that moved without a redirect, or is gone.</summary>
public sealed class GitHubNotFoundException(string message) : GitHubException(message);
