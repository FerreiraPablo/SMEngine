namespace Engine.Input;

/// <summary>A connected controller: Godot's number for it, whether Godot has a layout for it, and its maker and model (none where unknown).</summary>
/// <param name="Id">Godot's number for it, for as long as it is connected.</param>
/// <param name="Known">Whether Godot has a layout for it, and so knows which of its buttons is which.</param>
/// <param name="Model">Its vendor and product ids with a colon between them; null where Godot has not got them.</param>
public readonly record struct Controller(int Id, bool Known, string? Model);
