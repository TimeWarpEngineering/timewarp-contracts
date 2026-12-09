#region Purpose
// Optional text rendering a CLI or MCP host consults before it writes JSON.
#endregion

#region Design
// Registration is the switch: a host looks up a renderer for the concrete response type.
// HTTP hosts ignore the interface. The renderer returns text; it does not choose a content type.
#endregion

namespace TimeWarp.Contracts;

public interface IResponseRenderer<TResponse>
{
  string Render(TResponse response);
}
