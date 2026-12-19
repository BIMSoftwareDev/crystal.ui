using System.Windows;

namespace Crystal.UI.Controls
{
    internal static class BadgePlacementHelper
    {
        /// <summary>Calculates the top left corner of a badge of the given size so that it is anchored to the given placement on the target element, shifted by the given offset.</summary>
        /// <param name="targetSize">The size of the element the badge is anchored to.</param>
        /// <param name="badgeSize">The size of the badge.</param>
        /// <param name="placement">The placement of the badge on the target element.</param>
        /// <param name="offset">The offset added to the anchored position of the badge.</param>
        public static Point CalculatePosition(
            Size targetSize,
            Size badgeSize,
            BadgePlacementMode placement,
            Point offset)
        {
            var anchorX = placement switch
            {
                BadgePlacementMode.TopLeft or BadgePlacementMode.Left or BadgePlacementMode.BottomLeft => 0.0,
                BadgePlacementMode.Top or BadgePlacementMode.Bottom => targetSize.Width * 0.5,
                _ => targetSize.Width
            };

            var anchorY = placement switch
            {
                BadgePlacementMode.TopLeft or BadgePlacementMode.Top or BadgePlacementMode.TopRight => 0.0,
                BadgePlacementMode.Left or BadgePlacementMode.Right => targetSize.Height * 0.5,
                _ => targetSize.Height
            };

            return new Point(
                anchorX - (badgeSize.Width * 0.5) + offset.X,
                anchorY - (badgeSize.Height * 0.5) + offset.Y);
        }
    }
}