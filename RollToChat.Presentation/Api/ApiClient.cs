using System.Drawing;
using System.Text;
using System.Text.Json;

namespace RollToChat.Presentation.Api;

public class ApiClient : IApiClient
{
    private readonly HttpClient _client;

    public ApiClient(IHttpClientFactory httpClientFactory)
    {
        _client = httpClientFactory.CreateClient("ApiClient"); //creates a client with base url ApiClient //should i have it be RollToChatClient instead maybe?
    }

    public async Task<T> ApiGetAsync<T>(string urlPath) //T tells the method what type to deserialize and return
    {
        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

        HttpResponseMessage response = await _client.GetAsync(urlPath); //sends get request to the endpoint end point should look something like api/Product or such, dunno where it gets api name tho
        if (response.IsSuccessStatusCode)//checks if the HTTP status code was in the 200–299 range (ex: 200 OK). 
        {
            string json = await response.Content.ReadAsStringAsync();// reads the response body as a plain string. At this point it's raw JSON text.
            return JsonSerializer.Deserialize<T>(json, options);//converts that JSON string into an actual object, the T tells the deserializer what shape to expect
            //return deserialized object
        }
        return default; //If T is a reference type it will return null, is a value type (int), it returns 0
    }

    public async Task ApiPostAsync<T>(string urlPath, T data)
    {
        string json = JsonSerializer.Serialize(data);//converts the T object into a JSON string
        StringContent content = new StringContent(json, Encoding.UTF8, "application/json"); //wraps the JSON string into an HTTP content object that can be sent in a request body.The three args are: StringContent(the content[the serialized json], text encoding[it's an Enum], media type[tells the server to expect JSON])
        //StringContent is a HTTP wrapper, can carry any kind of text (plain text, XML, JSON, etc.).
        var http = await _client.PostAsync(urlPath, content); //sends a POST request to endpoint with the Serialized and wrapped JSON body attached
        //post async returns a response message so i can check it to see if the post was successfully saved in the api
    }

    public async Task ApiPutAsync<T>(string urlPath, T data)
    {
        string json = JsonSerializer.Serialize(data);
        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
        await _client.PutAsync(urlPath, content);//Same as post async, it just does a put request instead
    }

    public async Task ApiDeleteAsync(string urlPath)
    {
        await _client.DeleteAsync(urlPath);
    }
}
