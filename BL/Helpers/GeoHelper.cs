using System;
using System.Collections.Generic;
using System.Text;

namespace BL.Helpers
{
    public static class GeoHelper
    {
        public static bool IsValidCoordinate(double lat, double lng)
        {
            return lat >= -90 && lat <= 90 &&
                   lng >= -180 && lng <= 180;
        }
    }
}
