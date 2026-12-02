
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using InspectorManagementApplication.DTOs;
using InspectorManagementApplication.Mappers;
using InspectorManagementApplication.Models;

namespace InspectorManagementApplication.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    private const int MaxGetRetries = 2;
    private const int GetAttemptTimeoutSeconds = 5;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // GET: Retrieve all inspections with retry and cancellation support.
    public async Task<List<Inspection>> GetInspectionsAsync(
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response =
            await SendGetWithRetryAsync(
                "inspections",
                cancellationToken);

        string json = await response.Content.ReadAsStringAsync(
            cancellationToken);

        try
        {
            List<InspectionDto> inspectionDtos =
                JsonSerializer.Deserialize<List<InspectionDto>>(
                    json,
                    JsonOptions) ?? new List<InspectionDto>();

            return inspectionDtos
                .Select(InspectionMapper.ToModel)
                .ToList();
        }
        catch (JsonException)
        {
            throw new ApiException(
                "The server returned data that could not be processed.");
        }
    }

    // GET: Retrieve an inspection by its remote string ID.
    public async Task<Inspection?> GetInspectionByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        using HttpResponseMessage response =
            await SendGetWithRetryAsync(
                $"inspections/{Uri.EscapeDataString(id)}",
                cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
            return null;

        string json = await response.Content.ReadAsStringAsync(
            cancellationToken);

        try
        {
            InspectionDto? inspectionDto =
                JsonSerializer.Deserialize<InspectionDto>(
                    json,
                    JsonOptions);

            return inspectionDto == null
                ? null
                : InspectionMapper.ToModel(inspectionDto);
        }
        catch (JsonException)
        {
            throw new ApiException(
                "The server returned data that could not be processed.");
        }
    }

    // POST: Create a new inspection.
    // No automatic retries to avoid duplicate records.
    public async Task<Inspection> CreateInspectionAsync(
        Inspection inspection,
        CancellationToken cancellationToken = default)
    {
        InspectionDto inspectionDto =
            InspectionMapper.ToDto(inspection);

        string json = JsonSerializer.Serialize(
            inspectionDto,
            JsonOptions);

        using StringContent content = new(
            json,
            Encoding.UTF8,
            "application/json");

        using HttpResponseMessage response =
            await SendWriteRequestAsync(
                () => _httpClient.PostAsync(
                    "inspections",
                    content,
                    cancellationToken),
                cancellationToken);

        string responseJson =
            await response.Content.ReadAsStringAsync(
                cancellationToken);

        InspectionDto? createdDto;

        try
        {
            createdDto =
                JsonSerializer.Deserialize<InspectionDto>(
                    responseJson,
                    JsonOptions);
        }
        catch (JsonException)
        {
            throw new ApiException(
                "The server returned an invalid response after creating the inspection.");
        }

        return createdDto == null
            ? throw new ApiException(
                "The server did not return the created inspection.")
            : InspectionMapper.ToModel(createdDto);
    }

    // PUT: Update an existing inspection using its remote string ID.
    // No automatic retries to avoid uncertain write outcomes.
    public async Task<Inspection> UpdateInspectionAsync(
        string id,
        Inspection inspection,
        CancellationToken cancellationToken = default)
    {
        InspectionDto inspectionDto =
            InspectionMapper.ToDto(inspection);

        string json = JsonSerializer.Serialize(
            inspectionDto,
            JsonOptions);

        using StringContent content = new(
            json,
            Encoding.UTF8,
            "application/json");

        using HttpResponseMessage response =
            await SendWriteRequestAsync(
                () => _httpClient.PutAsync(
                    $"inspections/{Uri.EscapeDataString(id)}",
                    content,
                    cancellationToken),
                cancellationToken);

        string responseJson =
            await response.Content.ReadAsStringAsync(
                cancellationToken);

        InspectionDto? updatedDto;

        try
        {
            updatedDto =
                JsonSerializer.Deserialize<InspectionDto>(
                    responseJson,
                    JsonOptions);
        }
        catch (JsonException)
        {
            throw new ApiException(
                "The server returned an invalid response after updating the inspection.");
        }

        return updatedDto == null
            ? throw new ApiException(
                "The server did not return the updated inspection.")
            : InspectionMapper.ToModel(updatedDto);
    }

    // GET retry logic: initial attempt + maximum two retries.
    // Each attempt has a maximum duration of five seconds.
    private async Task<HttpResponseMessage> SendGetWithRetryAsync(
        string requestUri,
        CancellationToken cancellationToken)
    {
        for (int attempt = 0; attempt <= MaxGetRetries; attempt++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            using CancellationTokenSource timeoutSource =
                new(TimeSpan.FromSeconds(GetAttemptTimeoutSeconds));

            using CancellationTokenSource linkedSource =
                CancellationTokenSource.CreateLinkedTokenSource(
                    cancellationToken,
                    timeoutSource.Token);

            try
            {
                HttpResponseMessage response =
                    await _httpClient.GetAsync(
                        requestUri,
                        linkedSource.Token);

                if (response.IsSuccessStatusCode ||
                    response.StatusCode == HttpStatusCode.NotFound)
                {
                    return response;
                }

                bool shouldRetry =
                    (int)response.StatusCode >= 500 &&
                    attempt < MaxGetRetries;

                if (shouldRetry)
                {
                    response.Dispose();

                    await Task.Delay(
                        TimeSpan.FromSeconds(attempt + 1),
                        cancellationToken);

                    continue;
                }

                ApiException exception =
                    CreateHttpException(response.StatusCode);

                response.Dispose();

                throw exception;
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (OperationCanceledException)
            {
                if (attempt == MaxGetRetries)
                {
                    throw new ApiException(
                        "The server did not respond within the allowed time. Please try again.");
                }

                await Task.Delay(
                    TimeSpan.FromSeconds(attempt + 1),
                    cancellationToken);
            }
            catch (HttpRequestException)
            {
                if (attempt == MaxGetRetries)
                {
                    throw new ApiException(
                        "Unable to connect to the server. Please check that json-server is running.");
                }

                await Task.Delay(
                    TimeSpan.FromSeconds(attempt + 1),
                    cancellationToken);
            }
        }

        throw new ApiException(
            "Unable to retrieve inspections. Please try again.");
    }

    // POST and PUT: no automatic retries.
    private async Task<HttpResponseMessage> SendWriteRequestAsync(
        Func<Task<HttpResponseMessage>> request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        try
        {
            HttpResponseMessage response = await request();

            if (!response.IsSuccessStatusCode)
            {
                ApiException exception =
                    CreateHttpException(response.StatusCode);

                response.Dispose();

                throw exception;
            }

            return response;
        }
        catch (OperationCanceledException)
            when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (OperationCanceledException)
        {
            throw new ApiException(
                "The request timed out. Please check the server before trying again.");
        }
        catch (HttpRequestException)
        {
            throw new ApiException(
                "Unable to connect to the server. Please check your network connection.");
        }
    }

    // Convert HTTP status codes into friendly messages.
    private static ApiException CreateHttpException(
        HttpStatusCode statusCode)
    {
        int statusCodeNumber = (int)statusCode;

        if (statusCodeNumber >= 400 && statusCodeNumber < 500)
        {
            return statusCode switch
            {
                HttpStatusCode.NotFound =>
                    new ApiException("The requested inspection was not found."),

                HttpStatusCode.Unauthorized =>
                    new ApiException("You are not authorized to perform this operation."),

                HttpStatusCode.Forbidden =>
                    new ApiException("You do not have permission to perform this operation."),

                HttpStatusCode.BadRequest =>
                    new ApiException("The request contains invalid information."),

                _ =>
                    new ApiException("The request could not be completed. Please check the information and try again.")
            };
        }

        if (statusCodeNumber >= 500)
        {
            return new ApiException(
                "The server is currently unavailable. Please try again later.");
        }

        return new ApiException(
            "Something went wrong while communicating with the server.");
    }
}

// Custom exception containing a safe, user-friendly message.
public class ApiException : Exception
{
    public ApiException(string userMessage)
        : base(userMessage)
    {
    }
}
