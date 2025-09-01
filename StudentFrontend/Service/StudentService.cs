using StudentFrontend.Model;
using System.Text.Json;

namespace StudentFrontend.Service
{
    public class StudentService
    {
        private readonly HttpClient _httpClient;

        public StudentService()
        {
            _httpClient = new HttpClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7090/");
        }

        public async Task<List<Student>> GetStudents() // Changed from StudentService to Student
        {
            try
            {
                await using Stream stream = await _httpClient.GetStreamAsync("api/Student");
                var students = await JsonSerializer.DeserializeAsync<List<Student>>(stream); // Changed here
                return students ?? new List<Student>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting students: {ex.Message}");
                return new List<Student>();
            }
        }

        public async Task<Student?> GetStudentById(int id) // Changed from StudentService to Student
        {
            try
            {
                var response = await _httpClient.GetAsync($"api/Student/{id}");
                if (response.IsSuccessStatusCode)
                {
                    var jsonString = await response.Content.ReadAsStringAsync();
                    var student = JsonSerializer.Deserialize<Student>(jsonString, new JsonSerializerOptions // Changed here
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    return student;
                }
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error getting student: {ex.Message}");
                return null;
            }
        }

        public async Task<Student?> AddStudent(Student student) // Changed parameter and return type
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Student", student);
                response.EnsureSuccessStatusCode();
                var createdStudent = await response.Content.ReadFromJsonAsync<Student>(); // Changed here
                return createdStudent;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding student: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeleteStudent(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/Student/{id}");
                Console.WriteLine($"Delete response status: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting student: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> UpdateStudent(int id, Student student) // Changed parameter type
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/Student/{id}", student);
                Console.WriteLine($"Update response status: {response.StatusCode}");
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating student: {ex.Message}");
                return false;
            }
        }
    }
}