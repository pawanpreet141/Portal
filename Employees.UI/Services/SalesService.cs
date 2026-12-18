
using Employees.UI.Models.Sales;
using System.Net.Http.Json;
using System.Text.Json;


namespace Employees.UI.Services
{
    public class SalesService
    {
        private readonly HttpClientWrapper _http;

        public SalesService(HttpClientWrapper http)
        {
            _http = http;
        }

        // 1. MANAGER ASSIGNS SALES TARGET
        public async Task<ApiResponse> AssignTarget(
            CreateSalesTargetRequest request)
        {
            var response = await _http.PostAsync(
                "api/SalesTarget/assign", request);

            return await ReadResponse(response);
        }

        // 2. EMPLOYEE VIEWS MONTHLY TARGET
        public async Task<SalesTargetResponse?> GetMyTarget(
            int month, int year)
        {
            return await _http.GetAsync<SalesTargetResponse>(
                $"api/SalesTarget/my-target?month={month}&year={year}");
        }

        // 3. EMPLOYEE OR MANAGER ADDS SALES
        public async Task<ApiResponse> AddSale(
            CreateSalesRecordRequest request)
        {
            var response = await _http.PostAsync(
                "api/SalesTarget/add-sale", request);

            return await ReadResponse(response);
        }

        // 4. MANAGER VERIFIES SALES
        public async Task<ApiResponse> VerifySale(
            int id,
            VerifySalesRecordRequest request)
        {
            var response = await _http.PutAsync(
                $"api/SalesTarget/verify-sale/{id}", request);

            return await ReadResponse(response);
        }

        // 5. MANAGER / ADMIN VIEW ALL TARGETS
        public async Task<JsonElement?> GetAllTargets()
        {
            return await _http.GetAsync<JsonElement>(
                "api/SalesTarget/all");
        }

        // 6. MANAGER / ADMIN VIEW INCENTIVES
        public async Task<JsonElement?> GetIncentives()
        {
            return await _http.GetAsync<JsonElement>(
                "api/SalesTarget/incentives");
        }

        // 7. EMPLOYEE VIEWS OWN INCENTIVE
        public async Task<JsonElement?> GetMyIncentive(int targetId)
        {
            return await _http.GetAsync<JsonElement>(
                $"api/SalesTarget/my-incentive?targetId={targetId}");
        }

        // 8. MANAGER APPROVES INCENTIVE
        public async Task<ApiResponse> ApproveIncentive(
            int id,
            ApproveIncentiveRequest request)
        {
            var response = await _http.PostAsync(
                $"api/SalesTarget/approve-incentive/{id}",
                request);

            return await ReadResponse(response);
        }

        // 9. MANAGER RECALCULATES INCENTIVE
        public async Task<ApiResponse> RecalculateIncentive(
            int targetId)
        {
            var response = await _http.PostAsync(
                $"api/SalesTarget/recalculate-incentive/{targetId}",
                new { });

            return await ReadResponse(response);
        }

        // COMMON API RESPONSE HANDLER
        private async Task<ApiResponse> ReadResponse(
            HttpResponseMessage response)
        {
            using (response)
            {
                var text = await response.Content.ReadAsStringAsync();

                return new ApiResponse
                {
                    Success = response.IsSuccessStatusCode,
                    Message = response.IsSuccessStatusCode
                        ? ReadMessage(text)
                        : $"HTTP {(int)response.StatusCode}: {ReadMessage(text)}"
                };
            }
        }

        private string ReadMessage(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return "Operation completed.";

            try
            {
                using var document = JsonDocument.Parse(text);

                if (document.RootElement.TryGetProperty(
                    "message", out var message))
                {
                    return message.GetString() ?? text;
                }
            }
            catch (JsonException)
            {
                return text;
            }

            return text;
        }


        // GET SALES EMPLOYEES FOR MANAGER
        public async Task<List<SalesEmployeeModel>?> GetSalesEmployees()
        {
            return await _http.GetAsync<List<SalesEmployeeModel>>(
                "api/SalesTarget/sales-employees");
        }

        // MANAGER VIEWS PENDING SALES RECORDS
        public async Task<List<PendingSalesRecordModel>?> GetPendingSales()
        {
            return await _http.GetAsync<List<PendingSalesRecordModel>>(
                "api/SalesTarget/pending-sales");
        }




        public async Task<EmployeeIncentiveModel?> GetMyIncentiveDetails(int targetId)
        {
            return await _http.GetAsync<EmployeeIncentiveModel>(
                $"api/SalesTarget/my-incentive?targetId={targetId}");
        }

        public async Task<List<IncentiveResponse>?> GetAllIncentiveDetails()
        {
            return await _http.GetAsync<List<IncentiveResponse>>(
                "api/SalesTarget/incentives");
        }



        // EMPLOYEE VIEWS OWN SALES HISTORY

        public async Task<List<SalesHistoryResponse>?> GetMySalesHistory()
        {
            return await _http.GetAsync<List<SalesHistoryResponse>>(
                "api/SalesTarget/my-sales-history");
        }

        public async Task<SalesDashboardModel?> GetSalesDashboard(
    int month,
    int year)
        {
            return await _http.GetAsync<SalesDashboardModel>(
                $"api/SalesTarget/sales-dashboard?month={month}&year={year}");
        }



        public async Task<AdminSalesDashboardModel?> GetAdminSalesDashboard(
            int month,
            int year)
        {
            return await _http.GetAsync<AdminSalesDashboardModel>(
                $"api/SalesTarget/admin-sales-dashboard?month={month}&year={year}");
        }

    }
}
