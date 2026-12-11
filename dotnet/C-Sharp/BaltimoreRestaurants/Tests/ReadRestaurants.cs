using System.Linq;
using System.Xml.Linq;
using Xunit;

namespace BaltimoreRestaurants.Tests
{
    public class ReadRestaurants
    {
        [Fact]
        public void ReadXml()
        {
            // Arrange
            var restaurantsXml = @"<response>
	<row>
		<row>
            <name>Chez Robert</name> 
    	</row>
    </row>
</response>";

            // Act
            var restaurants = RestaurantReader.ReadXml(XElement.Parse(restaurantsXml));
            var firstRestaurant = restaurants.FirstOrDefault();

            // Assert
            Assert.NotNull(firstRestaurant);
            Assert.Equal("Chez Robert", firstRestaurant.Name);
        }
    }
}
