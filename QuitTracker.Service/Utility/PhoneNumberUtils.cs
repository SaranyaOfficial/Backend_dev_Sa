using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace QuitTracker.Service.Utility
{
  public static class PhoneNumberUtils
  {
        private static readonly Dictionary<int, string> PhoneNumberPatterns = new Dictionary<int, string>
    {
    { 1, @"^\+1(\d{10})$" }, // United States of America
    { 2, @"^\+1(\d{10})$" }, // Canada
    { 3, @"^\+54(\d{10})$" }, // Argentina
    { 4, @"^\+61(\d{9})$" }, // Australia
    { 5, @"^\+43(\d{10})$" }, // Austria
    { 6, @"^\+880(\d{10})$" }, // Bangladesh
    { 7, @"^\+32(\d{8,9})$" }, // Belgium
    { 8, @"^\+55(\d{10,11})$" }, // Brazil
    { 9, @"^\+56(\d{9})$" }, // Chile
    { 10, @"^\+86(\d{11})$" }, // China
    { 11, @"^\+57(\d{10})$" }, // Colombia
    { 12, @"^\+385(\d{8,9})$" }, // Croatia
    { 13, @"^\+420(\d{9})$" }, // Czech Republic
    { 14, @"^\+45(\d{8})$" }, // Denmark
    { 15, @"^\+20(\d{10})$" }, // Egypt
    { 16, @"^\+33(\d{9})$" }, // France
    { 17, @"^\+358(\d{9,10})$" }, // Finland
    { 18, @"^\+49(\d{10,11})$" }, // Germany
    { 19, @"^\+852(\d{8})$" }, // Hong Kong
    { 20, @"^\+91(\d{10})$" }, // India
    { 21, @"^\+62(\d{9,11})$" }, // Indonesia
    { 22, @"^\+98(\d{10})$" }, // Iran
    { 23, @"^\+353(\d{9})$" }, // Ireland
    { 24, @"^\+972(\d{9})$" }, // Israel
    { 25, @"^\+39(\d{10})$" }, // Italy
    { 26, @"^\+81(\d{10})$" }, // Japan
    { 27, @"^\+60(\d{9,10})$" }, // Malaysia
    { 28, @"^\+52(\d{10})$" }, // Mexico
    { 29, @"^\+31(\d{9})$" }, // Netherlands
    { 30, @"^\+64(\d{8,9})$" }, // New Zealand
    { 31, @"^\+234(\d{10})$" }, // Nigeria
    { 32, @"^\+47(\d{8})$" }, // Norway
    { 33, @"^\+92(\d{10})$" }, // Pakistan
    { 34, @"^\+507(\d{8})$" }, // Panama
    { 35, @"^\+51(\d{9})$" }, // Peru
    { 36, @"^\+63(\d{10})$" }, // Philippines
    { 37, @"^\+48(\d{9})$" }, // Poland
    { 38, @"^\+351(\d{9})$" }, // Portugal
    { 39, @"^\+40(\d{9})$" }, // Romania
    { 40, @"^\+7(\d{10})$" }, // Russia
    { 41, @"^\+966(\d{9})$" }, // Saudi Arabia
    { 42, @"^\+65(\d{8})$" }, // Singapore
    { 43, @"^\+27(\d{9})$" }, // South Africa
    { 44, @"^\+34(\d{9})$" }, // Spain
    { 45, @"^\+82(\d{9,10})$" }, // South Korea
    { 46, @"^\+46(\d{9})$" }, // Sweden
    { 47, @"^\+41(\d{9})$" }, // Switzerland
    { 48, @"^\+66(\d{9})$" }, // Thailand
    { 49, @"^\+90(\d{10})$" }, // Turkey
    { 50, @"^\+971(\d{9})$" }, // United Arab Emirates
    { 51, @"^\+44(\d{10})$" }, // United Kingdom (UK)
    { 52, @"^\+84(\d{9,10})$" } // Vietnam
};
        public static bool IsValidPhoneNumber(string phoneNumber, int countryId)
        {
            if (!PhoneNumberPatterns.TryGetValue(countryId, out var pattern))
            {
                return false;
            }
            return Regex.IsMatch(phoneNumber, pattern);
        }
  }
}
