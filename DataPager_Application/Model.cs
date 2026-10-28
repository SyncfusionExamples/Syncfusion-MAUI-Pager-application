using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using static DataPager_Application.Order;

namespace DataPager_Application
{
    public class Order
    {
        public class OrderInfo
        {
            private string? orderID;
            private string? customerID;
            private string? customer;
            private string? shipCity;
            private string? shipCountry;

            public string? OrderID
            {
                get { return orderID; }
                set { this.orderID = value; }
            }

            public string? CustomerID
            {
                get { return customerID; }
                set { this.customerID = value; }
            }

            public string? Customer
            {
                get { return this.customer; }
                set { this.customer = value; }
            }

            public string? ShipCity
            {
                get { return shipCity; }
                set { this.shipCity = value; }
            }

            public string? ShipCountry
            {
                get { return shipCountry; }
                set { this.shipCountry = value; }
            }

           
            public OrderInfo(string orderId, string customerId, string customer, string shipCity, string country)
            {
                this.OrderID = orderId;
                this.CustomerID = customerId;
                this.Customer = customer;
                this.ShipCountry = country;
                this.ShipCity = shipCity;
            }
        }
    }

    public class OrderInfoRepository
    {
        private ObservableCollection<OrderInfo> orderInfo;
        public ObservableCollection<OrderInfo> OrderInfoCollection
        {
            get { return orderInfo; }
            set { this.orderInfo = value; }
        }

        public OrderInfoRepository()
        {
            orderInfo = new ObservableCollection<OrderInfo>();
            this.GenerateOrders();
        }

        private static readonly string[] CustomerNames =
{
    "Maria Anders", "Ana Trujillo", "Antonio Moreno", "Thomas Hardy",
    "Christina Berglund", "Hanna Moos", "Frédérique Citeaux",
    "Martin Sommer", "Laurence Lebihan", "Elizabeth Lincoln",
    "Patricio Simpson", "Francisco Chang", "Victoria Ashworth",
    "Yang Wang", "Pedro Afonso", "Helen Bennett",
    "Carlos Diaz", "Nancy Davolio", "Andrew Fuller",
    "Janet Leverling", "Margaret Peacock", "Steven Buchanan",
    "Michael Suyama", "Robert King", "Laura Callahan",
    "Anne Dodsworth", "John Smith", "David Miller",
    "Sarah Johnson", "Emma Wilson", "James Taylor",
    "Daniel Brown", "Olivia Martin", "Sophia Thomas",
    "Liam Jackson", "Noah White", "Ava Harris",
    "Mason Clark", "Isabella Lewis", "Lucas Walker",
    "Mia Hall", "Ethan Allen", "Charlotte Young",
    "Henry Scott", "Amelia Green", "Benjamin Adams",
    "Harper Baker", "Jack Nelson", "Evelyn Carter",
    "William Mitchell"
};

        string[] shipCities =
{
    "Berlin", "Munich", "Hamburg",
    "Paris", "Lyon", "Marseille",
    "London", "Manchester", "Birmingham",
    "Madrid", "Barcelona", "Valencia",
    "Rome", "Milan", "Naples",
    "Oslo", "Bergen", "Trondheim",
    "Zurich", "Geneva", "Basel",
    "Vienna", "Salzburg", "Graz",
    "Prague", "Brno", "Ostrava",
    "Dublin", "Cork", "Galway",
    "Stockholm", "Gothenburg", "Malmo",
    "Amsterdam", "Rotterdam", "Utrecht",
    "Brussels", "Antwerp", "Ghent",
    "Lisbon", "Porto", "Coimbra",
    "Athens", "Thessaloniki", "Patras",
    "Warsaw", "Krakow", "Gdansk",
    "Copenhagen", "Aarhus", "Odense",
    "Helsinki", "Espoo", "Tampere",
    "Budapest", "Debrecen", "Szeged",
    "Toronto", "Vancouver", "Montreal",
    "New York", "Chicago", "Seattle",
    "Sydney", "Melbourne", "Brisbane",
    "Tokyo", "Osaka", "Kyoto",
    "Singapore", "Kuala Lumpur", "Bangkok",
    "Dubai", "Abu Dhabi", "Doha",
    "Chennai", "Bangalore", "Hyderabad"
};

        string[] shipCountries =
        {
    "Germany", "France", "United Kingdom",
    "Spain", "Italy", "Norway",
    "Switzerland", "Austria", "Czech Republic",
    "Ireland", "Sweden", "Netherlands",
    "Belgium", "Portugal", "Greece",
    "Poland", "Denmark", "Finland",
    "Hungary", "Canada", "United States",
    "Australia", "Japan", "Singapore",
    "Malaysia", "Thailand", "United Arab Emirates",
    "Qatar", "India"
};

        public void GenerateOrders()
        {

            for (int i = 1; i <= 1000; i++)
            {
                var name = CustomerNames[(i - 1) % CustomerNames.Length];

                orderInfo.Add(new OrderInfo(
                    (10000 + i).ToString(),
                $"CUST{i:0000}",
                name,
                shipCities[(i - 1) % shipCities.Length],
                shipCountries[(i - 1) % shipCountries.Length]));
            }

        }
    }
}
