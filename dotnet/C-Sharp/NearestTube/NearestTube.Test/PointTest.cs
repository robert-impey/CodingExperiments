using NearestTube.Lib;
using Xunit;

namespace NearestTube.Test
{
    public class PointTest
    {
        private const double tolerance = 0.001;

        [Fact]
        public void Distance()
        {
            var actonTown = new Point(51.503071, -0.280303);
            var chiswickPark = new Point(51.494371, -0.267737);
            var expectedDistance = 1301.3668588181595;

            var calculatedDistance = actonTown.Distance(chiswickPark);

            Assert.InRange(calculatedDistance, expectedDistance - tolerance, expectedDistance + tolerance);
        }
    }
}
