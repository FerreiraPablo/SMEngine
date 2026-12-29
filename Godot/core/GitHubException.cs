using System.Threading;
using System.Threading.Tasks;
using Godot;
using HttpClient = Godot.HttpClient;

namespace Engine.Core;

/// <summary>GitHub was asked for something and did not give it.</summary>
public class GitHubException(string message) : IOException(message);
