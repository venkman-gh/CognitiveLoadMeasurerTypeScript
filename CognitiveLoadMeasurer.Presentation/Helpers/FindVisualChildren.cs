/// <summary>
/// Helper method for recursively finding all visual descendants of a given Element
/// that match a specified type (e.g., BaseChartView).
/// </summary>
public static class VisualTreeHelper
{
    /// <summary>
    /// Recursively finds all visual elements of type <typeparamref name="T"/> within a view tree.
    /// </summary>
    /// <typeparam name="T">The type to search for (must inherit from Element).</typeparam>
    /// <param name="parent">The parent element to start traversal from.</param>
    /// <returns>An enumerable of matching elements.</returns>
    public static IEnumerable<T> FindVisualChildren<T>(Element parent) where T : Element
    {
        if (parent == null)
            yield break;

        if (parent is T match)
            yield return match;

        if (parent is IElementController controller)
        {
            foreach (var child in controller.LogicalChildren)
            {
                if (child is Element childElement)
                {
                    foreach (var descendant in FindVisualChildren<T>(childElement))
                        yield return descendant;
                }
            }
        }

        if (parent is Layout layout)
        {
            foreach (var child in layout.Children)
            {
                if (child is Element childElement)
                {
                    foreach (var descendant in FindVisualChildren<T>(childElement))
                        yield return descendant;
                }
            }
        }
    }
}
