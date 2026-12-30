using System.ComponentModel;

namespace SimpleAIAgent.tools
{
    public class WeatherTools
    {
        [Description("Gets the current temperature for a specified location.")]
        public string GetCurrentTemperature([Description("The location to get the temperature for.")] string location)
        {
            return $"The current temperature in {location} is 25°C.";
        }
    }
}
