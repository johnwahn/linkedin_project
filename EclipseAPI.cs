using Common.DTOs.ERP;
using Common.DTOs.ERP.RMA;
using Common.DTOs.ERP.RMA.RMA_Requests;
using Common.Models.Configs.CustomerSystems;
using Common.Utilities;
using Eclipse.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Globalization;
using System.Text;
using static Eclipse.Models.Invoice.Details;

namespace Eclipse
{
    public class EclipseAPI : IDisposable
    {
        private readonly ILogger<EclipseAPI> _logger;
        private readonly HttpClient _httpClient;
        private readonly Uri _host;
        private readonly string _eclipseId;
        private bool _disposed;

        public EclipseAPI(
            string tenantId,
            Eclipse_Config eclipseConfig, 
            IHttpClientFactory httpClientFactory)
                : this(tenantId, eclipseConfig, httpClientFactory, LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<EclipseAPI>())
        {
        }
        public EclipseAPI(
            string tenantId,
            Eclipse_Config eclipseConfig,
            IHttpClientFactory httpClientFactory,
            ILogger<EclipseAPI> logger)
        {
            _logger = new TenantLogger<EclipseAPI>(logger, tenantId) ?? throw new ArgumentNullException(nameof(logger));

            if (eclipseConfig == null) throw new ArgumentNullException(nameof(eclipseConfig));
            if (httpClientFactory == null) throw new ArgumentNullException(nameof(httpClientFactory));

            _logger.LogInformation("Initializing EclipseAPI");

            try
            {
                _eclipseId = eclipseConfig.EclipseId;
                _host = new Uri($"https://{eclipseConfig.HostAddress}/");
                //CheckRequiredFields();

                _httpClient = httpClientFactory.CreateClient("Eclipse");
                _httpClient.BaseAddress = _host;
                _httpClient.DefaultRequestHeaders.Add("ECLIPSEID", _eclipseId);

                _logger.LogInformation("Successfully initialized instance of EclipseAPI for {environment}", _eclipseId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing EclipseAPI. Environment: {environment}", _eclipseId);
                throw;
            }
        }

        #region API calls
        #region Code Endpoints
        private async Task<Code.Response> GetAllAdjustmentReasonsAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/code/adjustment-reasons");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Code.Response>(
                    response,
                    "GetAllAdjustmentReasons",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllAdjustmentReasonsAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Code.Response> GetAllReasonCodesAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/code/rma-reasons");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Code.Response>(
                    response,
                    "GetAllReasonCodes",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllReasonCodesAPI Failure: {Exception}", ex);
                throw;
            }
        }



        #endregion

        #region Customer Endpoints
        private async Task<Customer.Response_List?> GetAllCustomersAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/customers");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Customer.Response_List?>(
                    response,
                    "GetAllCustomersAPI",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllCustomersAPI Failure: {Exception}", ex);
                throw;
            }
        }
        private async Task<Customer.Response_Single?> GetCustomerWithIdAPI(string customerNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/customers/{customerNumber}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Customer.Response_Single?>(
                    response,
                    "GetCustomerWithIdAPI",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetCustomerWithIdAPI Failure: {Exception}", ex);
                throw;
            }
        }
        private async Task<Contact.Response_List?> GetAllCustomerContactsAPI(string customerNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/customers/{customerNumber}/contacts");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Contact.Response_List?>(
                    response,
                    "GetAllCustomerContactsAPI",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllCustomerContactsAPI Failure: {Exception}", ex);
                throw;
            }
        }
        private async Task<Contact.Response_Single?> GetCustomerContactWithIdAPI(string customerNumber, string contactId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/customers/{customerNumber}/contacts/{contactId}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Contact.Response_Single?>(
                    response,
                    "GetCustomerContactWithIdAPI",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetCustomerContactWithIdAPI Failure: {Exception}", ex);
                throw;
            }
        }

        #endregion

        #region Vendor Endpoints
        private async Task<Vendor.Response_List?> GetAllVendorsAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/vendor");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Vendor.Response_List?>(
                      response,
                      "GetAllVendorsAPI",
                      _logger
                      );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllVendorsAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Vendor.Response_Single?> GetVendorWithIdAPI(string vendorNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/vendor/{vendorNumber}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Vendor.Response_Single?>(
                      response,
                      "GetVendorWithIdAPI",
                      _logger
                      );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetVendorWithIdAPI Failure: {Exception}", ex);
                throw;
            }
        }
        private async Task<Contact.Response_List?> GetAllVendorContactsAPI(string vendorNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/vendor/{vendorNumber}/contacts");

                string content = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"GetAllVendorContactsAPI Response: {content}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = JsonConvert.DeserializeObject<Contact.Response_List>(content);
                    if (jsonContent == null)
                    {
                        throw new JsonSerializationException($"Failed to deserialize response from content: {content}");
                    }
                    return jsonContent;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllVendorContactsAPI Failure: {Exception}", ex);
                throw;
            }
        }
        private async Task<Contact.Response_Single?> GetVendorContactWithIdAPI(string vendorNumber, string contactId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/vendor/{vendorNumber}/contact/{contactId}");

                string content = await response.Content.ReadAsStringAsync();
                _logger.LogInformation($"GetVendorContactWithIdAPI Response: {content}");

                if (response.IsSuccessStatusCode)
                {
                    var jsonContent = JsonConvert.DeserializeObject<Contact.Response_Single>(content);
                    if (jsonContent == null)
                    {
                        throw new JsonSerializationException($"Failed to deserialize response from content: {content}");
                    }
                    return jsonContent;
                }
                return null;
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetVendorContactWithIdAPI Failure: {Exception}", ex);
                throw;
            }
        }
        #endregion

        #region Sales Rep Endpoints
        private async Task<Salesrep.Response_List> GetAllSalesRepAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/salesrep");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Salesrep.Response_List>(
                    response,
                    "GetAllSalesRep",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllSalesRepAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Salesrep.Response_Single> GetSalesRepByIdAPI(string salesRepId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/salesrep/{salesRepId}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Salesrep.Response_Single> (
                    response,
                    "GetAllSalesRepById",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetSalesRepByIdAPI Failure: {Exception}", ex);
                throw;
            }
        }
        #endregion

        #region Invoice Endpoints

        private async Task<Invoice.Response_List> GetAllInvoicesAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/invoice");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Invoice.Response_List>(
                    response,
                    "GetInvoices",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetInvoicesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Invoice.Response_List> GetInvoicesAPI(List<ParameterFilter> parameters)
        {
            try
            {
                string startInvoiceDate = DateTime.UtcNow.AddMonths(-12).ToString("MM/dd/yyyy");
                string endInvoiceDate = DateTime.UtcNow.ToString("MM/dd/yyyy");
                var customerNumber = "";
                var productCode = "";
                var customerPO = "";
                string orderNumber = "", orderSuffix = "0";
                var invoiceNumber = "";


                var customerPOParam = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("customerPO", StringComparison.OrdinalIgnoreCase));

                if (customerPOParam != null && !string.IsNullOrWhiteSpace(customerPOParam.Value))
                {
                    customerPO = customerPOParam.Value;
                }

                // Check for customer number parameter
                var customerParam = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("customerNum", StringComparison.OrdinalIgnoreCase));

                if (customerParam != null && !string.IsNullOrWhiteSpace(customerParam.Value))
                {
                    customerNumber = customerParam.Value;
                }

                // Check for start date parameter
                var startDateParam = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("startDate", StringComparison.OrdinalIgnoreCase));

                if (startDateParam != null && DateTime.TryParse(startDateParam.Value,
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None,
                                            out DateTime parsedStartDate))
                {
                    startInvoiceDate = parsedStartDate.ToString("MM/dd/yyyy");
                }

                // Check for product code parameter
                var productCodeParam = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("productCode", StringComparison.OrdinalIgnoreCase));

                if (productCodeParam != null && !string.IsNullOrWhiteSpace(productCodeParam.Value))
                {
                    productCode = productCodeParam.Value;
                }

                // Check for invoice number parameter
                var invoiceNumberParam = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("invoiceNumber", StringComparison.OrdinalIgnoreCase));

                if (invoiceNumberParam != null && !string.IsNullOrWhiteSpace(invoiceNumberParam.Value))
                {
                    invoiceNumber = invoiceNumberParam.Value;
                }

                // Check for end date parameter
                var endDateParam = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("endDate", StringComparison.OrdinalIgnoreCase));

                if (endDateParam != null && DateTime.TryParse(endDateParam.Value,
                                            CultureInfo.InvariantCulture,
                                            DateTimeStyles.None,
                                            out DateTime parsedEndDate))
                {
                    endInvoiceDate = parsedEndDate.ToString("MM/dd/yyyy");
                    
                }

                // Check for order number parameter
                var orderNumParam = parameters?.FirstOrDefault(p =>
                    p.PropertyName.Equals("orderNumber", StringComparison.OrdinalIgnoreCase));

                if (orderNumParam != null && !string.IsNullOrWhiteSpace(orderNumParam.Value))
                {
                    orderNumber = orderNumParam.Value;
                }

                // Build query string with parameters
                var queryParams = new List<string>();

                if (!string.IsNullOrEmpty(startInvoiceDate))
                    queryParams.Add($"startDate={startInvoiceDate}");

                if (!string.IsNullOrEmpty(endInvoiceDate))
                    queryParams.Add($"endDate={endInvoiceDate}");

                if (!string.IsNullOrEmpty(customerNumber))
                    queryParams.Add($"customerNum={customerNumber}");

                if (!string.IsNullOrEmpty(productCode))
                    queryParams.Add($"productCode={productCode}");
                
                if (!string.IsNullOrEmpty(invoiceNumber))
                    queryParams.Add($"invoiceNumber={invoiceNumber}");

                if (!string.IsNullOrEmpty(customerPO))
                    queryParams.Add($"customerPO={customerPO}");

                if (!string.IsNullOrEmpty(orderNumber))
                {
                    queryParams.Add($"orderNumber={orderNumber}");
                }

                var queryString = queryParams.Any() ? $"?{string.Join("&", queryParams)}" : "";

                var response = await _httpClient.GetAsync($"v1/continuum/erp/invoice{queryString}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Invoice.Response_List>(
                    response,
                    "GetInvoicesAPI",
                    _logger
                );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetInvoicesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Invoice.Response_Single> GetInvoiceByInvoiceNumberAPI(string invoiceNumber)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/invoice/{invoiceNumber}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Invoice.Response_Single>(
                    response,
                    "GetInvoiceByInvoiceNumberAPI",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetInvoiceWithIdAPI Failure: {Exception}", ex);
                throw;
            }
        }

        #endregion

        #region Location Endpoints
        private async Task<Location.Response_List> GetAllLocationsAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/location");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Location.Response_List>(
                    response,
                    "GetAllLocations",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllLocationsAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Location.Response_Single> GetLocationByIdAPI(string locationId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/location/{locationId}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Location.Response_Single>(
                    response,
                    "GetLocationById",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetLocationByIdAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Bin.Response_List> GetAllBinsByLocationIdAPI(string locationId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/location/{locationId}/bins");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Bin.Response_List>(
                    response,
                    "GetLocationById",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllBinsAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Bin.Response_Single> GetBinByLocationAndBinIdAPI(string locationId, string binId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/location/{locationId}/bins/{binId}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Bin.Response_Single>(
                    response,
                    "GetLocationById",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetBinsById Failure: {Exception}", ex);
                throw;
            }
        }

        #endregion

        #region Part Endpoints
        private async Task<Part.Response_List> GetAllPartsAPI()
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/part");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Part.Response_List>(
                    response,
                    "GetAllParts",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllPartsAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Part.Response_Single> GetPartByIdAPI(string partId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/part/{partId}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Part.Response_Single>(
                    response,
                    "GetPartById",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetPartByIdAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<Location.Response_List> GetAllLocationsByPartIdAPI(string partId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/part/{partId}/stockable_locations");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<Location.Response_List>(
                    response,
                    "GetAllLocationsByPartId",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetAllLocationsByPartIdAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<PartAvailability.Response_List> GetPartAvailabilityAPI(string partId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/part/{partId}/availability");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<PartAvailability.Response_List>(
                    response,
                    "GetPartAvailability",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetPartAvailabilityAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<PartPrice.Response_Single> GetCustomerPartPriceAPI(string partId, string customerId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/part/{partId}/customer/{customerId}/price");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<PartPrice.Response_Single>(
                    response,
                    "GetCustomerPartPrice",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetCustomerPartPriceAPI Failure: {Exception}", ex);
                throw;
            }
        }

        #endregion

        #region RMA Endpoints
        private async Task<RMA.Response_Single> GetRmaByRmaNumberAPI(string rmaNo)
        {
            try
            {
                var response = await _httpClient.GetAsync($"v1/continuum/erp/rma/{rmaNo}");

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "GetRmaByRmaNumber",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "GetRmaByRmaNumberAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> CreateRmaAPI(erp_rma_dto request)
        {
            try
            {
                var convertedRequest = new
                {
                    rmaNumber = request.RMANumber ?? "",
                    acknowledged = request.Acknowledged ?? false,
                    customerId = request.CustomerId ?? "",
                    returnReason = request.ReturnReason ?? "",
                    refundAmount = request.RefundAmount ?? 0,
                    createdDate = request.CreatedDate?.ToString("d") ?? "",
                    returnItems = request.ReturnItems?.Select(item => new
                    {
                        lineNo = item.LineNo,
                        itemId = item.PartNo?? "",
                        invoiceNumber = item.InvoiceNumber ?? "",
                        poNumber = item.PONumber ?? "",
                        quantity = item.Quantity,
                        unitPrice = item.UnitPrice,
                        restockingFee = item.RestockingFee ?? 0,
                        unitOfMeasure = item.UnitOfMeasure ?? "",
                        returnReason = item.ReturnReason ?? "",
                        sourceLocationId = item.SourceLocationId, // Will be null if it's null
                        serialNumbers = item.SerialNumbers // Will be null if it's null
                    }).ToList(),
                    salesLocationId = request.SalesLocationId,
                    returnAddress = new
                    {
                        addressLine1 = request.ReturnAddress?.AddressLine1 ?? "",
                        addressLine2 = request.ReturnAddress?.AddressLine2 ?? "",
                        city = request.ReturnAddress?.City ?? "",
                        state = request.ReturnAddress?.State ?? "",
                        postalCode = request.ReturnAddress?.Zip ?? "",
                        country = request.ReturnAddress?.Country ?? ""
                    },
                    trackingNumber = request.TrackingNumber ?? "",
                    salesRep = request.SalesRep ?? "",
                    tax = request.Tax // Will be null if it's null
                };


                var jsonContent = JsonConvert.SerializeObject(convertedRequest);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync($"v1/continuum/erp/rma?LogID=RMACREATE&KeepLog=Y&LogLevel=3", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "CreateRma",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "CreateRmaAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> AcknowledgeRmaAPI(erp_rma_acknowledge_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/acknowledge", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "AcknowledgeRma",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "AcknowledgeRmaAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaAddLinesAPI(erp_rma_add_lines_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/add_lines", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaAddLines",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaAddLinesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> CancelRmaAPI(erp_rma_cancel_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/cancel", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "CancelRma",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "CancelRmaAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaCancelLinesAPI(erp_rma_cancel_lines_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/cancel_lines", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaCancelLines",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaCancelLinesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaCreditLinesAPI(erp_rma_credit_lines_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/credit_lines", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaCreditLines",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaCreditLinesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateHeaderNotesAPI(erp_rma_header_notes_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/header_notes", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateHeaderNotes",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateHeaderNotesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaLinkInvoiceAPI(erp_rma_link_invoice_lines_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/invoice_link", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaLinkInvoice",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaLinkInvoiceAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateLineNotesAPI(erp_rma_line_notes_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/line_notes", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateLineNotes",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateLineNotesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdatePriceAPI(erp_rma_price_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/price", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdatePrice",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdatePriceAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateDescriptionAPI(erp_rma_problem_description_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/problem_description", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateDescription",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateDescriptionAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateQuantityAPI(erp_rma_quantity_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/quantity", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateQuantity",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateQuantityAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateReasonCodeAPI(erp_rma_reason_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/reason", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateReasonCode",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateReasonCodeAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaRecieveLinesAPI(erp_rma_receive_lines_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/receive", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaRecieveLines",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaRecieveLinesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateRestockingFeeAPI(erp_rma_restocking_fee_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/restocking_fee", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateRestockingFee",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateRestockingFeeAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateReturnLocationForItemsAPI(erp_rma_return_location_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/return_location", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateReturnLocationForItems",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateReturnLocationForItemsAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateReturnTypesAPI(erp_rma_return_type_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/return_type", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateReturnTypes",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateReturnTypesAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateSalesRepAPI(erp_rma_salesrep_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/salesrep", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateSalesRep",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateSalesRepAPI Failure: {Exception}", ex);
                throw;
            }
        }

        private async Task<RMA.Response_Single> RmaUpdateSerialNumbersAPI(erp_rma_serial_number_dto request)
        {
            try
            {
                var jsonContent = JsonConvert.SerializeObject(request);
                var stringContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync($"v1/continuum/erp/rma/serial_number", stringContent);

                return await JsonStreamDeserializer.DeserializeStreamedResponse<RMA.Response_Single>(
                    response,
                    "RmaUpdateSerialNumbers",
                    _logger
                    );
            }
            catch (Exception ex)
            {
                _logger.LogCritical(ex, "RmaUpdateSerialNumbersAPI Failure: {Exception}", ex);
                throw;
            }
        }

        #endregion
        #endregion

        #region Formatted Response methods
        #region Code
        public async Task<List<erp_code_dto>> GetAllAdjustmentReasons()
        {
            var response = await GetAllAdjustmentReasonsAPI();
            if (response?.details?.Count < 1 || response?.details == null)
            {
                return new List<erp_code_dto>();
            }
            // Directly map from the details list
            var adjustmentReasons = response.details
                .Select(detail => new erp_code_dto
                {
                    Code = detail.code,
                    CodeType = detail.codeType
                })
                .ToList();

            return adjustmentReasons;
        }

        public async Task<List<erp_code_dto>> GetAllReasonCodes()
        {
            var response = await GetAllReasonCodesAPI();
            if (response?.details?.Count < 1 || response?.details == null)
            {
                return new List<erp_code_dto>();
            }
            // Directly map from the details list
            var reasonCodes = response.details
                .Select(detail => new erp_code_dto
                {
                    Code = detail.code,
                    CodeType = detail.code
                })
                .ToList();

            return reasonCodes;
        }

        #endregion

        #region Customer
        public async Task<List<erp_company_dto>> GetAllCustomers()
        {
            var customers = await GetAllCustomersAPI();
            if (customers?.details?.Count < 1 || customers?.details == null)
            {
                return new List<erp_company_dto>();
            }

            var erpCompanies = customers.details
                .Select(detail => new erp_company_dto
                {
                    CompanyId = detail.companyId,
                    CompanyName = detail.companyName
                })
                .ToList();

            return erpCompanies;
        }
        public async Task<erp_company_dto?> GetCustomerWithId(string customerNumber)
        {
            var customer = await GetCustomerWithIdAPI(customerNumber);
            if (customer?.details == null)
            {
                return new erp_company_dto();
            }

            var erpCompany = new erp_company_dto
            {
                CompanyId = customer.details.companyId,
                CompanyName = customer.details.companyName
            };

            return erpCompany;
        }

        public async Task<List<erp_contact_dto>> GetAllCustomerContacts(string customerNumber)
        {
            var customerContacts = await GetAllCustomerContactsAPI(customerNumber);
            if (customerContacts?.details?.Count < 1 || customerContacts?.details == null)
            {
                return new List<erp_contact_dto>();
            }

            var contacts = customerContacts.details.Select(detail => new erp_contact_dto
            {
                ContactId = detail.contactId,
                CompanyId = detail.companyId,
                AddressLine1 = detail.addressLine1,
                AddressLine2 = detail.addressLine2,
                City = detail.city,
                FirstName = detail.firstName,
                EmailAddress = detail.firstEmail,
                MiddleName = detail.middleName,
                LastName = detail.lastName,
                PhoneNumber = detail.firstPhone ?? detail.secondPhone,
                State = detail.state,
                Zip = detail.zip
            }).ToList();

            return contacts;
        }

        public async Task<erp_contact_dto?> GetCompanyContactWithId(string customerNumber, string contactId)
        {
            var contact = await GetCustomerContactWithIdAPI(customerNumber, contactId);
            if (contact?.details == null)
            {
                return new erp_contact_dto();
            }

            var erpContact = new erp_contact_dto
            {
                ContactId = contact.details.contactId,
                CompanyId = contact.details.companyId,
                AddressLine1 = contact.details.addressLine1,
                AddressLine2 = contact.details.addressLine2,
                City = contact.details.city,
                FirstName = contact.details.firstName,
                EmailAddress = contact.details.firstEmail,
                MiddleName = contact.details.middleName,
                LastName = contact.details.lastName,
                PhoneNumber = contact.details.firstPhone ?? contact.details.secondPhone,
                State = contact.details.state,
                Zip = contact.details.zip
            };
            return erpContact;
        }
        #endregion

        #region Vendor
        public async Task<List<erp_company_dto>> GetAllVendors()
        {
            var vendors = await GetAllVendorsAPI();
            if (vendors?.details?.Count < 1 || vendors?.details == null)
            {
                return new List<erp_company_dto>();
            }

            var companies = vendors.details.Select(c => new erp_company_dto
            {
                CompanyId = c.companyId,
                CompanyName = c.companyName
            }).ToList();

            return companies;
        }
        public async Task<erp_company_dto?> GetVendorWithId(string vendorNumber)
        {
            var vendor = await GetVendorWithIdAPI(vendorNumber);
            if (vendor?.details == null)
            {
                return new erp_company_dto();
            }

            var erpCompany = new erp_company_dto
            {
                CompanyId = vendor.details.companyId,
                CompanyName = vendor.details.companyName
            };

            return erpCompany;
        }

        public async Task<List<erp_contact_dto>> GetAllVendorContacts(string vendorNumber)
        {
            var vendorContacts = await GetAllVendorContactsAPI(vendorNumber);
            if (vendorContacts?.details?.Count < 1 || vendorContacts?.details == null)
            {
                return new List<erp_contact_dto>();
            }

            var contacts = vendorContacts.details.Select(contact => new erp_contact_dto
            {
                ContactId = contact.contactId,
                CompanyId = contact.companyId,
                AddressLine1 = contact.addressLine1,
                AddressLine2 = contact.addressLine2,
                City = contact.city,
                FirstName = contact.firstName,
                EmailAddress = contact.firstEmail,
                MiddleName = contact.middleName,
                LastName = contact.lastName,
                PhoneNumber = contact.firstPhone ?? contact.secondPhone,
                State = contact.state,
                Zip = contact.zip
            }).ToList();

            return contacts;
        }

        public async Task<erp_contact_dto?> GetVendorContactWithId(string customerNumber, string contactId)
        {
            var contact = await GetCustomerContactWithIdAPI(customerNumber, contactId);
            if (contact?.details == null)
            {
                return new erp_contact_dto();
            }

            var erpContact = new erp_contact_dto
            {
                ContactId = contact.details.contactId ?? string.Empty,
                CompanyId = contact.details.companyId ?? string.Empty,
                AddressLine1 = contact.details.addressLine1 ?? string.Empty,
                AddressLine2 = contact.details.addressLine2 ?? string.Empty,
                City = contact.details.city ?? string.Empty,
                FirstName = contact.details.firstName ?? string.Empty,
                EmailAddress = contact.details.firstEmail ?? string.Empty,
                MiddleName = contact.details.middleName ?? string.Empty,
                LastName = contact.details.lastName ?? string.Empty,
                PhoneNumber = contact.details.firstPhone ?? contact.details.secondPhone ?? string.Empty,
                State = contact.details.state ?? string.Empty,
                Zip = contact.details.zip ?? string.Empty,
                Country = string.Empty
            };
            return erpContact;
        }
        #endregion

        #region Salesrep
        public async Task<List<erp_salesrep_dto>> GetAllSalesRep()
        {
            var salesrepResponse = await GetAllSalesRepAPI();
            if (salesrepResponse?.details?.Count < 1 || salesrepResponse?.details == null)
            {
                return new List<erp_salesrep_dto>();
            }

            // Directly map from the details list
            var erpSalesRep = salesrepResponse.details
                .Select(detail => new erp_salesrep_dto
                {
                    salesRepId = detail.salesRepId,
                    salesRepName = detail.salesRepName
                })
                .ToList();

            return erpSalesRep;
        }

        public async Task<erp_salesrep_dto> GetSalesRepById(string salesRepId)
        {
            var salesrepResponse = await GetSalesRepByIdAPI(salesRepId);
            if (salesrepResponse?.details == null)
            {
                return new erp_salesrep_dto();
            }

            var salesRep = new erp_salesrep_dto
            {
                salesRepId = salesrepResponse.details.salesRepId,
                salesRepName = salesrepResponse.details.salesRepName,
            };

            return salesRep;
        }

        #endregion

        #region Invoice

        public async Task<List<erp_invoice_dto>> GetAllInvoices()
        {
            var invoices = await GetAllInvoicesAPI();
            if (invoices?.details?.Count < 1 || invoices?.details == null)
            {
                return new List<erp_invoice_dto>();
            }

            var erpInvoices = invoices.details
                .Select(detail => new erp_invoice_dto
                {
                    InvoiceNumber = detail.InvoiceNumber ?? string.Empty,
                    SalesLocationId = detail.SalesLocationId ?? string.Empty,
                    Customer = new erp_company_dto
                    {
                        CompanyId = detail.Customer?.CompanyId?.ToString() ?? string.Empty,
                        CompanyName = detail.Customer?.CompanyName ?? string.Empty
                    },
                    ShipTo = new erp_location_dto
                    {
                        LocationId = detail.ShipTo?.LocationId?.ToString() ?? string.Empty,
                        AddressLine1 = detail.ShipTo?.AddressLine1 ?? string.Empty,
                        AddressLine2 = detail.ShipTo?.AddressLine2 ?? string.Empty,
                        City = detail.ShipTo?.City ?? string.Empty,
                        State = detail.ShipTo?.State ?? string.Empty,
                        Country = detail.ShipTo?.Country ?? string.Empty,
                        Zip = detail.ShipTo?.Zip?.ToString() ?? string.Empty,
                        ContactName = detail.ShipTo?.ContactName ?? string.Empty,
                        LocationName = detail.ShipTo?.LocationName ?? string.Empty
                    },
                    BillTo = new erp_location_dto
                    {
                        LocationId = detail.BillTo?.LocationId?.ToString() ?? string.Empty,
                        AddressLine1 = detail.BillTo?.AddressLine1 ?? string.Empty,
                        AddressLine2 = detail.BillTo?.AddressLine2 ?? string.Empty,
                        City = detail.BillTo?.City ?? string.Empty,
                        State = detail.BillTo?.State ?? string.Empty,
                        Country = detail.BillTo?.Country ?? string.Empty,
                        Zip = detail.BillTo?.Zip?.ToString() ?? string.Empty,
                        ContactName = detail.BillTo?.ContactName ?? string.Empty,
                        LocationName = detail.BillTo?.LocationName ?? string.Empty
                    },
                    InvoiceDate = DateTime.TryParse(detail.InvoiceDate, out DateTime invoiceDate) ? invoiceDate.ToUniversalTime() : null,
                    Currency = detail.Currency ?? string.Empty,
                    LineItems = MapLineItems(detail, detail.Items),
                    CarrierName = detail.CarrierName ?? string.Empty,
                    Notes = detail.Notes ?? string.Empty,
                    SalesRep = detail.SalesRep ?? string.Empty,
                    Taker = detail.Taker ?? string.Empty,
                    ShipInfo = detail.ShipInfo ?? string.Empty,
                    Class3Id = string.Empty, // Not present in source
                    Class4Id = string.Empty, // Not present in source
                    Contact = new erp_contact_dto
                    {
                        PhoneNumber = detail.Phone ?? string.Empty
                    },
                    Tax = new erp_tax_dto
                    {
                        taxData = new Dictionary<string, string>
                        {
                            { "tax", detail?.Tax?.ToString() ?? string.Empty }
                        }
                    }
                }).ToList();

            return erpInvoices;
        }

        public async Task<List<erp_invoice_dto>> GetInvoices(List<ParameterFilter> parameters)
        {
            var invoices = await GetInvoicesAPI(parameters);
            if (invoices?.details?.Count < 1 || invoices?.details == null)
            {
                return new List<erp_invoice_dto>();
            }

            var erpInvoices = invoices.details
                .Select(detail => new erp_invoice_dto
                {
                    InvoiceNumber = detail.InvoiceNumber ?? string.Empty,
                    SalesLocationId = detail.SalesLocationId ?? string.Empty,
                    Customer = new erp_company_dto
                    {
                        CompanyId = detail.Customer?.CompanyId?.ToString() ?? string.Empty,
                        CompanyName = detail.Customer?.CompanyName ?? string.Empty
                    },
                    ShipTo = new erp_location_dto
                    {
                        LocationId = detail.ShipTo?.LocationId?.ToString() ?? string.Empty,
                        AddressLine1 = detail.ShipTo?.AddressLine1 ?? string.Empty,
                        AddressLine2 = detail.ShipTo?.AddressLine2 ?? string.Empty,
                        City = detail.ShipTo?.City ?? string.Empty,
                        State = detail.ShipTo?.State ?? string.Empty,
                        Country = detail.ShipTo?.Country ?? string.Empty,
                        Zip = detail.ShipTo?.Zip?.ToString() ?? string.Empty,
                        ContactName = detail.ShipTo?.ContactName ?? string.Empty,
                        LocationName = detail.ShipTo?.LocationName ?? string.Empty
                    },
                    BillTo = new erp_location_dto
                    {
                        LocationId = detail.BillTo?.LocationId.ToString() ?? string.Empty,
                        AddressLine1 = detail.BillTo?.AddressLine1 ?? string.Empty,
                        AddressLine2 = detail.BillTo?.AddressLine2 ?? string.Empty,
                        City = detail.BillTo?.City ?? string.Empty,
                        State = detail.BillTo?.State ?? string.Empty,
                        Country = detail.BillTo?.Country ?? string.Empty,
                        Zip = detail.BillTo?.Zip?.ToString() ?? string.Empty,
                        ContactName = detail.BillTo?.ContactName ?? string.Empty,
                        LocationName = detail.BillTo?.LocationName ?? string.Empty
                    },
                    InvoiceDate = DateTime.TryParse(detail.InvoiceDate, out DateTime invoiceDate) ? invoiceDate.ToUniversalTime() : null,
                    Currency = detail.Currency ?? string.Empty,
                    LineItems = MapLineItems(detail, detail.Items),
                    CarrierName = detail.CarrierName ?? string.Empty,
                    Notes = detail.Notes ?? string.Empty,
                    SalesRep = detail.SalesRep ?? string.Empty,
                    Taker = detail.Taker ?? string.Empty,
                    ShipInfo = detail.ShipInfo ?? string.Empty,
                    Class3Id = string.Empty, // Not present in source
                    Class4Id = string.Empty, // Not present in source
                    Contact = new erp_contact_dto
                    {
                        PhoneNumber = detail.Phone ?? string.Empty
                    },
                    Tax = new erp_tax_dto
                    {
                        taxData = new Dictionary<string, string>
                        {
                            { "tax", detail?.Tax?.ToString() ?? string.Empty }
                        }
                    }
                }).ToList();

            return erpInvoices;
        }

        public async Task<erp_invoice_dto> GetInvoiceByInvoiceNumber(string invoiceNumber)
        {
            var invoiceResponse = await GetInvoiceByInvoiceNumberAPI(invoiceNumber);
            if (invoiceResponse?.details == null)
            {
                return new erp_invoice_dto();
            }

            var invoiceDetails = invoiceResponse.details;

            var invoice = new erp_invoice_dto
            {
                InvoiceNumber = invoiceResponse.details.InvoiceNumber ?? string.Empty,
                SalesLocationId = invoiceDetails.SalesLocationId ?? string.Empty,
                Customer = new erp_company_dto
                {
                    CompanyId = invoiceDetails.Customer.CompanyId.ToString(),
                    CompanyName = invoiceDetails.Customer?.CompanyName ?? string.Empty
                },
                ShipTo = new erp_location_dto
                {
                    LocationId = invoiceDetails.ShipTo?.LocationId?.ToString() ?? string.Empty,
                    AddressLine1 = invoiceDetails.ShipTo?.AddressLine1 ?? string.Empty,
                    AddressLine2 = invoiceDetails.ShipTo?.AddressLine2 ?? string.Empty,
                    City = invoiceDetails.ShipTo?.City ?? string.Empty,
                    State = invoiceDetails.ShipTo?.State ?? string.Empty,
                    Country = invoiceDetails.ShipTo?.Country ?? string.Empty,
                    Zip = invoiceDetails.ShipTo?.Zip?.ToString() ?? string.Empty,
                    ContactName = invoiceDetails.ShipTo?.ContactName ?? string.Empty,
                    LocationName = invoiceDetails.ShipTo?.LocationName ?? string.Empty
                },
                BillTo = new erp_location_dto
                {
                    LocationId = invoiceDetails.BillTo?.LocationId?.ToString() ?? string.Empty,
                    AddressLine1 = invoiceDetails.BillTo?.AddressLine1 ?? string.Empty,
                    AddressLine2 = invoiceDetails.BillTo?.AddressLine2 ?? string.Empty,
                    City = invoiceDetails.BillTo?.City ?? string.Empty,
                    State = invoiceDetails.BillTo?.State ?? string.Empty,
                    Country = invoiceDetails.BillTo?.Country ?? string.Empty,
                    Zip = invoiceDetails.BillTo?.Zip?.ToString() ?? string.Empty,
                    ContactName = invoiceDetails.BillTo?.ContactName ?? string.Empty,
                    LocationName = invoiceDetails.BillTo?.LocationName ?? string.Empty
                },
                InvoiceDate = DateTime.TryParse(invoiceDetails.InvoiceDate, out DateTime invoiceDate) ? invoiceDate.ToUniversalTime() : null,
                Currency = invoiceDetails.Currency ?? string.Empty,
                LineItems = MapLineItems(invoiceDetails, invoiceDetails.Items),
                CarrierName = invoiceDetails.CarrierName ?? string.Empty,
                Notes = invoiceDetails.Notes ?? string.Empty,
                SalesRep = invoiceDetails.SalesRep ?? string.Empty,
                Taker = invoiceDetails.Taker ?? string.Empty,
                ShipInfo = invoiceDetails.ShipInfo ?? string.Empty,
                Class3Id = string.Empty, // Not present in source
                Class4Id = string.Empty, // Not present in source,
                Contact = new erp_contact_dto
                {
                    PhoneNumber = invoiceDetails.Phone ?? string.Empty
                },
                Tax = new erp_tax_dto
                {
                    taxData = new Dictionary<string, string>
                    {
                        { "tax", invoiceDetails?.Tax?.ToString() ?? string.Empty }
                    }
                }
            };

            return invoice;
        }

        #endregion

        #region Location
        public async Task<List<erp_location_dto>> GetAllLocations()
        {
            var locations = await GetAllLocationsAPI(); //TODO - Last in list is null
            if (locations.details.Count < 1)
            {
                return new List<erp_location_dto>();
            }

            var locationList = locations.details.Select(location => new erp_location_dto
            {
                LocationId = location.locationId,
                AddressLine1 = location.addressLine1,
                AddressLine2 = location.addressLine2,
                City = location.city,
                Country = location.country,
                LocationName = location.locationName,
                State = location.state,
                Phone = location.phone,
                Zip = location.zip
                
            }).ToList();

            return locationList;
        }
        public async Task<erp_location_dto?> GetLocationWithId(string locationId)
        {
            var location = await GetLocationByIdAPI(locationId);
            if (location?.details == null)
            {
                return new erp_location_dto();
            }

            var erpLocation = new erp_location_dto
            {
                LocationId = location.details.locationId,
                AddressLine1 = location.details.addressLine1,
                AddressLine2 = location.details.addressLine2,
                City = location.details.city,
                Country = location.details.country,
                LocationName = location.details.locationName,
                State = location.details.state,
                Phone = location.details.phone,
                Zip = location.details.zip
            };

            return erpLocation;
        }

        public async Task<List<erp_bin_dto>> GetAllBinsWithLocationId(string locationId)
        {
            var locationBins = await GetAllBinsByLocationIdAPI(locationId);
            if (locationBins?.details?.Count < 1 || locationBins?.details == null)
            {
                return new List<erp_bin_dto>();
            }

            var binList = locationBins.details.Select(bin => new erp_bin_dto
            {
                BinId = bin.binId,
                BinName = bin.binName,
                LocationId = bin.locationId,
            }).ToList();

            return binList;
        }

        public async Task<erp_bin_dto?> GetBinByLocationAndBinId(string locationId, string binId)
        {
            var bin = await GetBinByLocationAndBinIdAPI(locationId, binId);
            if (bin?.details == null)
            {
                return new erp_bin_dto();
            }

            var erpBin = new erp_bin_dto
            {
                BinId = bin.details.binId,
                BinName = bin.details.binName,
                LocationId = bin.details.locationId,
            };
            return erpBin;
        }

        #endregion

        #region Part
        public async Task<List<erp_part_dto>> GetAllParts()
        {
            var parts = await GetAllPartsAPI();
            if (parts?.details?.Count < 1 || parts?.details == null)
            {
                return new List<erp_part_dto>();
            }

            var partList = parts.details.Select(part => new erp_part_dto
            {
                PartNo = part.partNo,
                Description = part.description,
                UnitOfMeasure = part.unitOfMeasure.ToList(),
                PackSize = part.packSize.FirstOrDefault().ToString(), // Convert first packSize to string
                IsSellable = part.isSellable,
                IsDiscontinued = part.isDiscontinued,
                IsSerialized = part.isSerialized,
                SerialNumbers = new List<string>(), // Empty list since no serial numbers in response

            }).ToList();

            return partList;
        }
        public async Task<erp_part_dto?> GetPartById(string partId)
        {
            var part = await GetPartByIdAPI(partId);
            if (part?.details == null)
            {
                return new erp_part_dto();
            }

            var erpPart = new erp_part_dto
            {
                PartNo = part.details.partNo,
                Description = part.details.description,
                UnitOfMeasure = part.details.unitOfMeasure.ToList(),
                PackSize = part.details.packSize.FirstOrDefault().ToString(), // Convert first packSize to string
                IsSellable = part.details.isSellable,
                IsDiscontinued = part.details.isDiscontinued,
                IsSerialized = part.details.isSerialized,
                SerialNumbers = new List<string>(), // Empty list since no serial numbers in response
            };

            return erpPart;
        }

        public async Task<List<erp_location_dto>> GetAllLocationsByPartId(string partId)
        {
            var locations = await GetAllLocationsByPartIdAPI(partId);
            if (locations?.details?.Count < 1 || locations?.details == null)
            {
                return new List<erp_location_dto>();
            }

            var locationList = locations.details.Select(location => new erp_location_dto
            {
                LocationId = location.locationId,
                AddressLine1 = location.addressLine1,
                AddressLine2 = location.addressLine2,
                City = location.city,
                Country = location.country,
                LocationName = location.locationName,
                State = location.state,
                Phone = location.phone,
                Zip = location.zip

            }).ToList();

            return locationList;
        }

        public async Task<List<erp_part_availability_dto>> GetPartAvailability(string partId)
        {
            var parts = await GetPartAvailabilityAPI(partId);
            if (parts?.details?.Count < 1 || parts?.details == null)
            {
                return new List<erp_part_availability_dto>();
            }

            var partList = parts.details.Select(part => new erp_part_availability_dto
            {
                Part = part.part,
                Location = new erp_location_dto
                { 
                    LocationId = part.locationId
                },
                Available = part.available
            }).ToList();

            return partList;
        }
        public async Task<erp_customer_part_price_dto?> GetCustomerPartPrice(string partId, string customerId)
        {
            var price = await GetCustomerPartPriceAPI(partId, customerId);
            if (price?.details == null)
            {
                return new erp_customer_part_price_dto();
            }

            var erpPrice = new erp_customer_part_price_dto
            {
                Part = price.details.part,
                LocationId = price.details.locationId,
                Description = price.details.description,
                Customer = price.details.customer,
                SellPrice = price.details.sellPrice,
                SellQty = price.details.sellQty
            };
            return erpPrice;
        }

        #endregion

        #region RMA
        public async Task<erp_rma_dto> GetRmaByRmaNumber(string rmaNo)
        {
            var rma = await GetRmaByRmaNumberAPI(rmaNo);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> CreateRma(erp_rma_dto request)
        {
            var rma = await CreateRmaAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> AcknowledgeRma(erp_rma_acknowledge_dto request)
        {
            var rma = await AcknowledgeRmaAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaAddLines(erp_rma_add_lines_dto request)
        {
            var rma = await RmaAddLinesAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> CancelRma(erp_rma_cancel_dto request)
        {
            var rma = await CancelRmaAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaCancelLines(erp_rma_cancel_lines_dto request)
        {
            var rma = await RmaCancelLinesAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaCreditLines(erp_rma_credit_lines_dto request)
        {
            var rma = await RmaCreditLinesAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateHeaderNotes(erp_rma_header_notes_dto request)
        {
            var rma = await RmaUpdateHeaderNotesAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaLinkInvoice(erp_rma_link_invoice_lines_dto request)
        {
            var rma = await RmaLinkInvoiceAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateLineNotes(erp_rma_line_notes_dto request)
        {
            var rma = await RmaUpdateLineNotesAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdatePrice(erp_rma_price_dto request)
        {
            var rma = await RmaUpdatePriceAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateDescription(erp_rma_problem_description_dto request)
        {
            var rma = await RmaUpdateDescriptionAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateQuantity(erp_rma_quantity_dto request)
        {
            var rma = await RmaUpdateQuantityAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateReasonCode(erp_rma_reason_dto request)
        {
            var rma = await RmaUpdateReasonCodeAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaRecieveLines(erp_rma_receive_lines_dto request)
        {
            var rma = await RmaRecieveLinesAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateRestockingFee(erp_rma_restocking_fee_dto request)
        {
            var rma = await RmaUpdateRestockingFeeAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateReturnLocationForItems(erp_rma_return_location_dto request)
        {
            var rma = await RmaUpdateReturnLocationForItemsAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateReturnTypes(erp_rma_return_type_dto request)
        {
            var rma = await RmaUpdateReturnTypesAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateSalesRep(erp_rma_salesrep_dto request)
        {
            var rma = await RmaUpdateSalesRepAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }

        public async Task<erp_rma_dto> RmaUpdateSerialNumbers(erp_rma_serial_number_dto request)
        {
            var rma = await RmaUpdateSerialNumbersAPI(request);
            if (rma?.details == null)
            {
                return new erp_rma_dto();
            }

            return RMAMapper(rma);
        }
        #endregion
        #endregion

        #region Helper Methods
        private List<erp_invoice_dto.erp_invoice_lineitem_dto> MapLineItems(Invoice.Details header, List<Item> items)
        {
            if (items?.Count < 1 || items == null)
                return new List<erp_invoice_dto.erp_invoice_lineitem_dto>();

            return items.Select(item => new erp_invoice_dto.erp_invoice_lineitem_dto
            {
                LineNo = item.LineNo.ToString(),
                PartNo = item.PartNo ?? string.Empty,
                ShippedQuantity = item.ShippedQuantity,
                Description = item.Description ?? string.Empty,
                UnitPrice = item.UnitPrice,
                UnitOfMeasure = item.UnitOfMeasure?.ToUpper() ?? string.Empty,
                UnitSize = item.UnitSize?.ToString() ?? string.Empty,
                PONumber = header.PurchaseOrder ?? string.Empty,
                RequestedShipDate = DateTime.TryParse(item.RequestedShipDate, out DateTime reqShipDate) ? reqShipDate.ToUniversalTime() : null,
                IsSellable = bool.TryParse(item.IsSellable, out bool isSellable) ? isSellable : true,
                IsSerialized = bool.TryParse(item.IsSerialized, out bool isSerialized) ? isSerialized : false,
                IsOtherCharge = bool.TryParse(item.IsOtherCharge, out bool isOtherCharge) ? isOtherCharge : false,
                InnerItems = new List<erp_invoice_dto.erp_invoice_lineitem_dto>(),
                SerialNumbers = new List<string>(), 
                Vendor = new erp_company_dto() 
            }).ToList();
        }

        private erp_rma_dto RMAMapper(RMA.Response_Single rma)
        {
            if (rma == null)
            {
                return new erp_rma_dto();
            }

            var taxDto = new erp_tax_dto
            {
                taxData = new Dictionary<string, string>
                
                 {{ "Tax", rma?.details?.Tax != null ? Math.Abs(rma.details.Tax).ToString() : "0" }}
            };

            return new erp_rma_dto
            {
                RMANumber = rma.details.RmaNumber,
                Acknowledged = false,
                CreatedDate = DateTime.Parse(rma.details.OrderDate).ToUniversalTime(),
                CustomerId = rma.details.Customer.CompanyId.ToString() ?? string.Empty,
                ReturnReason = string.Empty,
                RefundAmount = Convert.ToDecimal(rma.details.Total),
                SalesLocationId = rma.details.SalesLocationId.ToString() ?? string.Empty,
                TrackingNumber = string.Empty,
                SalesRep = rma.details.SalesRep ?? string.Empty,
                ReturnAddress = new erp_location_dto
                {
                    LocationId = rma.details.ShipTo?.LocationId,
                    LocationName = rma.details.ShipTo?.LocationName,
                    AddressLine1 = rma.details.ShipTo?.AddressLine1,
                    AddressLine2 = rma.details.ShipTo?.AddressLine2,
                    City = rma.details.ShipTo?.City,
                    State = rma.details.ShipTo?.State,
                    Zip = rma.details.ShipTo?.Zip,
                    Country = rma.details.ShipTo?.Country,
                    ContactName = rma.details.ShipTo?.ContactName,                 
                    Phone = string.Empty,
                    Email = string.Empty,
                    ContactPhone = string.Empty,
                    ContactEmail = string.Empty,
                    ContactTitle = string.Empty,
                    ContactDepartment = string.Empty,
                    ContactFax = string.Empty,
                    ContactMobile = string.Empty,
                    ContactNotes = string.Empty,
                    ContactAddressLine1 = string.Empty,
                    ContactAddressLine2 = string.Empty,
                    ContactCity = string.Empty,
                    ContactState = string.Empty,
                    ContactZip = string.Empty,
                    ContactCountry = string.Empty
                },
                ReturnItems = rma.details.Items?.Select(item => new erp_rma_dto.erp_rma_returnitem_dto
                {
                    LineNo = item.LineNo.ToString(),
                    PartNo = item.PartNo,
                    InvoiceNumber = string.Empty,
                    PONumber = rma.details.PurchaseOrder ?? string.Empty,
                    Quantity = item.Quantity,
                    UnitPrice = Convert.ToDecimal(item.UnitPrice),
                    UnitOfMeasure = item.UnitOfMeasure,
                    SourceLocationId = rma.details.SalesLocationId.ToString() ?? string.Empty
                }).ToList() ?? new List<erp_rma_dto.erp_rma_returnitem_dto>(),
                Tax = taxDto
            };
        }


        #endregion

        #region Disposal
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    // Dispose managed resources
                }

                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        #endregion
    }
}
