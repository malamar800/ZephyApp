using System;
using System.Collections.Generic;

namespace ZephyApp.Geo
{
    [Serializable]
    public struct LatLon : IEquatable<LatLon>
    {
        public const double MinimumLatitude = -90.0;
        public const double MaximumLatitude = 90.0;
        public const double MinimumLongitude = -180.0;
        public const double MaximumLongitude = 180.0;

        public static readonly LatLon Origin = new LatLon(0.0, 0.0);

        public readonly double LatitudeInDegrees;
        public readonly double LongitudeInDegrees;

        public LatLon(double latitudeInDegrees, double longitudeInDegrees)
        {
            LatitudeInDegrees = latitudeInDegrees;
            LongitudeInDegrees = longitudeInDegrees;
        }

        public static LatLon FromRadians(double latitudeInRadians, double longitudeInRadians)
            => new LatLon(latitudeInRadians * (180.0 / Math.PI),
                          longitudeInRadians * (180.0 / Math.PI));

        public bool IsValid =>
            LongitudeInDegrees >= MinimumLongitude && LongitudeInDegrees <= MaximumLongitude &&
            LatitudeInDegrees >= MinimumLatitude && LatitudeInDegrees <= MaximumLatitude;

        public double LatitudeInRadians => LatitudeInDegrees * (Math.PI / 180.0);
        public double LongitudeInRadians => LongitudeInDegrees * (Math.PI / 180.0);

        public static double WrapLongitude(double longitude)
        {
            if (longitude <= 180.0 && longitude >= -180.0) return longitude;
            double shifted = longitude + 180.0;
            return shifted - 360.0 * Math.Floor(shifted / 360.0) - 180.0;
        }

        public bool IsOnTheEdgeOfTheWorld() =>
            LongitudeInDegrees == -180.0 || LongitudeInDegrees == 180.0 ||
            LatitudeInDegrees == -90.0 || LatitudeInDegrees == 90.0;

        // Punto dentro de polígono (PNPOLY). El anillo no repite el primer vértice.
        public bool Overlaps(IList<LatLon> ring)
        {
            if (ring == null) throw new ArgumentNullException(nameof(ring));
            if (ring.Count < 3) return false;

            bool inside = false;
            for (int i = 0, j = ring.Count - 1; i < ring.Count; j = i++)
            {
                LatLon a = ring[i], b = ring[j];
                if ((a.LatitudeInDegrees <= LatitudeInDegrees && LatitudeInDegrees < b.LatitudeInDegrees) ||
                    (b.LatitudeInDegrees <= LatitudeInDegrees && LatitudeInDegrees < a.LatitudeInDegrees))
                {
                    double lonAtLat = (b.LongitudeInDegrees - a.LongitudeInDegrees) *
                                      (LatitudeInDegrees - a.LatitudeInDegrees) /
                                      (b.LatitudeInDegrees - a.LatitudeInDegrees) + a.LongitudeInDegrees;
                    if (LongitudeInDegrees < lonAtLat) inside = !inside;
                }
            }
            return inside;
        }

        // Mercator normalizado: x en [-0.5, 0.5], y en [-0.5, 0.5]
        public (double x, double y) ToMercator()
        {
            double s = Math.Sin(Math.Max(-1.4844222297452172,
                                Math.Min(1.4844222297452172, LatitudeInRadians)));
            double y = Math.Log((1.0 + s) / (1.0 - s)) / (Math.PI * 4.0);
            return (LongitudeInDegrees / 360.0, y);
        }

        public bool ApproximatelyEquals(LatLon other, double tolerance = 1E-09)
        {
            double t = Math.Abs(LongitudeInDegrees * tolerance);
            return Math.Abs(other.LongitudeInDegrees - LongitudeInDegrees) <= t &&
                   Math.Abs(other.LatitudeInDegrees - LatitudeInDegrees) <= t;
        }

        public static bool operator ==(LatLon l, LatLon r) => l.Equals(r);
        public static bool operator !=(LatLon l, LatLon r) => !l.Equals(r);
        public bool Equals(LatLon o) =>
            o.LongitudeInDegrees == LongitudeInDegrees && o.LatitudeInDegrees == LatitudeInDegrees;
        public override bool Equals(object obj) => obj is LatLon o && Equals(o);
        public override int GetHashCode() => HashCode.Combine(LatitudeInDegrees, LongitudeInDegrees);
        public override string ToString() => $"{{Lon={LongitudeInDegrees}, Lat={LatitudeInDegrees}}}";
    }
}