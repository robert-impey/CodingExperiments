using System.Collections.Generic;
using NearestTube.Lib;
using Xunit;

namespace NearestTube.Test
{
    public class SequentialTubeStationFinderTest
    {
        [Fact]
        public void FindNearestStation()
        {
            var point = new Point(51.499, -0.275);

            var tubeStations = new LinkedList<TubeStation>();
            tubeStations.AddLast(new TubeStation("Acton Town",
                new Point(51.503071, -0.280303)));
            tubeStations.AddLast(new TubeStation("Chiswick Park",
                new Point(51.494371,-0.267737)));

            var finder = new SequentialTubeStationFinder();

            var expectedNearestTubeStationName = "Acton Town";
            var foundNearestTubeStation = finder.FindNearestTubeStation(tubeStations, point);

            Assert.Equal(expectedNearestTubeStationName, foundNearestTubeStation.Name);
        }
    }
}
