using ProductManagment.API.Shared;
using System.Net;

namespace ProductManagment.blazor.API;

public class TidyHttpClient
{
    private readonly HttpClient _http;
    public TidyHttpClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<Result<Response>> GetAsync<Response>(string url)
    {
        var response = await _http.GetAsync(url);
        return await ReturnResultResponse<Response>(response);

    }

    public async Task<Result<Response>> PutAsync<Request,Response>(string url, Request request)
    {
        var response = await _http.PutAsJsonAsync(url,request);
        return await ReturnResultResponse<Response>(response);

    }

    public async Task<Result<Response>> PostAsync<Request, Response>(string url, Request request)
    {
        var response = await _http.PostAsJsonAsync(url, request);
        return await ReturnResultResponse<Response>(response);

    }

    private static async Task<Result<Response>> ReturnResultResponse<Response>(HttpResponseMessage response)
    {

        if (response.IsSuccessStatusCode)
        {
            return Result.Success(await response.Content.ReadFromJsonAsync<Response>());
        }
        else if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            var error = await response.Content.ReadAsStringAsync();
            return Result.Failure<Response>(error);
        }
        else
        {
            return Result.Failure<Response>("Sorry, there was an error. Please try again later");
        }
    }
}
