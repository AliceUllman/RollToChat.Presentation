using System.Drawing;
using System.Text;
using System.Text.Json;

namespace RollToChat.Presentation.Api;

public class ApiClient : IApiClient
{
    private readonly HttpClient _client;

    #region Study Note
    /*
    httpClientFactory.CreateClient(clientName)
    A factory method that creates and returns a configured HttpClient instance.
    Rather than instantiating HttpClient directly, the factory manages its lifecycle and configuration, 
    and the client name argument tells it which pre-configured client to retrieve.
    */
    #endregion
    public ApiClient(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient("ApiClient");
    }


    #region Study Note
    /*
    JsonSerializerOptions — PropertyNameCaseInsensitive
    A configuration object passed to the deserializer. Setting PropertyNameCaseInsensitive to true means the deserializer will match 
    JSON properties to C# properties regardless of casing differences between the two.

    HttpClient.GetAsync(urlPath)
    Sends an HTTP GET request to the given endpoint, typically a path like api/Product. 
    Returns an HttpResponseMessage containing the server's response.

    HttpResponseMessage.IsSuccessStatusCode
    A boolean property that checks whether the HTTP status code falls in the 200–299 success range (e.g. 200 OK).

    response.Content.ReadAsStringAsync()
    Reads the response body and returns it as a plain string, just raw JSON text.

    JsonSerializer.Deserialize<T>(json, options)
    Converts the raw JSON string into an actual C# object. 
    The type parameter T tells the deserializer what shape to expect when mapping the JSON properties.

    default
    if the request was not successful then default will set value reference to null and value types like int to 0.
    */
    #endregion
    public async Task<T> ApiGetAsync<T>(string urlPath)
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        HttpResponseMessage response = await _client.GetAsync(urlPath);
        if (response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<T>(json, options);
        }
        return default;
    }

    #region Study Note
    /*
        JsonSerializer.Serialize(data); 
        takes a generic object and turns it ino a Json string

        StringContent(content, text encoding, media type)
        An HTTP wrapper class that packages a string for use in an HTTP request body, 
        capable of carrying any kind of text such as plain text, XML, or JSON. 
        The first argument is the string being sent, the second specifies how the text is encoded (typically UTF-8), 
        and the third declares the format via a media type so the receiving server knows how to interpret the payload.

        var http = await _client.PostAsync(urlPath, content);
        The wrapped content is posted to the endpoint, returns a response message (Ex: 200-OK, 404-NotFound).
    */
    #endregion
    public async Task ApiPostAsync<T>(string urlPath, T data)
    {
        string json = JsonSerializer.Serialize(data);
        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
        var http = await _client.PostAsync(urlPath, content); 
    }

    public async Task ApiPutAsync<T>(string urlPath, T data)
    {
        string json = JsonSerializer.Serialize(data);
        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
        await _client.PutAsync(urlPath, content);
    }

    public async Task ApiDeleteAsync(string urlPath)
    {
        await _client.DeleteAsync(urlPath);
    }
}
