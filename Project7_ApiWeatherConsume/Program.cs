using Newtonsoft.Json.Linq;

Console.WriteLine("Api Consume Welcome to the Weather API Consumer!");
Console.WriteLine();
Console.WriteLine("This application consumes the Weather API to fetch current weather data.");
Console.WriteLine();
Console.WriteLine("1-Şehir Listesini Getirme:");
Console.WriteLine("2-Şehir ve Hava Durumu Listesini Getirme");
Console.WriteLine("3-Yenişehir Ekleme:");
Console.WriteLine("4-Şehir silme işlemi:");
Console.WriteLine("5-Şehir Güncelleme işlemi:");
Console.WriteLine("6-Id'ye göre şehir getirme:");
Console.WriteLine();

Console.Write("Tercihiniz:");
string choice = Console.ReadLine();
if (choice != null)
    {
    switch (choice)
    {
        case "1":
            Console.WriteLine("Şehir Listesi:");
            // Call method to get city list
            string url= "https://localhost:7179/api/Weathers"; // Replace with actual API endpoint
            using (HttpClient httpClient = new HttpClient())
            {
                HttpResponseMessage httpResponse = await httpClient.GetAsync(url);
                string responseBody = await httpResponse.Content.ReadAsStringAsync();
                JArray array = JArray.Parse(responseBody);
                if (array.Count > 0)
                {
                    Console.WriteLine("Şehir Listesi:");
                    foreach (var item in array)
                    {
                        Console.WriteLine($"Id: {item["cityId"]}, Şehir: {item["cityName"]}, Ülke:{item["country"]}, Sıcaklık: {item["temp"]}°C");
                    }
                }
                else
                {
                    Console.WriteLine("Şehir listesi boş.");
                }
            }break;
        case "2":
            Console.WriteLine("Şehir ve Hava Durumu Listesi:");
            // Call method to get city and weather status
            string urlWeather = "https://localhost:7179/api/Weathers"; // Replace with actual API endpoint
            using (HttpClient httpClient = new HttpClient())
            {
                HttpResponseMessage httpResponse = await httpClient.GetAsync(urlWeather);
                string responseBody = await httpResponse.Content.ReadAsStringAsync();
                JArray array = JArray.Parse(responseBody);
                if (array.Count > 0)
                {
                    Console.WriteLine("Şehir ve Hava Durumu Listesi:");
                    foreach (var item in array)
                    {
                        Console.WriteLine($"Şehir: {item["cityName"]}, Sıcaklık: {item["temp"]}°C");
                    }
                }
                else
                {
                    Console.WriteLine("Şehir ve hava durumu listesi boş.");
                }
            }break;
        case "3":
            Console.WriteLine("Yeni şehir ekleme işlemi:");
            // Call method to add new city
            string urlAdd = "https://localhost:7179/api/Weathers"; // Replace with actual API endpoint
            string cityName, country,details;
            decimal temp;
            Console.WriteLine("Please enter the city name:");
            cityName = Console.ReadLine();
            Console.WriteLine("Please enter the country:");
            country = Console.ReadLine();
            Console.WriteLine("Please enter the temperature:");
            temp = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the details:");
            details = Console.ReadLine();
            var newCity = new
            {
                CityName = cityName,
                Country = country,
                Temp = temp,
                Details = details
            };
            Console.WriteLine("Adding new city...");
            using (HttpClient httpClient = new HttpClient())
            {
                var content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(newCity), System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage response = await httpClient.PostAsync(urlAdd, content);
                response.EnsureSuccessStatusCode();
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("New city added successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to add new city.");
                }
            }
            break;
        case "4":
            // Call method to delete city
            
            Console.WriteLine("Şehir silme işlemi:");
            int cityIdToDelete;
            Console.WriteLine("Please enter the ID of the city to delete:");
            cityIdToDelete = int.Parse(Console.ReadLine());
            Console.WriteLine("Deleting city...");
            string urlDelete = $"https://localhost:7179/api/Weathers?id={cityIdToDelete}"; // Replace with actual API endpoint
            using (HttpClient httpClient = new HttpClient())
            {
                HttpResponseMessage response = await httpClient.DeleteAsync(urlDelete);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"City with ID {cityIdToDelete} deleted successfully.");
                }
                else
                {
                    Console.WriteLine($"Failed to delete city with ID {cityIdToDelete}.");
                }
            }
            break;
        case "5":
            Console.WriteLine("Şehir güncelleme işlemi:");
            //Call Update method
            int cityIdToUpdate;
            Console.WriteLine("Please enter the ID of the city to update:");
            cityIdToUpdate = int.Parse(Console.ReadLine());
            string urlUpdate = $"https://localhost:7179/api/Weathers/{cityIdToUpdate}"; // Replace with actual API endpoint
            Console.WriteLine("Please enter the new city name:");
            string newCityName = Console.ReadLine();
            Console.WriteLine("Please enter the new country:");
            string newCountry = Console.ReadLine();
            Console.WriteLine("Please enter the new temperature:");
            decimal newTemp = decimal.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the new details:");
            string newDetails = Console.ReadLine();
            var updatedCity = new
            {
                CityId = cityIdToUpdate,
                CityName = newCityName,
                Country = newCountry,
                Temp = newTemp,
                Details = newDetails
            };
            Console.WriteLine("Updating city...");
            using (HttpClient httpClient = new HttpClient())
            {
                var content = new StringContent(Newtonsoft.Json.JsonConvert.SerializeObject(updatedCity), System.Text.Encoding.UTF8, "application/json");
                HttpResponseMessage response = await httpClient.PutAsync(urlUpdate, content);
                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("City updated successfully.");
                }
                else
                {
                    Console.WriteLine("Failed to update city.");
                }
            }

            break;
        case "6":
            Console.WriteLine("Id'ye göre şehir getirme işlemi:");
        // Call method to get city by ID
        int cityIdToGet;
        Console.WriteLine("Please enter the ID of the city to retrieve:");
        cityIdToGet = int.Parse(Console.ReadLine());
        string urlGetById = $"https://localhost:7179/api/Weathers/{cityIdToGet}"; // Replace with actual API endpoint
        using (HttpClient httpClient = new HttpClient())
        {
            HttpResponseMessage httpResponse = await httpClient.GetAsync(urlGetById);
            if (httpResponse.IsSuccessStatusCode)
            {
                string responseBody = await httpResponse.Content.ReadAsStringAsync();
                JObject city = JObject.Parse(responseBody);
                Console.WriteLine($"Id: {city["cityId"]}, Şehir: {city["cityName"]}, Ülke: {city["country"]}, Sıcaklık: {city["temp"]}°C, Detaylar: {city["details"]}");
            }
            else
            {
                Console.WriteLine($"City with ID {cityIdToGet} not found.");
            }
        }
        break;
    default:
        Console.WriteLine("Geçersiz seçim. Lütfen tekrar deneyin.");
        break;
    }
            
}
else
{
    Console.WriteLine("Lütfen bir seçim yapın.");
}



Console.ReadLine(); // Wait for user input before closing the console