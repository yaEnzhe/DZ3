using System;
using System.Diagnostics.Eventing.Reader;


namespace dz3
{
    internal class Drinks_3
    {
        public static string Drink(string input)
        {
            string inp = input.ToLower();
            switch (inp)
            {
                case "jabroni":
                    return "Patron Tequila";
                case "school counselor":
                    return "Anything with Alcohol";
                case "programmer":
                    return "Hipster Craft Beer";
                case "bike gang member":
                    return "Moonshine";
                case "Politician":
                    return "Your tax dollars";
                case "Rapper":
                    return "Cristal";
                default:
                    return "Beer";
            }
        }
    }  
}
