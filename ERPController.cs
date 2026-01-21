using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using FromBodyAttribute = Microsoft.Azure.Functions.Worker.Http.FromBodyAttribute;
using Integrations.Middleware;
using Integrations.Models.Abstracts;
using Microsoft.Azure.WebJobs.Extensions.OpenApi.Core.Attributes;
using Microsoft.OpenApi.Models;
using System.Net;
using static Common.DTOs.ERP.WarehouseDTOs;
using Common.Models;
using Common.DTOs.Warranty;
using Common.DTOs.ERP.RMA.RMA_Requests;
using Common.DTOs.ERP.Warranty;
using Common.DTOs.ERP.RMA;
using Common.DTOs.ERP;
using TenantConfigurationManagement.Abstracts;

namespace Integrations.Controllers
{
    public class ERPController : FunctionController
    {
        private readonly ILogger<ERPController> _logger;
        private readonly RequestHandler _requestHandler;
        private const string base_route = nameof(CustomerSystemType.erp);

        public ERPController(ILogger<ERPController> logger, RequestHandler requestHandler)
        {
            _logger = logger;
            _requestHandler = requestHandler ?? throw new ArgumentNullException(nameof(requestHandler));
        }

        #region Code Endpoints
        [Function($"{base_route}-GetAdjustmentReasons")]
        [OpenApiOperation(operationId: "GetAdjustmentReasons", tags: new[] { "ERP - Code" },
            Summary = "Get adjustment reason codes",
            Description = "Retrieves a list of valid adjustment reason codes")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_code_dto>), Description = "Successfully retrieved adjustment reason codes")]
        public async Task<IActionResult> GetAdjustmentReasons(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/code/adjustment-reasons")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetRmaReasonCodes")]
        [OpenApiOperation(operationId: "GetRmaReasonCodes", tags: new[] { "ERP - Code" },
            Summary = "Get RMA reason codes",
            Description = "Retrieves a list of valid RMA reason codes")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_code_dto>), Description = "Successfully retrieved RMA reason codes")]
        public async Task<IActionResult> GetRmaReasonCodes(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/code/rma-reasons")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetRmaOtherReasonCodes")]
        [OpenApiOperation(operationId: "GetRmaOtherReasonCodes", tags: new[] { "ERP - Code" },
            Summary = "Get other reason codes",
            Description = "Retrieves a list of other reason codes")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_code_dto>), Description = "Successfully retrieved other reason codes")]
        public async Task<IActionResult> GetRmaOtherReasonCodes(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/code/other")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }
        #endregion

        #region Customer Endpoints
        [Function($"{base_route}-GetCustomers")]
        [OpenApiOperation(operationId: "GetCustomers", tags: new[] { "ERP - Customer" },
            Summary = "Get customers",
            Description = "Retrieves a list of all customers")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<CustomerDTO>), Description = "Successfully retrieved customers")]
        public async Task<IActionResult> GetCustomers(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/customers")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetCustomerById")]
        [OpenApiOperation(operationId: "GetCustomerById", tags: new[] { "ERP - Customer" },
            Summary = "Get customer by ID",
            Description = "Retrieves detailed information for a specific customer")]
        [OpenApiParameter("customerId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "The ID of the customer to retrieve")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CustomerDTO), Description = "Successfully retrieved the customer")]
        public async Task<IActionResult> GetCustomerById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/customer/{{customerId}}")] HttpRequest httpRequest, string customerId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, customerId);
        }

        [Function($"{base_route}-GetContactById")]
        [OpenApiOperation(operationId: "GetContactById", tags: new[] { "ERP - Customer" },
            Summary = "Get customer contacts",
            Description = "Retrieves all contacts associated with a specific customer, optionally filtered by ship-to ID")]
        [OpenApiParameter("customerId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Customer ID")]
        [OpenApiParameter("shipToId", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "The ship to ID of the contact")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<CustomerDTO.Contact>), Description = "Successfully retrieved the contact")]
        public async Task<IActionResult> GetCustomerContactById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/customer/{{customerId}}/contacts")] HttpRequest httpRequest, string customerId)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetCustomerContactDetails")]
        [OpenApiOperation(operationId: "GetCustomerContactDetails", tags: new[] { "ERP - Customer" },
            Summary = "Get customer contact by ID",
            Description = "Retrieves all contacts associated with a specific customer, optionally filtered by ship-to ID")]
        [OpenApiParameter("customerId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Customer ID")]
        [OpenApiParameter("contactId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "The ID of the contact")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CustomerDTO.Contact), Description = "Successfully retrieved the contact")]
        public async Task<IActionResult> GetCustomerContactDetails(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/customer/{{customerId}}/contact/{{contactId}}")] HttpRequest httpRequest,
            string customerId, string contactId)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }


        [Function($"{base_route}-GetContacts")]
        [OpenApiOperation(operationId: "GetContacts", tags: new[] { "ERP - Customer" },
            Summary = "Get filtered list of contacts",
            Description = "Retrieves a list of contacts based on various filter criteria")]
        [OpenApiParameter("customerId", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Customer ID filter")]
        [OpenApiParameter("firstName", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "First name filter")]
        [OpenApiParameter("lastName", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Last name filter")]
        [OpenApiParameter("emailAddress", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Email address filter")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<CustomerDTO.Contact>), Description = "Successfully retrieved contacts")]
        public async Task<IActionResult> GetContacts(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/customers/contacts")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-CreateContact")]
        [OpenApiOperation(operationId: "CreateContact", tags: new[] { "ERP - Customer" },
            Summary = "Create a contact",
            Description = "Creates a contact using the provided infomation")]
        [OpenApiRequestBody("application/json", typeof(erp_contact_dto), Description = "Contact creation details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_contact_dto), Description = "Successfully created a contact")]
        public async Task<IActionResult> CreateContacts(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = $"{base_route}/customer/{{customerId}}/contact")] HttpRequest httpRequest, [FromBody] erp_contact_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }
        #endregion

        #region Corporation Endpoints
        [Function($"{base_route}-GetCorporations")]
        [OpenApiOperation(operationId: "GetCorporations", tags: new[] { "ERP - Corporation" },
            Summary = "Get all corporations",
            Description = "Retrieves a list of all corporations")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_company_dto>), Description = "Successfully retrieved corporations")]
        public async Task<IActionResult> GetCorporations(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/corporations")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetCorporation")]
        [OpenApiOperation(operationId: "GetCorporation", tags: new[] { "ERP - Corporation" },
            Summary = "Get corporation by ID",
            Description = "Retrieves details for a specific corporation")]
        [OpenApiParameter("corporationsId", In = ParameterLocation.Path, Required = true,
            Type = typeof(string), Description = "Corporation ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_company_dto), Description = "Successfully retrieved corporation")]
        public async Task<IActionResult> GetCorporation(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/corporation/{{corporationsId}}")] HttpRequest httpRequest,
            string corporationsId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, corporationsId);
        }

        [Function($"{base_route}-GetCorporationContacts")]
        [OpenApiOperation(operationId: "GetCorporationContacts", tags: new[] { "ERP - Corporation" },
            Summary = "Get corporation contacts",
            Description = "Retrieves all contacts associated with a specific corporation")]
        [OpenApiParameter("corporationId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Corporation ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<Common.DTOs.ERP.RMA.erp_contact_dto>), Description = "Successfully retrieved corporation information")]
        public async Task<IActionResult> GetCorporationContacts(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/corporation/{{corporationId}}/contacts")] HttpRequest httpRequest,
            string corporationId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, corporationId);
        }

        [Function($"{base_route}-GetCorporationContract")]
        [OpenApiOperation(operationId: "GetCorporationContract", tags: new[] { "ERP - Corporation" },
            Summary = "Get corporation contract",
            Description = "Retrieves detailed information for a specific corporation contact")]
        [OpenApiParameter("corporationId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Corporation ID")]
        [OpenApiParameter("contactId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Corporation ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_contact_dto>), Description = "Successfully retrieved corporation contracts")]
        public async Task<IActionResult> GetCorporationContract(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/corporation/{{corporationId}}/contract/{{contactId}}")] HttpRequest httpRequest,
            string corporationId, string contactId)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-SearchCorporationsContacts")]
        [OpenApiOperation(operationId: "SearchCorporationsContacts", tags: new[] { "ERP - Corporation" },
            Summary = "Get filtered list of corporations",
            Description = "Searches for corporation contacts")]
        [OpenApiParameter("customerId", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Customer ID filter")]
        [OpenApiParameter("firstName", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "First name filter")]
        [OpenApiParameter("lastName", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Last name filter")]
        [OpenApiParameter("emailAddress", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Email address filter")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_company_dto>), Description = "Successfully retrieved corporations matching search criteria")]
        public async Task<IActionResult> SearchCorporationsContacts(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/corporations/contacts")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }
        #endregion

        #region Vendor Operations
        [Function($"{base_route}-GetVendors")]
        [OpenApiOperation(operationId: "GetVendors", tags: new[] { "ERP - Vendor" },
            Summary = "Get all vendors",
            Description = "Retrieves a list of all vendors")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_company_dto>), Description = "Successfully retrieved vendors")]
        public async Task<IActionResult> GetVendors(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/vendors")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetVendor")]
        [OpenApiOperation(operationId: "GetVendor", tags: new[] { "ERP - Vendor" },
            Summary = "Get vendor by ID",
            Description = "Retrieves details for a specific vendor")]
        [OpenApiParameter("vendorId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Vendor ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_company_dto), Description = "Successfully retrieved vendor")]
        public async Task<IActionResult> GetVendor(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/vendor/{{vendorId}}")] HttpRequest httpRequest,
            string vendorId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, vendorId);
        }

        [Function($"{base_route}-GetVendorContacts")]
        [OpenApiOperation(operationId: "GetVendorContacts", tags: new[] { "ERP - Vendor" },
            Summary = "Get vendor contacts",
            Description = "Retrieves all contacts associated with a specific vendor")]
        [OpenApiParameter("vendorId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Vendor ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_contact_dto>), Description = "Successfully retrieved vendor contacts")]
        public async Task<IActionResult> GetVendorContacts(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/vendor/{{vendorId}}/contacts")] HttpRequest httpRequest,
            string vendorId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, vendorId);
        }

        [Function($"{base_route}-GetVendorContact")]
        [OpenApiOperation(operationId: "GetVendorContact", tags: new[] { "ERP - Vendor" },
            Summary = "Get vendor contact by ID",
            Description = "Retrieves detailed information for a specific vendor contact")]
        [OpenApiParameter("vendorId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Vendor ID")]
        [OpenApiParameter("contactId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Contact ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_contact_dto), Description = "Successfully retrieved vendor contact information")]
        public async Task<IActionResult> GetVendorContact(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/vendor/{{vendorId}}/contact/{{contactId}}")] HttpRequest httpRequest,
            string vendorId,
            string contactId)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }
        #endregion

        #region Salesrep Operations
        [Function($"{base_route}-GetSalesreps")]
        [OpenApiOperation(operationId: "GetSalesreps", tags: new[] { "ERP - Sales Rep" },
            Summary = "Get sales representatives",
            Description = "Retrieves a list of all sales representatives")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_salesrep_dto>), Description = "Successfully retrieved sales representatives list")]
        public async Task<IActionResult> GetSalesreps(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/salesreps")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetSalesrep")]
        [OpenApiOperation(operationId: "GetSalesrep", tags: new[] { "ERP - Sales Rep" },
            Summary = "Get sales representative by ID",
            Description = "Retrieves detailed information for a specific sales representative")]
        [OpenApiParameter("salesRepId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Sales representative ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_salesrep_dto), Description = "Successfully retrieved sales representative information")]
        public async Task<IActionResult> GetSalesrep(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/salesrep/{{salesRepId}}")] HttpRequest httpRequest,
            string salesRepId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, salesRepId);
        }
        #endregion

        #region Invoice Endpoints
        [Function($"{base_route}-GetInvoiceById")]
        [OpenApiOperation(operationId: "GetInvoiceById", tags: new[] { "ERP - Invoice" },
            Summary = "Get invoice by ID",
            Description = "Retrieves a specific invoice by its ID")]
        [OpenApiParameter("invoiceNumber", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "The ID of the invoice to retrieve")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_invoice_dto), Description = "Successfully retrieved the invoice")]
        public async Task<IActionResult> GetInvoiceById(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/invoice/{{invoiceNumber}}")] HttpRequest httpRequest,
            string invoiceNumber)
        {
            return await _requestHandler.ProcessRequest(httpRequest, invoiceNumber);
        }

        [Function($"{base_route}-GetInvoices")]
        [OpenApiOperation(operationId: "GetInvoices", tags: new[] { "ERP - Invoice" },
            Summary = "Get invoices",
            Description = "Retrieves a list of invoices based on filter parameters")]
        [OpenApiParameter("startDate", In = ParameterLocation.Query, Required = false, Type = typeof(DateTime), Description = "Date in the past to begin searching at")]
        [OpenApiParameter("endDate", In = ParameterLocation.Query, Required = false, Type = typeof(DateTime), Description = "Date closest to todays date to end the search at")]
        [OpenApiParameter("productCode", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "The ID of the item")]
        [OpenApiParameter("invoiceNumber", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "If specified, all invoices with the invoice number")]
        [OpenApiParameter("customerNum", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Customer identification number")]
        [OpenApiParameter("orderNumber", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Orders containing this Order #")]
        [OpenApiParameter("customerPO", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Orders containing the customers PO number")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_invoice_dto>), Description = "Successfully retrieved invoices")]
        public async Task<IActionResult> GetInvoices(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/invoices")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }
        #endregion

        #region Location Endpoints
        [Function($"{base_route}-GetAllLocations")]
        [OpenApiOperation(operationId: "GetAllLocations", tags: new[] { "ERP - Location" },
            Summary = "Get locations",
            Description = "Retrieves a list of all storage locations")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_location_dto>), Description = "Successfully retrieved the locations")]
        public async Task<IActionResult> GetAllLocations(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/locations")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetLocationsByLocationID")]
        [OpenApiOperation(operationId: "GetLocationsByLocationID", tags: new[] { "ERP - Location" },
            Summary = "Get a location by location ID",
            Description = "Retrieves detailed information for a specific location")]
        [OpenApiParameter("locationId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "The ID of the location")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_location_dto), Description = "Successfully retrieved the location")]
        public async Task<IActionResult> GetLocationByLocationID(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/location/{{locationId}}")] HttpRequest httpRequest, string locationId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, locationId);
        }

        [Function($"{base_route}-GetBinsAtLocation")]
        [OpenApiOperation(operationId: "GetBinsAtLocation", tags: new[] { "ERP - Location" },
            Summary = "Get bins",
            Description = "Retrieves all bins containing a specific item at a location")]
        [OpenApiParameter("locationId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "The ID of the location")]
        [OpenApiParameter("itemId", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "The ID of the part")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_bin_dto>), Description = "Successfully retrieved the locations")]
        public async Task<IActionResult> GetBinsAtLocation(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/location/{{locationId}}/bins")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetBinsDetails")]
        [OpenApiOperation(operationId: "GetBinsDetails", tags: new[] { "ERP - Location" },
            Summary = "Get bin",
            Description = "Retrieves detailed information for a specific bin at a location")]
        [OpenApiParameter("locationId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "The ID of the location")]
        [OpenApiParameter("binId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "The ID of the part")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_bin_dto), Description = "Successfully retrieved the locations")]
        public async Task<IActionResult> GetBinsDetails(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/location/{{locationId}}/bin/{{binId}}")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }
        #endregion

        #region Part Operations 
        [Function($"{base_route}-GetParts")]
        [OpenApiOperation(operationId: "GetParts", tags: new[] { "ERP - Part" }, 
            Summary = "Get parts", 
            Description = "Retrieves a list of all parts")]
        [OpenApiParameter("fromDate", In = ParameterLocation.Query, Required = false, Type = typeof(DateTime), Description = "The date, in the past, of when the part was last updated")]
        [OpenApiParameter("toDate", In = ParameterLocation.Query, Required = false, Type = typeof(DateTime), Description = "The date, closest to todays date, of when the part was last updated")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_part_dto>), Description = "Successfully retrieved parts list")]
        public async Task<IActionResult> GetParts(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/parts")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetPart")]
        [OpenApiOperation(operationId: "GetPart", tags: new[] { "ERP - Part" }, Summary = "Get part by ID", Description = "Retrieves detailed information for a specific part")]
        [OpenApiParameter("partId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Part ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_part_dto), Description = "Successfully retrieved part information")]
        public async Task<IActionResult> GetPart(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/part/{{partId}}")] HttpRequest httpRequest,
            string partId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, partId);
        }

        [Function($"{base_route}-GetPartStockableLocations")]
        [OpenApiOperation(operationId: "GetPartStockableLocations", tags: new[] { "ERP - Part" }, Summary = "Get part stockable locations", Description = "Retrieves all locations where a specific part can be stored")]
        [OpenApiParameter("partId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Part ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_location_dto>), Description = "Successfully retrieved stockable locations for the part")]
        public async Task<IActionResult> GetPartStockableLocations(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/part/{{partId}}/stockable_locations")] HttpRequest httpRequest,
            string partId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, partId);
        }

        [Function($"{base_route}-GetPartAvailability")]
        [OpenApiOperation(operationId: "GetPartAvailability", tags: new[] { "ERP - Part" }, Summary = "Get part availability", Description = "Retrieves all locations that has this product available")]
        [OpenApiParameter("partId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Part ID")]
        [OpenApiParameter("locationId", In = ParameterLocation.Query, Required = false, Type = typeof(string), Description = "Location ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<erp_part_availability_dto>), Description = "Successfully availability for the part")]
        public async Task<IActionResult> GetPartAvailability(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/part/{{partId}}/availability")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetPartCustomerPrice")]
        [OpenApiOperation(operationId: "GetPartCustomerPrice", tags: new[] { "ERP - Part" }, Summary = "Get customers product price", Description = "Retrieves customer pricing")]
        [OpenApiParameter("partId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Part ID")]
        [OpenApiParameter("customerId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Customer ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_customer_part_price_dto), Description = "Successfully customer pricing for the part")]
        public async Task<IActionResult> GetPartCustomerPrice(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/part/{{partId}}/customer/{{customerId}}/price")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-GetPartVendorPrice")]
        [OpenApiOperation(operationId: "GetPartVendorPrice", tags: new[] { "ERP - Part" }, Summary = "Get vendor product price", Description = "Retrieves vendor pricing")]
        [OpenApiParameter("partId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Part ID")]
        [OpenApiParameter("vendorId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Vendor ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_vendor_part_price_dto), Description = "Successfully vendor pricing for the part")]
        public async Task<IActionResult> GetPartVendorPrice(
            [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/part/{{partId}}/vendor/{{vendorId}}/price")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }
        #endregion

        #region RMA Operations
        [Function($"{base_route}-GetRMA")]
        [OpenApiOperation(operationId: "GetRMA", tags: new[] { "ERP - RMA" }, Summary = "Get RMA by ID", Description = "Retrieves detailed information for a specific RMA")]
        [OpenApiParameter("rmaNumber", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "RMA ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully retrieved RMA")]
        public async Task<IActionResult> GetRMA(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/rma/{{rmaNumber}}")] HttpRequest httpRequest,
        string rmaNumber)
        {
            return await _requestHandler.ProcessRequest(httpRequest, rmaNumber);
        }

        [Function($"{base_route}-CreateRMA")]
        [OpenApiOperation(operationId: "CreateRMA", tags: new[] { "ERP - RMA" }, Summary = "Create RMA", Description = "Creates a new RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_dto), Description = "RMA creation details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully created RMA")]
        public async Task<IActionResult> CreateRMA(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = $"{base_route}/rma")] HttpRequest httpRequest, [FromBody] erp_rma_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-CreateCorrection")]
        [OpenApiOperation(operationId: "CreateCorrection", tags: new[] { "ERP - RMA" }, Summary = "Create a correction order", Description = "Creates a new correction order")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_dto), Description = "Correction creation details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully created correction")]
        public async Task<IActionResult> CreateCorrection(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = $"{base_route}/correction")] HttpRequest httpRequest, [FromBody] erp_rma_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-CreateStockOrder")]
        [OpenApiOperation(operationId: "CreateStockOrder", tags: new[] { "ERP - RMA" }, Summary = "Create a stock order", Description = "Creates a new stock order")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_dto), Description = "Stock order creation details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully created correction")]
        public async Task<IActionResult> CreateStockOrder(
            [HttpTrigger(AuthorizationLevel.Function, "post", Route = $"{base_route}/stockorder")] HttpRequest httpRequest, [FromBody] erp_rma_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-AcknowledgeRMA")]
        [OpenApiOperation(operationId: "AcknowledgeRMA", tags: new[] { "ERP - RMA" }, Summary = "Acknowledge RMA", Description = "Acknowledges an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_acknowledge_dto), Description = "RMA acknowledgment details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully acknowledged RMA")]
        public async Task<IActionResult> AcknowledgeRMA(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/acknowledge")] HttpRequest httpRequest, [FromBody] erp_rma_acknowledge_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-AddRMALines")]
        [OpenApiOperation(operationId: "AddRMALines", tags: new[] { "ERP - RMA" }, Summary = "Add RMA lines", Description = "Adds new line items to an existing RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_add_lines_dto), Description = "RMA line items to add")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully added RMA lines")]
        public async Task<IActionResult> AddRMALines(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/add_lines")] HttpRequest httpRequest, [FromBody] erp_rma_add_lines_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-CancelRMA")]
        [OpenApiOperation(operationId: "CancelRMA", tags: new[] { "ERP - RMA" }, Summary = "Cancel RMA", Description = "Cancels an entire RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_cancel_dto), Description = "RMA cancellation details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully cancelled RMA")]
        public async Task<IActionResult> CancelRMA(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/cancel")] HttpRequest httpRequest, [FromBody] erp_rma_cancel_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-CancelRMALines")]
        [OpenApiOperation(operationId: "CancelRMALines", tags: new[] { "ERP - RMA" }, Summary = "Cancel RMA lines", Description = "Cancels specific line items in an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_cancel_lines_dto), Description = "RMA line items to cancel")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully cancelled RMA lines")]
        public async Task<IActionResult> CancelRMALines(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/cancel_lines")] HttpRequest httpRequest, [FromBody] erp_rma_cancel_lines_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMAClass4Id")]
        [OpenApiOperation(operationId: "UpdateRMAClass4Id", tags: new[] { "ERP - RMA" }, Summary = "Update RMA Class 4 ID (P21 Specific)", Description = "Updates the Class 4 ID for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_class4id_dto), Description = "RMA Class 4 ID update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA Class 4 ID")]
        public async Task<IActionResult> UpdateRMAClass4Id(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/class4id")] HttpRequest httpRequest, [FromBody] erp_rma_class4id_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMACredit")]
        [OpenApiOperation(operationId: "UpdateRMACredit", tags: new[] { "ERP - RMA" }, Summary = "Process RMA credit", Description = "Processes credit for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_credit_lines_dto), Description = "RMA credit processing details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully processed RMA credit")]
        public async Task<IActionResult> UpdateRMACredit(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/credit")] HttpRequest httpRequest, [FromBody] erp_rma_credit_lines_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-LinkRMADocuments")]
        [OpenApiOperation(operationId: "LinkRMADocuments", tags: new[] { "ERP - RMA" }, Summary = "Link documents to RMA", Description = "Links supporting documents to an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_document_link_dto), Description = "Document linking details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully linked documents to RMA")]
        public async Task<IActionResult> LinkRMADocuments(
        [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/document_link")] HttpRequest httpRequest, [FromBody] erp_rma_document_link_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMAHeaderNotes")]
        [OpenApiOperation(operationId: "UpdateRMAHeaderNotes", tags: new[] { "ERP - RMA" }, Summary = "Update RMA header notes", Description = "Updates header notes for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_header_notes_dto), Description = "Header notes update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA header notes")]
        public async Task<IActionResult> UpdateRMAHeaderNotes(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/header_notes")] HttpRequest httpRequest, [FromBody] erp_rma_header_notes_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-LinkRMAInvoices")]
        [OpenApiOperation(operationId: "LinkRMAInvoices", tags: new[] { "ERP - RMA" }, Summary = "Link invoices to RMA", Description = "Links related invoices to an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_link_invoice_lines_dto), Description = "Invoice linking details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully linked invoices to RMA")]
        public async Task<IActionResult> LinkRMAInvoices(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/invoice_link")] HttpRequest httpRequest, [FromBody] erp_rma_link_invoice_lines_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMALineNotes")]
        [OpenApiOperation(operationId: "UpdateRMALineNotes", tags: new[] { "ERP - RMA" }, Summary = "Update RMA line notes", Description = "Updates line item notes for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_line_notes_dto), Description = "Line notes update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA line notes")]
        public async Task<IActionResult> UpdateRMALineNotes(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/line_notes")] HttpRequest httpRequest, [FromBody] erp_rma_line_notes_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMAPrice")]
        [OpenApiOperation(operationId: "UpdateRMAPrice", tags: new[] { "ERP - RMA" }, Summary = "Update RMA price", Description = "Updates pricing information for RMA items")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_price_dto), Description = "Price update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA pricing")]
        public async Task<IActionResult> UpdateRMAPrice(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/price")] HttpRequest httpRequest, [FromBody] erp_rma_price_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMAQuantity")]
        [OpenApiOperation(operationId: "UpdateRMAQuantity", tags: new[] { "ERP - RMA" }, Summary = "Update RMA quantity", Description = "Updates quantities for RMA items")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_quantity_dto), Description = "Quantity update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA quantities")]
        public async Task<IActionResult> UpdateRMAQuantity(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/quantity")] HttpRequest httpRequest, [FromBody] erp_rma_quantity_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMAReason")]
        [OpenApiOperation(operationId: "UpdateRMAReason", tags: new[] { "ERP - RMA" }, Summary = "Update RMA reason", Description = "Updates the reason code for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_reason_dto), Description = "Reason code update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA reason")]
        public async Task<IActionResult> UpdateRMAReason(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/reason")] HttpRequest httpRequest, [FromBody] erp_rma_reason_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-ReceiveRMAItems")]
        [OpenApiOperation(operationId: "ReceiveRMAItems", tags: new[] { "ERP - RMA" }, Summary = "Receive RMA items", Description = "Marks items as received for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_receive_lines_dto), Description = "Items received details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully marked items as received")]
        public async Task<IActionResult> ReceiveRMAItems(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/receive")] HttpRequest httpRequest, [FromBody] erp_rma_receive_lines_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMARestockingFee")]
        [OpenApiOperation(operationId: "UpdateRMARestockingFee", tags: new[] { "ERP - RMA" }, Summary = "Update RMA restocking fee", Description = "Updates restocking fee information for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_restocking_fee_dto), Description = "Restocking fee update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA restocking fee")]
        public async Task<IActionResult> UpdateRMARestockingFee(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/restocking_fee")] HttpRequest httpRequest, [FromBody] erp_rma_restocking_fee_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMAReturnLocation")]
        [OpenApiOperation(operationId: "UpdateRMAReturnLocation", tags: new[] { "ERP - RMA" }, Summary = "Update RMA return location", Description = "Updates the return location for RMA items")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_return_location_dto), Description = "Return location update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA return location")]
        public async Task<IActionResult> UpdateRMAReturnLocation(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/return_location")] HttpRequest httpRequest, [FromBody] erp_rma_return_location_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMAReturnType")]
        [OpenApiOperation(operationId: "UpdateRMAReturnType", tags: new[] { "ERP - RMA" }, Summary = "Update RMA return type", Description = "Updates the return type for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_return_type_dto), Description = "Return type update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA return type")]
        public async Task<IActionResult> UpdateRMAReturnType(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/return_type")] HttpRequest httpRequest, [FromBody] erp_rma_return_type_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMASalesrep")]
        [OpenApiOperation(operationId: "UpdateRMASalesrep", tags: new[] { "ERP - RMA" }, Summary = "Update RMA sales representative", Description = "Updates the sales representative for an RMA")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_salesrep_dto), Description = "Sales representative update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA sales representative")]
        public async Task<IActionResult> UpdateRMASalesrep(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/salesrep")] HttpRequest httpRequest, [FromBody] erp_rma_salesrep_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-UpdateRMASerialNumber")]
        [OpenApiOperation(operationId: "UpdateRMASerialNumber", tags: new[] { "ERP - RMA" }, Summary = "Update RMA serial numbers", Description = "Updates serial numbers for RMA items")]
        [OpenApiRequestBody("application/json", typeof(erp_rma_serial_number_dto), Description = "Serial number update details")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(erp_rma_dto), Description = "Successfully updated RMA serial numbers")]
        public async Task<IActionResult> UpdateRMASerialNumber(
            [HttpTrigger(AuthorizationLevel.Function, "put", Route = $"{base_route}/rma/serial_number")] HttpRequest httpRequest, [FromBody] erp_rma_serial_number_dto request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }
        #endregion

        #region ERP Configurations
        /*
         * Portal functions
         */
        [Function($"{base_route}-erp-configs")]
        [OpenApiOperation(operationId: "ErpConfigs", tags: new[] { "ERP - Configurations" }, Summary = "Manage ERP configurations", Description = "Gets or updates the ERP system configurations")]
        public async Task<IActionResult> Configurations([HttpTrigger(AuthorizationLevel.Function, "get", "put", Route = $"{base_route}/configs")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-systems")]
        [OpenApiOperation(operationId: "GetSystems", tags: new[] { "ERP - Configurations" },
            Summary = "Get ERP systems",
            Description = "Retrieves a list of all available ERP systems")]
        public async Task<IActionResult> ErpPortals([HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/systems")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }
        #endregion

        #region Warranty

        /*
         * GET Functions
         */
        [Function($"{base_route}-Defaultwarehouse")]
        [OpenApiOperation(operationId: "DefaultWarehouse", tags: new[] { "ERP - Warranty" },
            Summary = "Get default warehouse",
            Description = "Retrieves the default warehouse information for a given customer ID")]
        [OpenApiParameter(name: "customerId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Customer Id")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(DefaultWarehouse.Response), Description = "Successful response")]
        public async Task<IActionResult> GetDefaultWarehouse([HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/defaultwarehouse/{{customerId}}")] HttpRequest httpRequest, string customerId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, customerId);
        }

        [Function($"{base_route}-AllWarehouses")]
        [OpenApiOperation(operationId: "AllWarehouses", tags: new[] { "ERP - Warranty" },
            Summary = "Get all warehouses",
            Description = "Retrieves all of the warehouses and their information")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<Warehouse>), Description = "Successful response")]
        public async Task<IActionResult> GetAllWarehouses([HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/allwarehouses")] HttpRequest httpRequest, string customerId)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }

        [Function($"{base_route}-ProductInventory")]
        [OpenApiOperation(operationId: "ProductInventory", tags: new[] { "ERP - Warranty" },
            Summary = "Get product inventory",
            Description = "Retrieves inventory information for a specific product across all warehouses")]
        [OpenApiParameter(name: "productCode", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Product Code")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(List<Warehouse>), Description = "Successful response")]
        public async Task<IActionResult> GetProductInventory([HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/productinventory/{{productCode}}")] HttpRequest httpRequest, string productCode)
        {
            return await _requestHandler.ProcessRequest(httpRequest, productCode);
        }

        [Function($"{base_route}-ProductPrice")]
        [OpenApiOperation(operationId: "ProductPricing", tags: new[] { "ERP - Warranty" },
            Summary = "Get product pricing",
            Description = "Retrieves pricing information for a specific product and customer combination")]
        [OpenApiParameter(name: "productId", In = ParameterLocation.Query, Required = true, Type = typeof(string), Description = "Product ID")]
        [OpenApiParameter(name: "customerId", In = ParameterLocation.Query, Required = true, Type = typeof(string), Description = "Customer ID")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(ProductDTOs.Pricing.Response), Description = "Successful response")]
        public async Task<IActionResult> GetProductPrice([HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/productprice")] HttpRequest httpRequest)
        {
            return await _requestHandler.ProcessRequest(httpRequest);
        }


        [Function($"{base_route}-WarehouseInformation")]
        [OpenApiOperation(operationId: "WarehouseInformation", tags: new[] { "ERP - Warranty" },
            Summary = "Get warehouse information",
            Description = "Retrieves detailed information about a specific warehouse")]
        [OpenApiParameter(name: "warehouseId", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Warehouse Id")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(Warehouse), Description = "Successful response")]
        public async Task<IActionResult> GetWarehouseInformation([HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/warehouseinformation/{{warehouseId}}")] HttpRequest httpRequest, string warehouseId)
        {
            return await _requestHandler.ProcessRequest(httpRequest, warehouseId);
        }

        //Warranty Functions
        [Function($"{base_route}-claim-replacement")]
        [OpenApiOperation(operationId: "CreateWarrantyReplacementOrder", tags: new[] { "ERP - Warranty" },
            Summary = "Create warranty replacement order",
            Description = "Creates a new replacement order for a warranty claim")]
        [OpenApiRequestBody("application/json", typeof(CreateWarrantyDTO.Request_ReplacementOrder), Description = "Creates a warranty replacement order request")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CreateWarrantyDTO.ReplacementResponse), Description = "Successful response")]
        public async Task<IActionResult> WarrantyReplacementOrder([HttpTrigger(AuthorizationLevel.Function, "post", Route = $"{base_route}/warranty/replacementorder")] HttpRequest httpRequest, [FromBody] CreateWarrantyDTO.Request_ReplacementOrder request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-claim-returnmerchandise")]
        [OpenApiOperation(operationId: "WarrantyReturnMerchandise", tags: new[] { "ERP - Warranty" },
            Summary = "Create warranty return merchandise",
            Description = "Initiates a return merchandise process for a warranty claim")]
        [OpenApiRequestBody("application/json", typeof(CreateWarrantyDTO.Request_Credit), Description = "Creates a return mechandise for a warranty claim")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(CreateWarrantyDTO.ClaimResponse), Description = "Successful response")]
        public async Task<IActionResult> WarrantyReturnMerchandise([HttpTrigger(AuthorizationLevel.Function, "post", Route = $"{base_route}/warranty/returnmerchandise")] HttpRequest httpRequest, [FromBody] CreateWarrantyDTO.Request_Credit request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }

        [Function($"{base_route}-Orders-Status")]
        [OpenApiOperation(operationId: "GetOrderStatus", tags: new[] { "ERP - Warranty" },
            Summary = "Get order status",
            Description = "Retrieves the current status of a specific order")]
        [OpenApiParameter(name: "orderNumber", In = ParameterLocation.Path, Required = true, Type = typeof(string), Description = "Order number")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(OrderDetailsDTO.OrderStatus), Description = "Successful response")]
        public async Task<IActionResult> GetOrderStatus([HttpTrigger(AuthorizationLevel.Function, "get", Route = $"{base_route}/orders/{{orderNumber}}/status")] HttpRequest httpRequest, string orderNumber)
        {
            return await _requestHandler.ProcessRequest(httpRequest, orderNumber);
        }

        [Function($"{base_route}-Contacts-Create")]
        [OpenApiOperation(operationId: "CreateContacts", tags: new[] { "ERP - Warranty" },
            Summary = "Create or get contact",
            Description = "Creates a new contact or retrieves existing contact information based on email")]
        [OpenApiRequestBody("application/json", typeof(GetOrCreateContactDTO.Request), Description = "Gets or creates a contact if the contact email does not exist")]
        [OpenApiResponseWithBody(statusCode: HttpStatusCode.OK, contentType: "application/json", bodyType: typeof(GetOrCreateContactDTO.Response), Description = "Successful response")]
        public async Task<IActionResult> CreateContact([HttpTrigger(AuthorizationLevel.Function, "post", Route = $"{base_route}/contact/create")] HttpRequest httpRequest, [FromBody] GetOrCreateContactDTO.Request request)
        {
            return await _requestHandler.ProcessRequest(httpRequest, request);
        }
        #endregion
    }
}