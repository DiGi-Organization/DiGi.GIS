using DiGi.Geometry.Planar.Classes;
using DiGi.GIS.Classes;
using System;

namespace DiGi.GIS
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the area the orthophotos of a building show: its extents, widened, and made square when asked.
        /// </summary>
        /// <param name="building2D">The building.</param>
        /// <param name="offset">The offset distance to expand the bounding box around the building.</param>
        /// <param name="squared">A value indicating whether the area should be forced into a square shape.</param>
        /// <returns>The area, or null when the building has no geometry.</returns>
        public static BoundingBox2D? OrtoDatasBoundingBox2D(this Building2D? building2D, double offset = 5, bool squared = false)
        {
            BoundingBox2D? result = building2D?.PolygonalFace2D?.GetBoundingBox();
            if (result is null)
            {
                return null;
            }

            result.Offset(offset);

            if (squared && result.Width != result.Height)
            {
                double max = Math.Max(result.Width, result.Height);

                result = Geometry.Planar.Create.BoundingBox2D(result.GetCentroid(), max, max);
            }

            return result;
        }
    }
}
