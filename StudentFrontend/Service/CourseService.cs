using StudentFrontend.Model;
using System.Text.Json;

namespace StudentFrontend.Service
{
    public class CourseService
    {
        private readonly HttpClient _httpClient;
        public CourseService() { 
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7145/");
        
        }

        public async Task<List<CourseService>> GetCourses()
        {
            try
            {
                await using Stream stream = await _httpClient.GetStreamAsync("api/Couese");
                var courses = await JsonSerializer.DeserializeAsync<List<CourseService>>(stream);
                return courses ?? new List<CourseService>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting courses:{ex.Message}");
                return new List<CourseService>();
            }
        }

        public async Task<CourseService?> GetCourseById(int id)
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Course/{id}"); // Now relative
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var course = JsonSerializer.Deserialize<CourseService>(jsonString, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return course;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting employee: {ex.Message}");
                return null;
            }
        }
        public async Task<CourseService?> AddEmployee(CourseService course)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Course", course); // Now relative
                response.EnsureSuccessStatusCode();
                var createdCourse = await response.Content.ReadFromJsonAsync<CourseService>();
                return createdCourse;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding course: {ex.Message}");
                throw;
            }

        }

        public async Task<bool> DeleteCourse(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Course/{id}"); // Now relative
                Console.WriteLine($"Delete response status: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting course: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateCourse(int id, CourseService course)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/Course/{id}", course); // Now relative
                Console.WriteLine($"Update response status: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating course: {ex.Message}");
                return false;
            }
        }


    }
}
