using StudentFrontend.Model;
using System.Text.Json;

namespace StudentFrontend.Service
{
    public class EnrollmentService
    {
        private readonly HttpClient _httpClient;
        public EnrollmentService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7145/");

        }

        public async Task<List<EnrollmentService>> GetEnrollment()
        {
            try
            {
                await using Stream stream = await _httpClient.GetStreamAsync("api/Enrollment"); // Now relative
                var enrollment = await JsonSerializer.DeserializeAsync<List<EnrollmentService>>(stream);
                return enrollment ?? new List<EnrollmentService>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting course: {ex.Message}");
                return new List<EnrollmentService>();
            }
        }

        public async Task<EnrollmentService> GetEnrollmentById(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Enrollment/{id}"); // Now relative
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var enrollment = JsonSerializer.Deserialize<EnrollmentService>(jsonString, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return enrollment;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting enrollment: {ex.Message}");
                return null;
            }
        }

        public async Task<EnrollmentService?> AddEmployee(EnrollmentService enrollment)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Enrollment", enrollment); // Now relative
                response.EnsureSuccessStatusCode();
                var createdEnrollment = await response.Content.ReadFromJsonAsync<EnrollmentService>();
                return createdEnrollment;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding enrollment: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteEnrollment(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Enrollment/{id}"); // Now relative
                Console.WriteLine($"Delete response status: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting enrollment: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateEnrollmentAsync(int id, Enrollment enrollment)
        {
            var response = await _httpClient.PutAsJsonAsync($"Enrollment/{id}", enrollment);
            return response.IsSuccessStatusCode;
        }


        internal async Task AddEnrollmentAsync(Enrollment enrollment)
        {
            throw new NotImplementedException();
        }
    }
}
