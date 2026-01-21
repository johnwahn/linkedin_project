using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Reflection;
using System.Net;
using Integrations.Models.Entities;
using System.Text.Json;
using Common.Utilities;
using System.Collections;
using TenantConfigurationManagement.Services;
using TenantConfigurationManagement.Abstracts;

namespace Integrations.Middleware
{
    public class RequestHandler
    {
        private readonly ILogger<RequestHandler> _logger;
        private readonly CustomerSystemFactory _systemFactory;

        public RequestHandler(ILogger<RequestHandler> logger, CustomerSystemFactory systemFactory)
        {
            _logger = logger;
            _systemFactory = systemFactory ?? throw new ArgumentNullException(nameof(CustomerSystemFactory));
        }

        public async Task<ObjectResult> ProcessRequest(HttpRequest httpRequest, object? entity = null)
        {
            try
            {
                RequestDetails details = GetRequestDetails(httpRequest, entity);

                var tenantLogger = new TenantLogger<RequestHandler>(_logger, details.tenantId);
                tenantLogger.LogInformation($"Function {details.methodName} called by {details.tenantId}");

                var system = await _systemFactory.GetOrCreateSystem(
                    details.tenantId,
                    details.systemId,
                    details.systemType);

                return details.shortMethodName.ToUpper() switch
                {
                    var name when name == $"{details.systemType.ToString().ToUpper()}_CONFIGS"
                        => ProcessConfigsRequest(system),
                    var name when name == $"{details.systemType.ToString().ToUpper()}_SYSTEMS"
                        => ProcessSystemsRequest(system),
                    var name when name == $"{details.systemType.ToString().ToUpper()}_SYSTEMS_CUSTOMFIELDS"
                        => ProcessSystemsCustomFieldsRequest(system),
                    _ => await ProcessFunctionRequest(details, system)
                };
            }
            catch (HttpRequestException ex) when (ex.StatusCode == HttpStatusCode.UnprocessableEntity)
            {
                _logger.LogCritical(ex.Message);
                return HandleApiError(ex, "ValidationError", HttpStatusCode.UnprocessableEntity, entity ?? string.Empty);
            }
            catch (HttpRequestException ex)
            {
                _logger.LogCritical(ex.Message);
                return HandleApiError(ex, "CustomerSystem", HttpStatusCode.BadGateway, entity ?? string.Empty);
            }
            catch (AggregateException ex)
            {
                _logger.LogCritical(ex.Message);
                return HandleApiError(ex, "AggregateException", HttpStatusCode.BadGateway, entity ?? string.Empty);
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex.Message);
                return HandleApiError(ex, "UnexpectedError", HttpStatusCode.InternalServerError, entity ?? string.Empty);
            }
        }
        private async Task<ObjectResult> ProcessFunctionRequest(RequestDetails details, CustomerSystem system)
        {
            try
            {
                var tenantLogger = new TenantLogger<RequestHandler>(_logger, details.tenantId);

                MethodInfo method = GetCustomerSystemMethod(details, system);
                tenantLogger.LogInformation($"System Identified: {system.GetSystemName()} | Method Identified: {method.Name}");

                var startTime = DateTime.UtcNow;
                object response = await InvokeCustomerSystemMethod(details, system, method);
                var executionTime = (DateTime.UtcNow - startTime).TotalMilliseconds;

                tenantLogger.LogInformation($"Method {method.Name} executed successfully in {executionTime}ms");

                var responseMetadata = GetResponseMetadata(response);
                tenantLogger.LogInformation($"Response Metadata: {JsonSerializer.Serialize(responseMetadata)}");

                return new OkObjectResult(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ProcessFunctionRequest");
                throw;
            }
        }
        private ObjectResult ProcessSystemsRequest(CustomerSystem system)
        {
            try
            {
                var portal = new Dictionary<string, string>
                {
                    ["id"] = system.GetSystemId()?.ToString() ?? string.Empty,
                    ["name"] = system.GetSystemName()
                };

                return new OkObjectResult(new[] { portal });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ProcessSystemsRequest");
                throw;
            }
        }

        private ObjectResult ProcessSystemsCustomFieldsRequest(CustomerSystem system)
        {
            try
            {
                var customFields = system.GetCustomFields();
                return new OkObjectResult(customFields);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ProcessSystemsCustomFieldsRequest");
                throw;
            }
        }

        private ObjectResult ProcessConfigsRequest(CustomerSystem system)
        {
            try
            {
                var config = system.GetConfig();
                return new OkObjectResult(config);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ProcessConfigsRequest");
                throw;
            }
        }

        #region Helper Methods
        private Dictionary<string, string> GetResponseMetadata(object response)
        {
            var metadata = new Dictionary<string, string>();

            // Get the actual generic type name instead of "List`1"
            var typeName = response.GetType();
            metadata["Type"] = typeName.IsGenericType
                ? $"List<{typeName.GetGenericArguments()[0].Name}>"  // Shows "List<Order>" instead of "List`1"
                : typeName.Name;

            // Format sizes in KB/MB for better readability
            if (response is IEnumerable enumerable)
            {
                metadata["Count"] = enumerable.Cast<object>().Count().ToString("N0");  // Adds thousand separators
            }

            try
            {
                long sizeBytes = JsonSerializer.Serialize(response).Length;
                metadata["Size"] = FormatByteSize(sizeBytes);
            }
            catch
            {
                metadata["Size"] = "Unable to calculate";
            }

            return metadata;
        }

        private string FormatByteSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double size = bytes;

            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size /= 1024;
            }

            return $"{size:N2} {sizes[order]}";  // Shows "11.27 MB" instead of "11815541 bytes"
        }
        public struct RequestDetails
        {
            public CustomerSystemType systemType;
            public string methodName;
            public string shortMethodName;
            public string httpMethod;
            public string tenantId;
            public Guid? systemId;
            public object? entity;
            public string version;
            public List<ParameterFilter> parameters;
        }

        private RequestDetails GetRequestDetails(HttpRequest httpRequest, object? entity = null)
        {
            RequestDetails details = new RequestDetails();
            details.systemType = GetSystemType(httpRequest);
            details.version = GetApiVersion(httpRequest);
            details.entity = entity;
            details.methodName = GetMethodName(httpRequest, details.version, details.entity);
            details.shortMethodName = GetShortMethodName(httpRequest); // Not used
            details.httpMethod = httpRequest.Method.ToUpper();
            details.tenantId = httpRequest.Headers["x-tenant-id"].FirstOrDefault() ?? string.Empty;
            details.systemId = GetSystemId(httpRequest);
            details.parameters = GetParameters(httpRequest);

            if (string.IsNullOrEmpty(details.tenantId))
            {
                throw new Exception($"x-tenant-id is mandatory.");
            }

            if (details.httpMethod != "GET" && details.entity == null)
            {
                throw new Exception($"Request body is mandatory for {details.httpMethod}");
            }

            if(details.httpMethod == "GET" && details.entity == null && details.parameters.Count > 0)
            {
                details.entity = details.parameters;
            }

            return details;
        }

        public static string GetApiVersion(HttpRequest httpRequest)
        {
            // Check if API version exists in headers
            if (httpRequest.Headers.TryGetValue("X-API-Version", out var versionHeader) ||
                httpRequest.Headers.TryGetValue("api-version", out versionHeader))
            {
                var version = versionHeader.FirstOrDefault();
                if (!string.IsNullOrEmpty(version))
                {
                    // Ensure version starts with 'v'
                    return version.StartsWith("v", StringComparison.OrdinalIgnoreCase)
                        ? version.ToLower()
                        : $"v{version}";
                }
            }

            return "v1"; // Default if no version header found
        }

        public MethodInfo GetCustomerSystemMethod(RequestDetails details, CustomerSystem system)
        {
            MethodInfo? method = null;
            var methodName = details.methodName;
            var systemType = system.GetType();

            // Get all methods with the specified name
            var methods = systemType.GetMethods()
                .Where(m => m.Name == methodName)
                .ToList();

            if (methods.Count == 0)
            {
                throw new InvalidOperationException($"No methods found with name '{methodName}' in {systemType.Name}");
            }

            if (details.entity == null)
            {
                // Look for method with no parameters
                method = methods.FirstOrDefault(m => m.GetParameters().Length == 0);
                if (method == null)
                {
                    throw new ArgumentException($"No parameterless method found with name '{methodName}' in {systemType.Name}.");
                }
            }
            else
            {
                var parameterType = details.entity.GetType();

                // If the entity is an array or collection of parameters, match methods with multiple parameters
                if (parameterType.IsArray || (parameterType.IsGenericType && parameterType.GetGenericTypeDefinition() == typeof(List<>)))
                {
                    // Look for method where parameter types match the array/list elements
                    method = methods.FirstOrDefault(m =>
                    {
                        var parameters = m.GetParameters();

                        // Get the actual list of elements
                        IList entityElements;
                        Type elementType;

                        if (parameterType.IsArray)
                        {
                            entityElements = (Array)details.entity;
                            elementType = parameterType.GetElementType();
                        }
                        else
                        {
                            entityElements = (IList)details.entity;
                            elementType = parameterType.GetGenericArguments()[0];
                        }

                        // Check if we have a method that takes a single parameter of type List<T>
                        if (parameters.Length == 1)
                        {
                            var paramType = parameters[0].ParameterType;
                            if (paramType.IsGenericType &&
                                paramType.GetGenericTypeDefinition() == typeof(List<>) &&
                                paramType.GetGenericArguments()[0] == elementType)
                            {
                                return true;
                            }
                        }

                        // If not a single List<T> parameter, check if parameters match individual elements
                        if (parameters.Length != entityElements.Count)
                            return false;

                        // Check if each parameter type matches corresponding entity element type
                        for (int i = 0; i < parameters.Length; i++)
                        {
                            var element = entityElements[i];
                            if (element == null || !parameters[i].ParameterType.IsAssignableFrom(element.GetType()))
                                return false;
                        }

                        return true;
                    });
                    if (method == null)
                    {
                        throw new ArgumentException(
                            $"No compatible method found for collection parameter of type '{parameterType.Name}' with element type");
                    }
                }
                else
                {
                    // Look for method with single parameter of matching type
                    method = methods.FirstOrDefault(m =>
                    {
                        var parameters = m.GetParameters();
                        return parameters.Length == 1 &&
                               parameters[0].ParameterType.IsAssignableFrom(parameterType);
                    });

                    if (method == null)
                    {
                        throw new ArgumentException(
                            $"No compatible method found for parameter type '{parameterType.Name}'");
                    }
                }
            }

            if (method == null)
            {
                var entityTypeName = details.entity?.GetType().Name ?? "no parameters";
                throw new Exception(
                    $"Method [{methodName}] with [{entityTypeName}] for [{systemType.Name}] not supported.");
            }

            return method;
        }

        public async Task<object> InvokeCustomerSystemMethod(RequestDetails details, CustomerSystem system, MethodInfo method)
        {
            try
            {
                var tenantLogger = new TenantLogger<RequestHandler>(_logger, details.tenantId);
                object? response;
                if (details.entity == null)
                {
                    response = method.Invoke(system, new object[] { });
                }
                else
                {
                    tenantLogger.LogInformation($"Request Body: {JsonSerializer.Serialize(details.entity)}");
                    response = method.Invoke(system, new object[] { details.entity });
                }

                // Handle async methods that return Task<T>
                if (response is Task task)
                {
                    await task.ConfigureAwait(false);

                    // If it's a Task<T>, get the result
                    if (task.GetType().IsGenericType)
                    {
                        // Get the Result property using reflection
                        PropertyInfo? resultProperty = task.GetType().GetProperty("Result");
                        response = resultProperty?.GetValue(task);
                    }
                    else
                    {
                        // If it's just a Task (no return value), return null
                        response = null;
                    }
                }

                if (response == null)
                {
                    throw new Exception("Server Error");
                }

                return response;
            }
            catch (Exception)
            {
                throw;
            }
        }

        public Guid? GetSystemId(HttpRequest httpRequest)
        {
            string? id = httpRequest.Headers["x-system-id"];
            if (string.IsNullOrEmpty(id))
            {
                return null;
            }
            return new Guid(id);
        }

        private ObjectResult HandleApiError(Exception ex, string source, HttpStatusCode statusCode, object data)
        {
            var errorResponse = new ApiResponse<object>
            {
                Data = data,
                Error = new ErrorDetails
                {
                    UserFriendlyMessage = GetUserFriendlyMessage(ex),
                    Message = ex.Message,
                    InnerMessage = GetDetailedErrorMessage(ex),
                    Code = statusCode.ToString(),
                    Source = ex.StackTrace ?? source
                }
            };

            _logger.LogError(ex, "API Error: {Error}", ex.Message);

            return new ObjectResult(errorResponse)
            {
                StatusCode = (int)statusCode
            };
        }

        private string GetDetailedErrorMessage(Exception ex)
        {
            return ex.InnerException != null
                ? $"{ex.Message} | Inner Exception: {ex.InnerException.Message}"
                : ex.Message;
        }

        private string GetUserFriendlyMessage(Exception ex)
        {
            // Implement logic to return a user-friendly message based on the exception type
            return ex switch
            {
                HttpRequestException _ => "Unable to communicate with external system. Please try again later.",
                TimeoutException _ => "The operation timed out. Please try again.",
                _ => "An unexpected error occurred. Our team has been notified."
            };
        }

        private CustomerSystemType GetSystemType(HttpRequest httpRequest)
        {
            if (string.IsNullOrEmpty(httpRequest.Path))
            {
                throw new Exception($"Unable to determine system type {httpRequest.Path}");
            }

            // Decode the path
            string path = System.Web.HttpUtility.UrlDecode(httpRequest.Path);
            _logger.LogInformation("Request made to {URL}", path);

            // Get System type
            string systemTypeStr = System.Text.RegularExpressions.Regex.Match(path, "(?<=^/api/)[^/]+(?=/)").Value;

            CustomerSystemType systemType;
            if (!Enum.TryParse<CustomerSystemType>(systemTypeStr, out systemType))
            {
                throw new Exception($"Unable to determine system type {systemTypeStr}");
            }

            return systemType;
        }

        private string GetShortMethodName(HttpRequest httpRequest)
        {
            if (string.IsNullOrEmpty(httpRequest.Path))
                return "";

            // Decode the path
            string path = System.Web.HttpUtility.UrlDecode(httpRequest.Path);

            // Remove prefix
            path = System.Text.RegularExpressions.Regex.Replace(path, "^/api/", "");

            // Replace / with _
            path = path.Replace("/", "_");

            // Capitalize the first letter of each word
            string[] words = path.Split('_');
            for (int i = 0; i < words.Length; i++)
            {
                if (!string.IsNullOrEmpty(words[i]))
                {
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
                }
            }

            // Join the words back together with underscores
            string methodName = $"{string.Join("_", words)}";
            return methodName;
        }

        private string GetMethodName(HttpRequest httpRequest, string version, object? entity = null)
        {
            if (string.IsNullOrEmpty(httpRequest.Path))
                return "";

            // Decode the path
            string path = System.Web.HttpUtility.UrlDecode(httpRequest.Path);

            // Remove prefix
            path = System.Text.RegularExpressions.Regex.Replace(path, "^/api/", "").TrimEnd('/');

            // If entity is provided and is a string, remove it from anywhere in the path
            if (entity != null && entity is string entityStr)
            {
                string[] pathSegments = path.Split('/');
                string encodedEntity = System.Web.HttpUtility.UrlEncode(entityStr);
                // Create new path excluding the entity ID segment
                var filteredSegments = pathSegments
                    .Where(segment =>
                        segment != entityStr &&
                        segment != encodedEntity &&
                        // Additional check for numeric IDs to avoid removing legitimate numbers that aren't the entity
                        !(decimal.TryParse(segment, out _) &&
                          (decimal.TryParse(entityStr, out var entityNum) &&
                           decimal.Parse(segment) == entityNum)));
                path = string.Join("/", filteredSegments);
            }

            // Remove route values - any likely parameter values from the URL path
            if (httpRequest.RouteValues != null && httpRequest.RouteValues.Count > 0)
            {
                string[] pathSegments = path.Split('/');
                List<string> filteredSegments = new List<string>();

                foreach (string segment in pathSegments)
                {
                    bool isRouteValue = false;

                    // Check if the segment is a route value
                    foreach (var routeValue in httpRequest.RouteValues)
                    {
                        if (routeValue.Value != null &&
                            (segment.Equals(routeValue.Value.ToString(), StringComparison.OrdinalIgnoreCase) ||
                             segment.Equals(System.Web.HttpUtility.UrlEncode(routeValue.Value.ToString()), StringComparison.OrdinalIgnoreCase)))
                        {
                            isRouteValue = true;
                            break;
                        }
                    }

                    // If it's not a route value, keep it
                    if (!isRouteValue)
                    {
                        filteredSegments.Add(segment);
                    }
                }

                path = string.Join("/", filteredSegments);
            }

            // Replace remaining slashes with underscores
            path = path.Replace("/", "_").Replace("-", "_");

            // Combine method and path
            path = httpRequest.Method.ToLower() + "_" + path;

            // Capitalize the first letter of each word
            string[] words = path.Split('_');
            for (int i = 0; i < words.Length; i++)
            {
                if (!string.IsNullOrEmpty(words[i]))
                {
                    words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
                }
            }

            // Join the words back together with underscores and append version
            string methodName = $"{string.Join("_", words)}_{version}";

            return methodName;
        }

        public List<ParameterFilter> GetParameters(HttpRequest httpRequest)
        {
            var parameters = new List<ParameterFilter>();
            try
            {
                // Get query parameters
                foreach (var query in httpRequest.Query)
                {
                    parameters.Add(new ParameterFilter
                    {
                        PropertyName = query.Key,
                        Value = query.Value.ToString()
                    });
                }

                // Get route values
                if (httpRequest.RouteValues != null)
                {
                    foreach (var route in httpRequest.RouteValues)
                    {
                        parameters.Add(new ParameterFilter
                        {
                            PropertyName = route.Key,
                            Value = route.Value?.ToString()
                        });
                    }
                }

                return parameters;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error parsing parameters");
                return parameters;
            }
        }
        #endregion
    }
}
