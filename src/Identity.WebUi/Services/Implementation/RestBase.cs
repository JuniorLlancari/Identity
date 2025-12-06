using Identity.WebUi.Models;
using System.Net;
using System.Net.Http.Json;
using System.Net.Mime;
using System.Text;
using System.Text.Json;

namespace Identity.WebUi.Proxy.Implementation
{

    public abstract class RestBase
    {
        protected readonly HttpClient HttpClient;

        protected string BaseUrl { get; set; }

        protected RestBase(string baseUrl, HttpClient httpClient)
        {
            BaseUrl = baseUrl;
            HttpClient = httpClient;
        }

        protected async Task<TOutput> SendAsync<TInput, TOutput>(TInput request, HttpMethod method, string url)
            where TOutput : Result
        {

            try
            {
                var separador = url.StartsWith('?') | url.StartsWith('/') ? string.Empty : "/";
                separador = string.IsNullOrEmpty(url) ? string.Empty : separador;

                var requestMessage = new HttpRequestMessage(method, $"{BaseUrl}{separador}{url}");
                requestMessage.Content = new StringContent(JsonSerializer.Serialize(request), Encoding.UTF8,
                    MediaTypeNames.Application.Json);

                var response = await HttpClient.SendAsync(requestMessage);
                var contentString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadFromJsonAsync<TOutput>();
                    var mensaje = response.StatusCode switch
                    {
                        //HttpStatusCode.BadRequest => "No se establecieron todos los datos correctos",
                        //HttpStatusCode.NotFound => "No se encuentra el registro",
                        HttpStatusCode.Conflict => errorResponse?.ErrorMessage,
                        HttpStatusCode.Forbidden => "No tiene permisos para esta accion",
                        HttpStatusCode.Unauthorized => "No tiene autorizacion para esta accion",
                        HttpStatusCode.InternalServerError => "Error en el servidor, contacto con el administrador",
                        _ => errorResponse?.ErrorMessage ?? "Error desconocido"
                    };

                    errorResponse = Activator.CreateInstance<TOutput>();
                    errorResponse.ErrorMessage = mensaje;
                    return errorResponse;
                }

                var result = await response.Content.ReadFromJsonAsync<TOutput>();
                if (result != null)
                {
                    return result;
                }

                throw new InvalidOperationException($"Error en la solicitud {url}");

            }catch(Exception ex)
            {
                var exa = ex;
                throw new InvalidOperationException($"Error en la solicitud {url}");

            }

        }


        protected async Task<TOutput> SendAsync<TOutput>(string url)
            where TOutput : Result
        {
            try
            {
                var separador = url.StartsWith('?') | url.StartsWith('/') ? string.Empty : "/";

                if (string.IsNullOrEmpty(url))
                {
                    separador=string.Empty;
                }

                var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}{separador}{url}");

                var response = await HttpClient.SendAsync(requestMessage);
                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadFromJsonAsync<Result>();
                    throw new InvalidOperationException(errorResponse!.ErrorMessage);
                }

                var result = await response.Content.ReadFromJsonAsync<TOutput>();
                if (result is not null)
                {
                    return result;
                }

                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error en la solicitud {ex.Message}");
            }
        }

        protected async Task<TOutput> SendAsync<TOutput>(string url, HttpMethod httpMethod)
            where TOutput : Result
        {
            try
            {
                var separador = url.StartsWith('?') | url.StartsWith('/') ? string.Empty : "/";

                var requestMessage = new HttpRequestMessage(HttpMethod.Get, $"{BaseUrl}{separador}{url}");

                var response = await HttpClient.SendAsync(requestMessage);

                if (!response.IsSuccessStatusCode)
                {
                    var errorResponse = await response.Content.ReadFromJsonAsync<Result>();
                    throw new InvalidOperationException(errorResponse!.ErrorMessage);
                }

                var result = await response.Content.ReadFromJsonAsync<TOutput>();
                if (result is not null)
                {
                    return result;
                }

                throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Error en la solicitud {ex.Message}");
            }
        }


        protected string BuildQueryString<T>(T request)
        {
            var properties = typeof(T).GetProperties();
            var queryString = new StringBuilder();

            foreach (var prop in properties)
            {
                var value = prop.GetValue(request);
                if (value != null)
                {
                    queryString.Append($"{prop.Name}={Uri.EscapeDataString(value.ToString() ?? string.Empty)}&");
                }
            }

            // Eliminar el último '&' si existe
            if (queryString.Length > 0)
                queryString.Length--;

            return queryString.ToString();
        }

        protected string GenerateQueryString<T>(string paramName, List<T> values)
        {
            if (!values.Any())
            {
                return string.Empty;
            }

            // Generar la cadena query con los valores del parámetro
            var queryString = string.Join("&", values.Select(value => $"{paramName}={Uri.EscapeDataString(value?.ToString() ?? string.Empty)}"));

            return queryString;
        }

    }
}

 