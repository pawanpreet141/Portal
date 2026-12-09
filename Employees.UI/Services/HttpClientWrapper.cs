using Employees.UI.Models;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Employees.UI.Services
{
    public class HttpClientWrapper
    {
        private readonly HttpClient _httpClient;
        private readonly UserSession _userSession;

        public HttpClientWrapper(
            HttpClient httpClient,
            UserSession userSession)
        {
            _httpClient = httpClient;
            _userSession = userSession;
        }

        public async Task<HttpResponseMessage> PostAsync<T>(
            string url,
            T data)
        {
            using var request = new HttpRequestMessage(
                HttpMethod.Post, url);

            request.Content = JsonContent.Create(data);
            AddAuthorizationHeader(request);

            return await _httpClient.SendAsync(request);
        }


        public async Task<T?> GetAsync<T>(string url)
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            AddAuthorizationHeader(request);

            var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<T>();
        }


        public async Task<ManagerDashboardModel?> GetManagerDashboard()
        {
            return await GetAsync<ManagerDashboardModel>(
                "api/Account/manager-dashboard");
        }



        public async Task<AdminDashboardModel?> GetAdminDashboard()
        {
            return await GetAsync<AdminDashboardModel>(
                "api/Admin/dashboard-stats");
        }





        public async Task<HttpResponseMessage> PutAsync<T>(
            string url, T data)
        {
            using var request = new HttpRequestMessage(HttpMethod.Put, url);
            request.Content = JsonContent.Create(data);
            AddAuthorizationHeader(request);

            return await _httpClient.SendAsync(request);
        }

        public async Task<HttpResponseMessage> DeleteAsync(string url)
        {
            using var request = new HttpRequestMessage(HttpMethod.Delete, url);
            AddAuthorizationHeader(request);

            return await _httpClient.SendAsync(request);
        }



        public async Task<LoginResponse?> Login(
            LoginRequest request)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "api/Account/login", request);

                var text = await response.Content.ReadAsStringAsync();

               
                Console.WriteLine("LOGIN RESPONSE: " + text);

                if (!response.IsSuccessStatusCode)
                {
                    return new LoginResponse
                    {
                        Success = false,
                        Message = string.IsNullOrWhiteSpace(text)
                            ? $"Login failed: HTTP {(int)response.StatusCode}"
                            : text
                    };
                }

                var result = JsonSerializer.Deserialize<LoginResponse>(
                    text,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result != null)
                    result.Success = true;

                return result;
            }
            catch (Exception ex)
            {
                return new LoginResponse
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResponse> CreateManager(
            CreateManagerRequest request)
        {
            try
            {
                var response = await PostAsync(
                    "api/Account/create-manager", request);

                var text = await response.Content.ReadAsStringAsync();

                return new ApiResponse
                {
                    Success = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode
                        ? "Manager created successfully."
                        : text
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ApiResponse> CreateDepartmentAccount(
    CreateDepartmentAccountRequest request)
        {
            try
            {
                var response = await PostAsync(
                    "api/Account/create-department-account",
                    request);

                var text = await response.Content.ReadAsStringAsync();

                return new ApiResponse
                {
                    Success = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode
                        ? "Account created successfully."
                        : text
                };
            }
            catch (HttpRequestException)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "Unable to connect to the API."
                };
            }
        }


        public async Task<ApiResponse> CreateDepartmentAccount(
            CreateDepartmentRequest request)
        {
            try
            {
                var response = await PostAsync(
                    "api/Account/create-department-account",
                    request);

                var text = await response.Content.ReadAsStringAsync();

                return new ApiResponse
                {
                    Success = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode
                        ? "Account created successfully."
                        : text
                };
            }
            catch (HttpRequestException)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "Unable to connect to the API."
                };
            }
        }




        public async Task<ApiResponse?> Signup(SignupRequest request)
        {
            try
            {
                // PostAsync adds the logged-in user's JWT token.
                var response = await PostAsync(
                    "api/Account/signup", request);

                var text = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"SIGNUP STATUS: {(int)response.StatusCode}");
                Console.WriteLine($"SIGNUP RESPONSE: {text}");

                return new ApiResponse
                {
                    Success = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode
                        ? "Employee account created successfully."
                        : $"HTTP {(int)response.StatusCode}: {text}"
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"SIGNUP ERROR: {ex}");

                return new ApiResponse
                {
                    Success = false,
                    Message = $"Signup failed: {ex.Message}"
                };
            }
        }




        public async Task<ApiResponse> RequestPasswordOtp(string email)
        {
            try
            {
                var request = new
                {
                    Email = email
                };

                var response = await _httpClient.PostAsJsonAsync(
                    "api/Account/forgot-password",
                    request);

                var text = await response.Content.ReadAsStringAsync();

                // Read the actual message returned by API.
                string message = string.Empty;

                if (!string.IsNullOrWhiteSpace(text))
                {
                    try
                    {
                        using var document = JsonDocument.Parse(text);

                        if (document.RootElement.TryGetProperty(
                            "message", out var messageElement))
                        {
                            message = messageElement.GetString() ?? string.Empty;
                        }
                    }
                    catch (JsonException)
                    {
                        message = text;
                    }
                }

                if (!response.IsSuccessStatusCode)
                {
                    return new ApiResponse
                    {
                        Success = false,
                        Message = string.IsNullOrWhiteSpace(message)
                            ? "Unable to process your request."
                            : message
                    };
                }

                return new ApiResponse
                {
                    Success = true,
                    Message = string.IsNullOrWhiteSpace(message)
                        ? "OTP sent successfully."
                        : message
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "Unable to connect to the server: " + ex.Message
                };
            }
        }




        public async Task<VerifyOtpResponse> VerifyPasswordOtp(
            string email,
            string otp)
        {
            try
            {
                var request = new
                {
                    Email = email,
                    Otp = otp
                };

                var response = await _httpClient.PostAsJsonAsync(
                    "api/Account/verify-otp",
                    request);

                var text = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    return new VerifyOtpResponse
                    {
                        Success = false,
                        Message = "Invalid or expired OTP."
                    };
                }

                var result = JsonSerializer.Deserialize<VerifyOtpResponse>(
                    text,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (result == null)
                {
                    return new VerifyOtpResponse
                    {
                        Success = false,
                        Message = "Unable to verify OTP."
                    };
                }

                result.Success = true;
                return result;
            }
            catch (Exception ex)
            {
                return new VerifyOtpResponse
                {
                    Success = false,
                    Message = "Unable to connect to API: " + ex.Message
                };
            }
        }





        public async Task<ApiResponse> ResetPassword(
            string email,
            string resetToken,
            string newPassword,
            string confirmPassword)
        {
            try
            {
                var request = new
                {
                    Email = email,
                    ResetToken = resetToken,
                    NewPassword = newPassword,
                    ConfirmPassword = confirmPassword
                };

                var response = await _httpClient.PostAsJsonAsync(
                    "api/Account/reset-password",
                    request);

                var text = await response.Content.ReadAsStringAsync();

                return new ApiResponse
                {
                    Success = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode
                        ? "Password changed successfully."
                        : text
                };
            }
            catch (Exception ex)
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "Unable to connect to API: " + ex.Message
                };
            }
        }


        private void AddAuthorizationHeader(
            HttpRequestMessage request)
        {
            if (!string.IsNullOrWhiteSpace(_userSession.Token))
            {
                request.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer", _userSession.Token);
            }
        }
        // GET OTP RESEND TIMER
        public async Task<int> GetOtpResendWaitSeconds(string email)
        {
            try
            {
                var url = "api/Account/otp-resend-status?email=" +
                          Uri.EscapeDataString(email);

                var response = await _httpClient.GetAsync(url);

                if (!response.IsSuccessStatusCode)
                    return 0;

                var result = await response.Content.ReadFromJsonAsync<OtpTimerResponse>();

                return result?.RetryAfterSeconds ?? 0;
            }
            catch
            {
                return 0;
            }
        }


        // RESEND PASSWORD OTP
        public async Task<ApiResponse> ResendPasswordOtp(string email)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync(
                    "api/Account/resend-otp",
                    new { Email = email });

                var text = await response.Content.ReadAsStringAsync();

                string message = "Unable to resend OTP.";
                int retrySeconds = 0;

                try
                {
                    using var document = JsonDocument.Parse(text);

                    var root = document.RootElement;

                    if (root.TryGetProperty("message", out var msg))
                        message = msg.GetString() ?? message;

                    if (root.TryGetProperty(
                        "retryAfterSeconds", out var retry))
                    {
                        retrySeconds = retry.GetInt32();
                    }
                }
                catch (JsonException)
                {
                    // Keep default message.
                }

                return new ApiResponse
                {
                    Success = response.IsSuccessStatusCode,
                    Message = message,
                    RetryAfterSeconds = retrySeconds
                };
            }
            catch
            {
                return new ApiResponse
                {
                    Success = false,
                    Message = "Unable to connect to the server."
                };
            }
        }


        public async Task<List<AdminDashboardPerson>?> GetAdminDashboardPeople(
            string role)
        {
            try
            {
                string url = "api/Admin/dashboard-people?role=" +
                             Uri.EscapeDataString(role);

                return await GetAsync<List<AdminDashboardPerson>>(url);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Dashboard people error: " + ex.Message);
                return null;
            }
        }


    }


    public class LoginRequest
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class SignupRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }

    public class CreateManagerRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }


    public class CreateDepartmentRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }

    public class CreateDepartmentAccountRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
    }


    public class ApiResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public int RetryAfterSeconds { get; set; }
    }

    public class LoginResponse
    {
        public bool Success { get; set; }
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }



    public class VerifyOtpResponse
    {
        public bool Success { get; set; }

        public string ResetToken { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }

    public class OtpTimerResponse
    {
        public int RetryAfterSeconds { get; set; }
    }

}
